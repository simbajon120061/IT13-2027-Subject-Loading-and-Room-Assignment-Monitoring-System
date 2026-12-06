
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public class RoomsControl : UserControl
    {
        private DataGridView dgvRooms;
        private TextBox txtSearch;
        private TextBox txtRoomCode;
        private NumericUpDown numCapacity;

        // Schedule controls
        private ComboBox cmbScheduleRoom;
        private TextBox txtSubject;
        private TextBox txtFaculty;
        private ComboBox cmbDay;
        private DateTimePicker timeStart;
        private DateTimePicker timeEnd;
        private DataGridView dgvSchedules;

        // Room availability calendar
        private DataGridView dgvAvailability;


        // Schedule records
        private readonly List<ScheduleRecord> schedules =
            new List<ScheduleRecord>();

        private class ScheduleRecord
        {
            public string Room { get; set; }
            public string Subject { get; set; }
            public string Faculty { get; set; }
            public string Day { get; set; }
            public TimeSpan Start { get; set; }
            public TimeSpan End { get; set; }
        }

        private ComboBox cmbBuilding;
        private ComboBox cmbType;
        private ComboBox cmbStatus;

        private ComboBox buildingFilter;
        private ComboBox typeFilter;
        private ComboBox statusFilter;

        private CheckBox chkProjector;
        private CheckBox chkAC;
        private CheckBox chkComputers;

        private Label editTitle;

        private readonly Color Blue = Color.FromArgb(47, 111, 220);
        private readonly Color Dark = Color.FromArgb(30, 50, 75);

        private readonly List<RoomRecord> rooms = new List<RoomRecord>();

        // -1 means a new room is being added.
        private int editingIndex = -1;

        private bool loadingForm = false;

        private class RoomRecord
        {
            public string RoomCode { get; set; }
            public string Building { get; set; }
            public string Type { get; set; }
            public int Capacity { get; set; }
            public string Equipment { get; set; }
            public string Status { get; set; }
        }

        public RoomsControl()
        {
            BackColor = Color.FromArgb(241, 244, 247);
            AutoScroll = true;

            BuildUI();
            LoadRooms();
            RefreshRoomTable();
            ClearForm();
            BuildScheduleUI();
            BuildAvailabilityUI();
        }


        private Label MakeLabel(string text, int size, bool bold)
        {
            return new Label
            {
                Text = text,
                AutoSize = true,
                Font = new Font(
                    "Segoe UI",
                    size,
                    bold ? FontStyle.Bold : FontStyle.Regular
                ),
                ForeColor = Dark
            };
        }

        private Button MakeButton(string text)
        {
            return new Button
            {
                Text = text,
                Height = 34,
                Width = 105,
                FlatStyle = FlatStyle.Flat,
                BackColor = Blue,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 9f),
                Cursor = Cursors.Hand
            };
        }

        private void BuildUI()
        {
            Label title = MakeLabel("Rooms", 20, true);
            title.Location = new Point(25, 20);
            Controls.Add(title);

            Label term = MakeLabel("Term:", 9, false);
            term.Location = new Point(650, 25);
            Controls.Add(term);

            ComboBox cmbTerm = new ComboBox
            {
                Location = new Point(700, 20),
                Width = 170,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbTerm.Items.Add("1st Sem 2026-2027");
            cmbTerm.SelectedIndex = 0;
            Controls.Add(cmbTerm);

            // Search
            txtSearch = new TextBox
            {
                Location = new Point(25, 65),
                Width = 190,
                Height = 30,
                Font = new Font("Segoe UI", 9f)
            };

            Controls.Add(txtSearch);

            // Building filter
            buildingFilter = new ComboBox
            {
                Location = new Point(225, 65),
                Width = 125,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            buildingFilter.Items.AddRange(new object[]
            {
                "All buildings",
                "Main Bldg",
                "CCS Bldg",
                "Annex"
            });

            buildingFilter.SelectedIndex = 0;
            Controls.Add(buildingFilter);

            // Room type filter
            typeFilter = new ComboBox
            {
                Location = new Point(360, 65),
                Width = 125,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            typeFilter.Items.AddRange(new object[]
            {
                "All room types",
                "Lecture",
                "Computer Lab",
                "Networking Lab",
                "Hall"
            });

            typeFilter.SelectedIndex = 0;
            Controls.Add(typeFilter);

            // Status filter
            statusFilter = new ComboBox
            {
                Location = new Point(495, 65),
                Width = 115,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            statusFilter.Items.AddRange(new object[]
            {
                "All statuses",
                "Available",
                "Reserved",
                "Under maintenance",
                "Retired"
            });

            statusFilter.SelectedIndex = 0;
            Controls.Add(statusFilter);

            // Add Room button
            Button btnAdd = MakeButton("+ Add Room");
            btnAdd.Location = new Point(760, 62);
            Controls.Add(btnAdd);

            btnAdd.Click += (s, e) => ClearForm();

            // Room table
            dgvRooms = new DataGridView
            {
                Location = new Point(25, 115),
                Size = new Size(520, 420),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                RowHeadersVisible = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                Font = new Font("Segoe UI", 9f)
            };

            dgvRooms.Columns.Add("Room", "Room");
            dgvRooms.Columns.Add("Building", "Building");
            dgvRooms.Columns.Add("Type", "Type");
            dgvRooms.Columns.Add("Capacity", "Capacity");
            dgvRooms.Columns.Add("Equipment", "Equipment");
            dgvRooms.Columns.Add("Status", "Status");

            dgvRooms.SelectionChanged += DgvRooms_SelectionChanged;

            Controls.Add(dgvRooms);

            // Edit panel
            Panel editPanel = new Panel
            {
                Location = new Point(560, 115),
                Size = new Size(320, 420),
                BackColor = Color.White,
                Padding = new Padding(15)
            };

            Controls.Add(editPanel);

            editTitle = MakeLabel("Add Room", 13, true);
            editTitle.Location = new Point(15, 12);
            editPanel.Controls.Add(editTitle);

            // Room code
            AddField(editPanel, "Room code", 55);

            txtRoomCode = new TextBox
            {
                Location = new Point(15, 80),
                Width = 130,
                Font = new Font("Segoe UI", 9f)
            };

            editPanel.Controls.Add(txtRoomCode);

            // Capacity
            AddField(editPanel, "Capacity", 55, 165);

            numCapacity = new NumericUpDown
            {
                Location = new Point(165, 80),
                Width = 120,
                Minimum = 1,
                Maximum = 500,
                Value = 1
            };

            editPanel.Controls.Add(numCapacity);

            // Building
            AddField(editPanel, "Building", 125);

            cmbBuilding = new ComboBox
            {
                Location = new Point(15, 150),
                Width = 130,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbBuilding.Items.AddRange(new object[]
            {
                "Main Bldg",
                "CCS Bldg",
                "Annex"
            });

            cmbBuilding.SelectedIndex = 0;
            editPanel.Controls.Add(cmbBuilding);

            // Type
            AddField(editPanel, "Type", 125, 165);

            cmbType = new ComboBox
            {
                Location = new Point(165, 150),
                Width = 120,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbType.Items.AddRange(new object[]
            {
                "Lecture",
                "Computer Lab",
                "Networking Lab",
                "Hall"
            });

            cmbType.SelectedIndex = 0;
            editPanel.Controls.Add(cmbType);

            // Status
            AddField(editPanel, "Status", 195);

            cmbStatus = new ComboBox
            {
                Location = new Point(15, 220),
                Width = 270,
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbStatus.Items.AddRange(new object[]
            {
                "Available",
                "Reserved",
                "Under maintenance",
                "Retired"
            });

            cmbStatus.SelectedIndex = 0;
            editPanel.Controls.Add(cmbStatus);

            // Equipment
            Label equipment = MakeLabel("Equipment", 9, true);
            equipment.Location = new Point(15, 260);
            editPanel.Controls.Add(equipment);

            chkProjector = new CheckBox
            {
                Text = "Projector",
                Location = new Point(15, 285),
                AutoSize = true
            };

            editPanel.Controls.Add(chkProjector);

            chkAC = new CheckBox
            {
                Text = "Air-conditioned",
                Location = new Point(105, 285),
                AutoSize = true
            };

            editPanel.Controls.Add(chkAC);

            chkComputers = new CheckBox
            {
                Text = "Computers",
                Location = new Point(15, 315),
                AutoSize = true
            };

            editPanel.Controls.Add(chkComputers);

            // Save button
            Button btnSave = MakeButton("Save");
            btnSave.Location = new Point(15, 365);
            editPanel.Controls.Add(btnSave);

            btnSave.Click += (s, e) => SaveRoom();

            // Retire button
            Button btnRetire = new Button
            {
                Text = "Retire Room",
                Location = new Point(130, 365),
                Width = 105,
                Height = 34,
                BackColor = Color.White,
                ForeColor = Color.Firebrick,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };

            editPanel.Controls.Add(btnRetire);

            btnRetire.Click += (s, e) => RetireRoom();

            // Filter events
            buildingFilter.SelectedIndexChanged += (s, e) => FilterRooms();
            typeFilter.SelectedIndexChanged += (s, e) => FilterRooms();
            statusFilter.SelectedIndexChanged += (s, e) => FilterRooms();
            txtSearch.TextChanged += (s, e) => FilterRooms();
        }

        private void AddField(
            Panel panel,
            string text,
            int y,
            int x = 15)
        {
            Label label = MakeLabel(text, 9, false);
            label.Location = new Point(x, y);
            panel.Controls.Add(label);
        }

        private void LoadRooms()
        {
            // Temporary sample data.
            rooms.Add(new RoomRecord
            {
                RoomCode = "Rm 201",
                Building = "Main Bldg",
                Type = "Lecture",
                Capacity = 45,
                Equipment = "Projector, AC",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Rm 202",
                Building = "Main Bldg",
                Type = "Lecture",
                Capacity = 40,
                Equipment = "Projector",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Rm 301",
                Building = "CCS Bldg",
                Type = "Lecture",
                Capacity = 50,
                Equipment = "Projector, AC",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Lab 1",
                Building = "CCS Bldg",
                Type = "Computer Lab",
                Capacity = 40,
                Equipment = "Computers, AC",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Lab 2",
                Building = "CCS Bldg",
                Type = "Computer Lab",
                Capacity = 40,
                Equipment = "Computers, AC",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Lab 3",
                Building = "CCS Bldg",
                Type = "Networking Lab",
                Capacity = 30,
                Equipment = "Switches, Computers",
                Status = "Reserved"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "AVR",
                Building = "Annex",
                Type = "Hall",
                Capacity = 120,
                Equipment = "Sound system, AC",
                Status = "Available"
            });

            rooms.Add(new RoomRecord
            {
                RoomCode = "Rm 105",
                Building = "Main Bldg",
                Type = "Lecture",
                Capacity = 40,
                Equipment = "Whiteboard",
                Status = "Under maintenance"
            });
        }

        private void RefreshRoomTable()
        {
            dgvRooms.Rows.Clear();

            foreach (RoomRecord room in rooms)
            {
                int rowIndex = dgvRooms.Rows.Add(
                    room.RoomCode,
                    room.Building,
                    room.Type,
                    room.Capacity,
                    room.Equipment,
                    room.Status
                );

                dgvRooms.Rows[rowIndex].Tag = room;
            }

            FilterRooms();
            RefreshScheduleRooms();
            RefreshAvailabilityTable();
        }

        private void DgvRooms_SelectionChanged(object sender, EventArgs e)
        {
            if (loadingForm || dgvRooms.CurrentRow == null)
                return;

            RoomRecord room = dgvRooms.CurrentRow.Tag as RoomRecord;

            if (room == null)
                return;

            editingIndex = rooms.IndexOf(room);

            loadingForm = true;

            editTitle.Text = "Edit Room";

            txtRoomCode.Text = room.RoomCode;
            numCapacity.Value = room.Capacity;

            cmbBuilding.SelectedItem = room.Building;
            cmbType.SelectedItem = room.Type;
            cmbStatus.SelectedItem = room.Status;

            chkProjector.Checked =
                room.Equipment.IndexOf("Projector",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            chkAC.Checked =
                room.Equipment.IndexOf("AC",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            chkComputers.Checked =
                room.Equipment.IndexOf("Computers",
                    StringComparison.OrdinalIgnoreCase) >= 0;

            loadingForm = false;
        }

        private void ClearForm()
        {
            loadingForm = true;

            editingIndex = -1;

            editTitle.Text = "Add Room";

            txtRoomCode.Clear();
            numCapacity.Value = 1;

            cmbBuilding.SelectedIndex = 0;
            cmbType.SelectedIndex = 0;
            cmbStatus.SelectedItem = "Available";

            chkProjector.Checked = false;
            chkAC.Checked = false;
            chkComputers.Checked = false;

            dgvRooms.ClearSelection();

            loadingForm = false;

            txtRoomCode.Focus();
        }

        private string GetSelectedEquipment()
        {
            List<string> equipment = new List<string>();

            if (chkProjector.Checked)
                equipment.Add("Projector");

            if (chkAC.Checked)
                equipment.Add("AC");

            if (chkComputers.Checked)
                equipment.Add("Computers");

            if (equipment.Count == 0)
                return "None";

            return string.Join(", ", equipment);
        }

        private void SaveRoom()
        {
            string roomCode = txtRoomCode.Text.Trim();

            if (string.IsNullOrWhiteSpace(roomCode))
            {
                MessageBox.Show(
                    "Please enter a room code.",
                    "Missing Information",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtRoomCode.Focus();
                return;
            }

            bool duplicate = rooms.Any(existingRoom =>
              existingRoom.RoomCode.Equals(
                           roomCode,
                           StringComparison.OrdinalIgnoreCase
            )
             && rooms.IndexOf(existingRoom) != editingIndex
           );

            if (duplicate)
            {
                MessageBox.Show(
                    "This room code already exists. Please use another code.",
                    "Duplicate Room",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                txtRoomCode.Focus();
                return;
            }

            RoomRecord room = new RoomRecord
            {
                RoomCode = roomCode,
                Building = cmbBuilding.SelectedItem.ToString(),
                Type = cmbType.SelectedItem.ToString(),
                Capacity = (int)numCapacity.Value,
                Equipment = GetSelectedEquipment(),
                Status = cmbStatus.SelectedItem.ToString()
            };

            if (editingIndex >= 0 && editingIndex < rooms.Count)
            {
                rooms[editingIndex] = room;
            }
            else
            {
                rooms.Add(room);
            }

            RefreshRoomTable();
            ClearForm();

            MessageBox.Show(
                "Room details have been saved successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void RetireRoom()
        {
            if (editingIndex < 0 || editingIndex >= rooms.Count)
            {
                MessageBox.Show(
                    "Please select a room from the table first.",
                    "No Room Selected",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to retire this room?",
                "Confirm Retirement",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result != DialogResult.Yes)
                return;

            rooms[editingIndex].Status = "Retired";

            RefreshRoomTable();
            ClearForm();

            MessageBox.Show(
                "The room has been retired.",
                "Room Retired",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        private void FilterRooms()
        {
            if (dgvRooms == null)
                return;

            string search = txtSearch.Text.Trim().ToLower();

            string selectedBuilding =
                buildingFilter.SelectedItem?.ToString() ?? "All buildings";

            string selectedType =
                typeFilter.SelectedItem?.ToString() ?? "All room types";

            string selectedStatus =
                statusFilter.SelectedItem?.ToString() ?? "All statuses";

            foreach (DataGridViewRow row in dgvRooms.Rows)
            {
                RoomRecord room = row.Tag as RoomRecord;

                if (room == null)
                    continue;

                bool matchesSearch =
                    room.RoomCode.ToLower().Contains(search) ||
                    room.Building.ToLower().Contains(search);

                bool matchesBuilding =
                    selectedBuilding == "All buildings" ||
                    room.Building == selectedBuilding;

                bool matchesType =
                    selectedType == "All room types" ||
                    room.Type == selectedType;

                bool matchesStatus =
                    selectedStatus == "All statuses" ||
                    room.Status == selectedStatus;

                row.Visible =
                    matchesSearch &&
                    matchesBuilding &&
                    matchesType &&
                    matchesStatus;


            }

        }


        private void BuildScheduleUI()
        {
            Panel schedulePanel = new Panel
            {
                Location = new Point(25, 560),
                Size = new Size(855, 420),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label title = MakeLabel("Schedule Room Assignments", 14, true);
            title.Location = new Point(20, 15);
            schedulePanel.Controls.Add(title);

            txtSubject = new TextBox
            {
                Location = new Point(20, 65),
                Size = new Size(180, 30)
            };

            txtFaculty = new TextBox
            {
                Location = new Point(215, 65),
                Size = new Size(180, 30)
            };

            cmbScheduleRoom = new ComboBox
            {
                Location = new Point(410, 65),
                Size = new Size(180, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbDay = new ComboBox
            {
                Location = new Point(605, 65),
                Size = new Size(220, 30),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            cmbDay.Items.AddRange(new object[]
            {
        "Monday", "Tuesday", "Wednesday",
        "Thursday", "Friday", "Saturday"
            });

            cmbDay.SelectedIndex = 0;

            timeStart = new DateTimePicker
            {
                Location = new Point(20, 110),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };

            timeEnd = new DateTimePicker
            {
                Location = new Point(215, 110),
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };

            Button btnSaveSchedule = MakeButton("Save Schedule");
            btnSaveSchedule.Location = new Point(410, 108);
            btnSaveSchedule.Width = 150;
            btnSaveSchedule.Click += (s, e) => SaveSchedule();

            dgvSchedules = new DataGridView
            {
                Location = new Point(20, 165),
                Size = new Size(805, 230),
                ReadOnly = true,
                AllowUserToAddRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgvSchedules.Columns.Add("Room", "Room");
            dgvSchedules.Columns.Add("Subject", "Subject");
            dgvSchedules.Columns.Add("Faculty", "Faculty");
            dgvSchedules.Columns.Add("Day", "Day");
            dgvSchedules.Columns.Add("Start", "Start Time");
            dgvSchedules.Columns.Add("End", "End Time");

            schedulePanel.Controls.AddRange(new Control[]
            {
        txtSubject,
        txtFaculty,
        cmbScheduleRoom,
        cmbDay,
        timeStart,
        timeEnd,
        btnSaveSchedule,
        dgvSchedules
            });

            Controls.Add(schedulePanel);

            RefreshScheduleRooms();
        }

        private void RefreshScheduleRooms()
        {
            if (cmbScheduleRoom == null)
                return;

            cmbScheduleRoom.Items.Clear();

            foreach (RoomRecord room in rooms)
            {
                if (room.Status == "Available")
                {
                    cmbScheduleRoom.Items.Add(room.RoomCode);
                }
            }

            if (cmbScheduleRoom.Items.Count > 0)
                cmbScheduleRoom.SelectedIndex = 0;

        }
        private void SaveSchedule()
        {
            string subject = txtSubject.Text.Trim();
            string faculty = txtFaculty.Text.Trim();

            if (string.IsNullOrWhiteSpace(subject) ||
                string.IsNullOrWhiteSpace(faculty) ||
                cmbScheduleRoom.SelectedItem == null ||
                cmbDay.SelectedItem == null)
            {
                MessageBox.Show("Please complete all schedule fields.");
                return;
            }

            string selectedRoom = cmbScheduleRoom.SelectedItem.ToString();
            string selectedDay = cmbDay.SelectedItem.ToString();

            TimeSpan start = timeStart.Value.TimeOfDay;
            TimeSpan end = timeEnd.Value.TimeOfDay;

            if (end <= start)
            {
                MessageBox.Show("End time must be later than start time.");
                return;
            }

            bool conflict = schedules.Any(existing =>
                existing.Room == selectedRoom &&
                existing.Day == selectedDay &&
                start < existing.End &&
                end > existing.Start
            );

            if (conflict)
            {
                MessageBox.Show("This room already has a schedule during that time.");
                return;
            }

            schedules.Add(new ScheduleRecord
            {
                Room = selectedRoom,
                Subject = subject,
                Faculty = faculty,
                Day = selectedDay,
                Start = start,
                End = end
            });

            RefreshScheduleTable();

            txtSubject.Clear();
            txtFaculty.Clear();

            MessageBox.Show("Schedule saved successfully!");
        }

        private void RefreshScheduleTable()
        {
            dgvSchedules.Rows.Clear();

            foreach (ScheduleRecord schedule in schedules)
            {
                dgvSchedules.Rows.Add(
                    schedule.Room,
                    schedule.Subject,
                    schedule.Faculty,
                    schedule.Day,
                    DateTime.Today.Add(schedule.Start).ToString("hh:mm tt"),
                    DateTime.Today.Add(schedule.End).ToString("hh:mm tt")
                );
            }
        }

        private void BuildAvailabilityUI()
        {
            Panel calendarPanel = new Panel
            {
                Location = new Point(25, 1000),
                Size = new Size(855, 350),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label title = MakeLabel("Visual Room Availability", 14, true);
            title.Location = new Point(20, 15);
            calendarPanel.Controls.Add(title);

            Label subtitle = MakeLabel(
                "Weekly room schedules from Monday to Saturday",
                9,
                false
            );
            subtitle.Location = new Point(20, 45);
            calendarPanel.Controls.Add(subtitle);

            dgvAvailability = new DataGridView
            {
                Location = new Point(20, 85),
                Size = new Size(805, 240),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                RowHeadersVisible = false,
                AutoSizeColumnsMode =
                    DataGridViewAutoSizeColumnsMode.Fill,
                SelectionMode =
                    DataGridViewSelectionMode.FullRowSelect
            };

            dgvAvailability.Columns.Add("Room", "Room");
            dgvAvailability.Columns.Add("Monday", "Monday");
            dgvAvailability.Columns.Add("Tuesday", "Tuesday");
            dgvAvailability.Columns.Add("Wednesday", "Wednesday");
            dgvAvailability.Columns.Add("Thursday", "Thursday");
            dgvAvailability.Columns.Add("Friday", "Friday");
            dgvAvailability.Columns.Add("Saturday", "Saturday");

            calendarPanel.Controls.Add(dgvAvailability);
            Controls.Add(calendarPanel);

            RefreshAvailabilityTable();



        }


        private void RefreshAvailabilityTable()
        {
            if (dgvAvailability == null)
                return;

            dgvAvailability.Rows.Clear();

            foreach (RoomRecord room in rooms)
            {
                int rowIndex = dgvAvailability.Rows.Add(
                    room.RoomCode,
                    "Available",
                    "Available",
                    "Available",
                    "Available",
                    "Available",
                    "Available"
                );

                foreach (ScheduleRecord schedule in schedules)
                {
                    if (schedule.Room == room.RoomCode)
                    {
                        int columnIndex = -1;

                        switch (schedule.Day)
                        {
                            case "Monday": columnIndex = 1; break;
                            case "Tuesday": columnIndex = 2; break;
                            case "Wednesday": columnIndex = 3; break;
                            case "Thursday": columnIndex = 4; break;
                            case "Friday": columnIndex = 5; break;
                            case "Saturday": columnIndex = 6; break;
                        }

                        if (columnIndex >= 1)
                        {
                            dgvAvailability.Rows[rowIndex]
                                .Cells[columnIndex].Value = "Occupied";
                        }
                    }
                }
            }
        }



    }

}
