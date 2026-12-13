using SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class RoomManagementControl : UserControl
    {
        private readonly RoomRepository roomRepository = new RoomRepository(DbConnectionFactory.Default);
        private readonly ScheduleRepository scheduleRepository = new ScheduleRepository(DbConnectionFactory.Default);
        private List<RoomView> rooms = new List<RoomView>();
        public RoomManagementControl()
        {
            InitializeRoomInventoryAppearance();
            Load += (sender, e) => LoadRooms();
        }

        private void LoadRooms()
        {
            try
            {
                List<Schedule> schedules = scheduleRepository.GetAll();
                rooms = roomRepository.GetAll().Select(room =>
                {
                    List<Schedule> assigned = schedules.Where(schedule => string.Equals(schedule.Room, room.Name, StringComparison.OrdinalIgnoreCase)).ToList();
                    double hours = assigned.Sum(schedule => Math.Max(0, (schedule.EndTime - schedule.StartTime).TotalHours) * Math.Max(1, schedule.DayTokens().Count()));
                    return new RoomView
                    {
                        Room = room,
                        ClassCount = assigned.Count,
                        WeeklyHours = hours,
                        Utilization = Math.Min(100, hours / 40.0 * 100)
                    };
                }).OrderBy(view => view.Room.Name, StringComparer.OrdinalIgnoreCase).ToList();
                BindRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Unable to load rooms.\n\n" + ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BindRooms()
        {
            string search = txtSearch.Text.Trim();
            List<RoomView> filtered = rooms.Where(view => view.Room.Name.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0 || view.Room.RoomType.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0).ToList();
            grid.DataSource = null;
            grid.DataSource = filtered;
            lblCount.Text = filtered.Count + (filtered.Count == 1 ? " room" : " rooms") + " shown - " + rooms.Count(view => view.Room.IsActive) + " active";
        }

        private RoomRecord SelectedRoom()
        {
            var view = grid.CurrentRow == null ? null : grid.CurrentRow.DataBoundItem as RoomView;
            return view == null ? null : view.Room;
        }

        private void EditRoom(RoomRecord room)
        {
            using (var dialog = new RoomEditorDialog(room))
            {
                if (dialog.ShowDialog(FindForm()) != DialogResult.OK)
                    return;
                try
                {
                    if (room == null)
                        roomRepository.Add(dialog.Room);
                    else
                        roomRepository.Update(dialog.Room);
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Unable to save room.\n\n" + ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void DeleteRoom()
        {
            RoomRecord room = SelectedRoom();
            if (room == null)
            {
                MessageBox.Show("Select a room first.", "Rooms");
                return;
            }

            if (MessageBox.Show("Delete " + room.Name + "? Rooms used by a schedule cannot be deleted; mark them inactive instead.", "Delete Room", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;
            try
            {
                roomRepository.Delete(room.RoomId);
                LoadRooms();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private sealed class RoomView
        {
            public RoomRecord Room { get; set; }

            public string Name
            {
                get
                {
                    return Room.Name;
                }
            }

            public string Building
            {
                get
                {
                    return Room.Building;
                }
            }

            public string CapacityText
            {
                get
                {
                    return Room.Capacity == 0 ? "Not set" : Room.Capacity.ToString();
                }
            }

            public string RoomType
            {
                get
                {
                    return Room.RoomType;
                }
            }

            public string StatusText
            {
                get
                {
                    return Room.IsActive ? "Active" : "Inactive";
                }
            }

            public int ClassCount { get; set; }
            public double WeeklyHours { get; set; }
            public double Utilization { get; set; }

            public string WeeklyHoursText
            {
                get
                {
                    return WeeklyHours.ToString("0.0") + " hrs";
                }
            }

            public string UtilizationText
            {
                get
                {
                    return Utilization.ToString("0") + "%";
                }
            }
        }

        private sealed partial class RoomEditorDialog : Form
        {
            private readonly RoomRecord editing;
            public RoomRecord Room { get; private set; }

            public RoomEditorDialog(RoomRecord room)
            {
                editing = room;
                InitializeInventoryEditorAppearance(room);
                txtName.Text = room == null ? "" : room.Name;
                txtBuilding.Text = room == null ? "" : room.Building;
                nudCapacity.Value = room == null ? 0 : room.Capacity;
                txtType.Text = room == null ? "General" : room.RoomType;
                chkActive.Checked = room == null || room.IsActive;
                InitializeInventoryEditorButtons();
            }

            private void Save_Click(object sender, EventArgs e)
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtType.Text))
                {
                    MessageBox.Show("Room name and type are required.", "Rooms", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Room = new RoomRecord
                {
                    RoomId = editing == null ? 0 : editing.RoomId,
                    Name = txtName.Text.Trim(),
                    Building = txtBuilding.Text.Trim(),
                    Capacity = (int)nudCapacity.Value,
                    RoomType = txtType.Text.Trim(),
                    IsActive = chkActive.Checked
                };
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }
}
