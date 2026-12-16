using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarDashboardControl : UserControl
    {
        private List<RequestPreview> pendingRequestRows = new List<RequestPreview>();

        public RegistrarDashboardControl()
        {
            InitializeComponent();
            Button[] declines = { request1Reject, request2Decline, request3Decline };
            Button[] approvals = { request1Approve, request2Approve, request3Approve };
            for (int i = 0; i < declines.Length; i++)
            {
                int rowIndex = i;
                declines[i].Click += (sender, args) => ReviewRequest(rowIndex, false);
                approvals[i].Click += (sender, args) => ReviewRequest(rowIndex, true);
            }
            Load += (sender, args) => LoadLiveDashboard();
        }

        private void LoadLiveDashboard()
        {
            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                List<Schedule> schedules = new ScheduleRepository(factory).GetAll();
                List<User> faculty = new UserRepository(factory).Search("", UserRole.Faculty, UserStatus.Active);
                List<RoomRecord> rooms = new RoomRepository(factory).GetAll().Where(room => room.IsActive).ToList();
                List<ScheduleChangeRequest> changeRequests = new ScheduleChangeRequestRepository(factory).GetAll();
                List<FacultyOverloadRequest> overloadRequests = new FacultyOverloadRequestRepository(factory).GetAll();

                int loadedFaculty = schedules.Select(schedule => schedule.FacultyId).Where(id => id > 0).Distinct().Count();
                int conflictCount = CountConflicts(schedules, new ScheduleRepository(factory));
                int lectureRooms = rooms.Count(room => string.IsNullOrWhiteSpace(room.RoomType) || room.RoomType.IndexOf("lab", StringComparison.OrdinalIgnoreCase) < 0);
                int labs = rooms.Count - lectureRooms;

                subjectsValue.Text = schedules.Count.ToString();
                subjectsNote.Text = schedules.Count == 1 ? "1 scheduled offering" : "scheduled offerings";
                facultyValue.Text = loadedFaculty.ToString();
                facultyNote.Text = "of " + faculty.Count + " active";
                roomsValue.Text = rooms.Count.ToString();
                roomsNote.Text = lectureRooms + " lecture, " + labs + " labs";
                conflictsValue.Text = conflictCount.ToString();
                conflictsNote.Text = conflictCount == 0 ? "Conflict-Free" : "Needs review";

                UpdateWorkflow(schedules, loadedFaculty, faculty.Count, rooms.Count, conflictCount);
                BindRequests(changeRequests, overloadRequests);
                BindRooms(rooms, schedules);
            }
            catch (Exception ex)
            {
                subjectsValue.Text = facultyValue.Text = roomsValue.Text = conflictsValue.Text = "—";
                subjectsNote.Text = facultyNote.Text = roomsNote.Text = "Database unavailable";
                conflictsNote.Text = ex.Message;
                roomGrid.Rows.Clear();
            }
        }

        private static int CountConflicts(List<Schedule> schedules, ScheduleRepository repository)
        {
            var seen = new HashSet<string>();
            foreach (Schedule schedule in schedules)
                foreach (Schedule other in repository.FindConflicts(schedule, schedule.ScheduleId))
                {
                    int first = Math.Min(schedule.ScheduleId, other.ScheduleId);
                    int second = Math.Max(schedule.ScheduleId, other.ScheduleId);
                    seen.Add(first + ":" + second);
                }
            return seen.Count;
        }

        private void UpdateWorkflow(List<Schedule> schedules, int loadedFaculty, int activeFaculty, int activeRooms, int conflicts)
        {
            AcademicTerm current = new AcademicTermRepository(DbConnectionFactory.Default).GetAll().FirstOrDefault(term => term.IsCurrent);
            stage1Text.Text = "1. Academic Term\n" + (current == null ? "Not configured" : current.Name + "\n✓ Configured");
            stage2Text.Text = "2. Offerings\n" + schedules.Count + " scheduled offering(s)";
            stage3Text.Text = "3. Assign Faculty\n" + loadedFaculty + " / " + activeFaculty + " loaded";
            stage4Text.Text = "4. Assign Rooms\n" + schedules.Count(schedule => !string.IsNullOrWhiteSpace(schedule.Room)) + " / " + schedules.Count + " assigned";
            stage5Text.Text = "5. Class Schedules\n" + schedules.Count + " time slot(s) mapped";
            stage6Text.Text = "6. Validate\n" + conflicts + " conflict(s)" + (conflicts == 0 ? "\n✓ Ready" : "\nReview required");
        }

        private void BindRequests(List<ScheduleChangeRequest> changes, List<FacultyOverloadRequest> overloads)
        {
            var rows = new List<RequestPreview>();
            rows.AddRange(changes.Where(item => string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase)).Select(item => new RequestPreview
            {
                Title = item.FacultyName + "\nSchedule Change", Details = item.SubjectCode + " · " + item.Section + " · " + item.ChangeType,
                RequestId = item.RequestId, FacultyId = item.FacultyId, IsOverload = false
            }));
            rows.AddRange(overloads.Where(item => string.Equals(item.Status, "Pending", StringComparison.OrdinalIgnoreCase)).Select(item => new RequestPreview
            {
                Title = item.FacultyName + "\nOverload (" + item.RequestedUnits + " units)", Details = item.SubjectCode + " · Current load: " + item.CurrentUnits + " / " + item.MaximumUnits,
                RequestId = item.RequestId, FacultyId = item.FacultyId, IsOverload = true
            }));
            requestsBadge.Text = rows.Count + " Pending";
            pendingRequestRows = rows.Take(3).ToList();
            SetRequestRow(0, pendingRequestRows.Count > 0 ? pendingRequestRows[0] : null);
            SetRequestRow(1, pendingRequestRows.Count > 1 ? pendingRequestRows[1] : null);
            SetRequestRow(2, pendingRequestRows.Count > 2 ? pendingRequestRows[2] : null);
        }

        private void SetRequestRow(int index, RequestPreview request)
        {
            Label[] titles = { request1Name, request2Name, request3Name };
            Label[] details = { request1Details, request2Details, request3Details };
            Button[] declines = { request1Reject, request2Decline, request3Decline };
            Button[] approvals = { request1Approve, request2Approve, request3Approve };
            titles[index].Text = request == null ? "No pending request" : request.Title;
            details[index].Text = request == null ? "Requests submitted by faculty will appear here." : request.Details;
            declines[index].Visible = approvals[index].Visible = request != null;
            if (request != null)
                declines[index].Text = request.IsOverload ? "Decline" : "Reject";
        }

        private void ReviewRequest(int rowIndex, bool approve)
        {
            if (rowIndex < 0 || rowIndex >= pendingRequestRows.Count)
                return;
            RequestPreview selected = pendingRequestRows[rowIndex];
            string titleText = selected.Title ?? "request";
            string status = approve ? "Approved" : "Rejected";
            string action = approve ? "approve" : selected.IsOverload ? "decline" : "reject";
            if (MessageBox.Show("Are you sure you want to " + action + " this request?\n\n" + titleText.Replace("\n", " "),
                    "Review Request", MessageBoxButtons.YesNo, approve ? MessageBoxIcon.Question : MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                if (selected.IsOverload)
                {
                    new FacultyOverloadRequestRepository(factory).SetStatus(selected.RequestId, status);
                    FacultyLoadRepository loadRepository = new FacultyLoadRepository(factory);
                    if (approve)
                        loadRepository.SetOverloadApproval(selected.FacultyId, true);
                    else
                        loadRepository.SetOverloadStatus(selected.FacultyId, "Rejected");

                    User actor = Session.CurrentUser;
                    new AuditLogRepository(factory).Write(actor == null ? (int?)null : actor.UserId,
                        actor == null ? "System" : actor.FullName + " (" + actor.RoleName + ")",
                        "Overload Management", status + " overload authorization for " + titleText.Split('\n')[0] + ".", "Success");
                }
                else
                {
                    new ScheduleChangeRequestRepository(factory).SetStatus(selected.RequestId, status);
                }

                LoadLiveDashboard();
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "The request could not be updated.\n\n" + ex.Message, "Review Request", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindRooms(List<RoomRecord> rooms, List<Schedule> schedules)
        {
            roomGrid.Rows.Clear();
            foreach (RoomRecord room in rooms.OrderBy(room => room.Name).Take(4))
            {
                bool assigned = schedules.Any(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase));
                roomGrid.Rows.Add(room.Name, room.RoomType, room.Capacity == 0 ? "Not set" : room.Capacity.ToString(), assigned ? "Scheduled" : "Available");
            }
            roomSubtitle.Text = rooms.Count + " active room" + (rooms.Count == 1 ? "" : "s") + " in inventory";
        }

        private sealed class RequestPreview
        {
            public string Title;
            public string Details;
            public int RequestId;
            public int FacultyId;
            public bool IsOverload;
        }
    }
}
