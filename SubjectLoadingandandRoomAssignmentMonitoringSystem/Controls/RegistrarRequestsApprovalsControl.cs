using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;
using System.IO;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class RegistrarRequestsApprovalsControl : UserControl
    {
        private ScheduleRepository scheduleRepository;
        private ScheduleChangeRequestRepository requestRepository;
        private FacultyOverloadRequestRepository overloadRequestRepository;
        private FacultyLoadRepository facultyLoadRepository;
        private SubjectRepository subjectRepository;
        private RoomRepository roomRepository;
        private UserRepository userRepository;
        private SystemSettingsStore settingsStore;
        private Dictionary<int, Subject> subjectsById = new Dictionary<int, Subject>();
        private List<User> faculty = new List<User>();
        private List<Schedule> schedules = new List<Schedule>();
        private List<ScheduleChangeRequest> changeRequests = new List<ScheduleChangeRequest>();
        private List<FacultyOverloadRequest> overloadRequests = new List<FacultyOverloadRequest>();
        private List<RoomRecord> rooms = new List<RoomRecord>();
        private int defaultMaxUnits = 24;
        private bool loaded;
        public RegistrarRequestsApprovalsControl()
        {
            InitializeComponent();
            InitializeQueueAppearance();
            Load += RegistrarRequestsApprovalsControl_Load;
            InitializeQueueLayoutEvents();
            ResizeContentCards();
        }

        private void RegistrarRequestsApprovalsControl_Load(object sender, EventArgs e)
        {
            if (loaded)
                return;
            loaded = true;
            try
            {
                DbConnectionFactory factory = DbConnectionFactory.Default;
                scheduleRepository = new ScheduleRepository(factory);
                requestRepository = new ScheduleChangeRequestRepository(factory);
                overloadRequestRepository = new FacultyOverloadRequestRepository(factory);
                facultyLoadRepository = new FacultyLoadRepository(factory);
                subjectRepository = new SubjectRepository(factory);
                roomRepository = new RoomRepository(factory);
                userRepository = new UserRepository(factory);
                settingsStore = new SystemSettingsStore(factory);
                int.TryParse(settingsStore.Get("FullTimeMaxUnits", "24"), out defaultMaxUnits);
                if (defaultMaxUnits <= 0)
                    defaultMaxUnits = 24;
                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The requests could not be loaded.\n\n" + ex.Message, "Requests & Approvals", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshData()
        {
            List<Subject> subjects = subjectRepository.Search("", "", "", "");
            subjectsById = subjects.ToDictionary(subject => subject.SubjectId);
            faculty = userRepository.GetAll().Where(user => user.GetRole() == UserRole.Faculty && user.IsActive).ToList();
            schedules = scheduleRepository.GetAll();
            changeRequests = requestRepository.GetAll();
            overloadRequests = overloadRequestRepository.GetAll();
            rooms = roomRepository.GetAll().Where(room => room.IsActive).ToList();
            RenderRequestRows();
        }

        private void RenderRequestRows()
        {
            requestRows.SuspendLayout();
            requestRows.Controls.Clear();
            var rows = new List<RequestRowData>();
            rows.AddRange(changeRequests.Where(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase)).Select(request => new RequestRowData { FacultyId = request.FacultyId, Faculty = request.FacultyName, RequestType = request.ChangeType, Details = request.SubjectCode + " (" + request.Section + ")  ·  " + request.ProposedAssignment + (string.IsNullOrWhiteSpace(request.Reason) ? "" : "  ·  " + request.Reason), IsOverload = false, RequestId = request.RequestId }));
            rows.AddRange(overloadRequests.Where(request => string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase)).Select(request => new RequestRowData { FacultyId = request.FacultyId, Faculty = request.FacultyName, RequestType = "Overload (+" + request.RequestedUnits + "u)", Details = request.SubjectCode + " · " + request.SubjectTitle + " | Current load " + request.CurrentUnits + " / " + request.MaximumUnits + " units · " + request.Reason, IsOverload = true, OverloadRequestId = request.RequestId }));
            Dictionary<int, int> unitsByFaculty = schedules.GroupBy(schedule => schedule.FacultyId).ToDictionary(group => group.Key, group => group.GroupBy(item => item.LoadKey).Select(items => items.First()).Sum(schedule => subjectsById.ContainsKey(schedule.SubjectId) ? subjectsById[schedule.SubjectId].Units : 0));
            foreach (User member in faculty)
            {
                int currentUnits;
                if (!unitsByFaculty.TryGetValue(member.UserId, out currentUnits))
                    continue;
                int maximum = facultyLoadRepository.GetMaxUnits(member.UserId, defaultMaxUnits);
                if (overloadRequests.Any(request => request.FacultyId == member.UserId && string.Equals(request.Status, "Pending", StringComparison.OrdinalIgnoreCase)) || currentUnits <= maximum || !string.Equals(facultyLoadRepository.GetOverloadStatus(member.UserId), "Pending", StringComparison.OrdinalIgnoreCase))
                    continue;
                rows.Add(new RequestRowData { FacultyId = member.UserId, Faculty = member.FullName, RequestType = "Overload (+" + (currentUnits - maximum) + "u)", Details = "Current load: " + currentUnits + " / " + maximum + " units · Review overload authorization.", IsOverload = true });
            }

            rows = rows.OrderBy(row => row.Faculty, StringComparer.CurrentCultureIgnoreCase).ToList();
            pendingCount.Text = rows.Count + " Pending";
            PositionPendingCount();
            if (rows.Count == 0)
            {
                Control empty = CreateEmptyRequestMessage();
                requestRows.Controls.Add(empty);
            }
            else
            {
                foreach (RequestRowData row in rows)
                    requestRows.Controls.Add(CreateRequestRow(row));
                SetRequestRowWidths();
            }

            requestRows.ResumeLayout(true);
        }

        private void SetRequestStatus(RequestRowData row, bool approve)
        {
            try
            {
                string status = approve ? "Approved" : "Rejected";
                if (row.IsOverload && row.OverloadRequestId > 0)
                {
                    overloadRequestRepository.SetStatus(row.OverloadRequestId, status);
                    if (approve)
                        facultyLoadRepository.SetOverloadApproval(row.FacultyId, true);
                    else
                        facultyLoadRepository.SetOverloadStatus(row.FacultyId, "Rejected");
                }
                else if (row.IsOverload)
                    facultyLoadRepository.SetOverloadStatus(row.FacultyId, status);
                else
                    requestRepository.SetStatus(row.RequestId, status);
                if (row.IsOverload)
                {
                    User user = Session.CurrentUser;
                    new AuditLogRepository(DbConnectionFactory.Default).Write(user == null ? (int? )null : user.UserId, user == null ? "System" : user.FullName + " (" + user.RoleName + ")", "Overload Management", status + " overload authorization for " + row.Faculty + ".", "Success");
                }

                RefreshData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("The request could not be updated.\n\n" + ex.Message, "Requests & Approvals", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private sealed class RequestRowData
        {
            public int FacultyId;
            public int RequestId;
            public int OverloadRequestId;
            public string Faculty;
            public string RequestType;
            public string Details;
            public bool IsOverload;
        }
    }
}
