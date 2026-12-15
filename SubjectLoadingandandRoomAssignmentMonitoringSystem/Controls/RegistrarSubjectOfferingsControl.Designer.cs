using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarSubjectOfferingsControl
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TableLayoutPanel pageLayout;
        private RoundedPanel toolbarCard;
        private RoundedPanel listCard;
        private System.Windows.Forms.ComboBox programFilter;
        private System.Windows.Forms.ComboBox departmentFilter;
        private System.Windows.Forms.ComboBox subjectFilter;
        private System.Windows.Forms.ComboBox yearFilter;
        private System.Windows.Forms.TextBox searchBox;
        private System.Windows.Forms.Button btnCreateOffering;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewCheckBoxColumn colSelect;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferingId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUnits;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDay;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTerm;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProgram;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLoadingStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colAction;
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.programFilter = new System.Windows.Forms.ComboBox();
            this.departmentFilter = new System.Windows.Forms.ComboBox();
            this.subjectFilter = new System.Windows.Forms.ComboBox();
            this.yearFilter = new System.Windows.Forms.ComboBox();
            this.searchBox = new System.Windows.Forms.TextBox();
            this.btnCreateOffering = new System.Windows.Forms.Button();
            this.listCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colSelect = new System.Windows.Forms.DataGridViewCheckBoxColumn();
            this.colOfferingId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUnits = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDay = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTerm = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProgram = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colLoadingStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colAction = new System.Windows.Forms.DataGridViewButtonColumn();
            this.pageLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            this.listCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.SuspendLayout();
            //
            // pageLayout
            //
            this.pageLayout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.toolbarCard, 0, 0);
            this.pageLayout.Controls.Add(this.listCard, 0, 2);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.Padding = new System.Windows.Forms.Padding(24);
            this.pageLayout.RowCount = 3;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1280, 860);
            this.pageLayout.TabIndex = 0;
            //
            // toolbarCard
            //
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.Controls.Add(this.programFilter);
            this.toolbarCard.Controls.Add(this.departmentFilter);
            this.toolbarCard.Controls.Add(this.subjectFilter);
            this.toolbarCard.Controls.Add(this.yearFilter);
            this.toolbarCard.Controls.Add(this.searchBox);
            this.toolbarCard.Controls.Add(this.btnCreateOffering);
            this.toolbarCard.CornerRadius = 10;
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(24, 24);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(16, 10, 16, 10);
            this.toolbarCard.Size = new System.Drawing.Size(1232, 68);
            this.toolbarCard.TabIndex = 0;
            //
            // programFilter
            //
            this.programFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.programFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.programFilter.Items.AddRange(new object[] { "Program: B.S. Computer Science (BSCS)", "Program: B.S. Information Technology (BSIT)", "Program: B.S. Computer Engineering (BSCPE)" });
            this.programFilter.Location = new System.Drawing.Point(258, 18);
            this.programFilter.Name = "programFilter";
            this.programFilter.Size = new System.Drawing.Size(322, 28);
            this.programFilter.TabIndex = 0;
            this.programFilter.SelectedIndex = 0;
            //
            // departmentFilter
            //
            this.departmentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.departmentFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.departmentFilter.Location = new System.Drawing.Point(16, 18);
            this.departmentFilter.Name = "departmentFilter";
            this.departmentFilter.Size = new System.Drawing.Size(230, 28);
            this.departmentFilter.TabIndex = 0;
            //
            // yearFilter
            //
            this.yearFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yearFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.yearFilter.Items.AddRange(new object[] { "All Year Levels", "1st Year", "2nd Year", "3rd Year", "4th Year" });
            this.yearFilter.Location = new System.Drawing.Point(592, 18);
            this.yearFilter.Name = "yearFilter";
            this.yearFilter.Size = new System.Drawing.Size(118, 28);
            this.yearFilter.TabIndex = 1;
            this.yearFilter.SelectedIndex = 0;
            //
            // searchBox
            //
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchBox.Location = new System.Drawing.Point(872, 18);
            this.searchBox.Name = "searchBox";
            this.searchBox.AccessibleName = "Search class code or subject";
            this.searchBox.Size = new System.Drawing.Size(130, 27);
            this.searchBox.TabIndex = 2;
            //
            // subjectFilter
            //
            this.subjectFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.subjectFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.subjectFilter.Location = new System.Drawing.Point(722, 18);
            this.subjectFilter.Name = "subjectFilter";
            this.subjectFilter.Size = new System.Drawing.Size(140, 28);
            this.subjectFilter.TabIndex = 2;
            //
            // btnCreateOffering
            //
            this.btnCreateOffering.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCreateOffering.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.btnCreateOffering.FlatAppearance.BorderSize = 0;
            this.btnCreateOffering.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreateOffering.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCreateOffering.ForeColor = System.Drawing.Color.White;
            this.btnCreateOffering.Location = new System.Drawing.Point(1016, 15);
            this.btnCreateOffering.Name = "btnCreateOffering";
            this.btnCreateOffering.Size = new System.Drawing.Size(200, 36);
            this.btnCreateOffering.TabIndex = 2;
            this.btnCreateOffering.Text = "+   Add Subject";
            this.btnCreateOffering.UseVisualStyleBackColor = false;
            // 
            // listCard
            // 
            this.listCard.BackColor = System.Drawing.Color.White;
            this.listCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.listCard.Controls.Add(this.grid);
            this.listCard.CornerRadius = 10;
            this.listCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.listCard.Location = new System.Drawing.Point(24, 116);
            this.listCard.Margin = new System.Windows.Forms.Padding(0);
            this.listCard.Name = "listCard";
            this.listCard.Size = new System.Drawing.Size(1232, 226);
            this.listCard.TabIndex = 1;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(249)))), ((int)(((byte)(251)))), ((int)(((byte)(250)))));
            this.grid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.grid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(72)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle2.Padding = new System.Windows.Forms.Padding(16, 0, 8, 0);
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(61)))), ((int)(((byte)(72)))), ((int)(((byte)(70)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.grid.ColumnHeadersHeight = 40;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colSelect, this.colOfferingId, this.colSubject, this.colUnits, this.colDay, this.colTerm, this.colTime, this.colRoom, this.colProgram, this.colLoadingStatus, this.colAction });
            dataGridViewCellStyle7.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle7.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            dataGridViewCellStyle7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle7.Padding = new System.Windows.Forms.Padding(16, 0, 8, 0);
            dataGridViewCellStyle7.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(235)))), ((int)(((byte)(244)))), ((int)(((byte)(242)))));
            dataGridViewCellStyle7.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(43)))), ((int)(((byte)(42)))));
            dataGridViewCellStyle7.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle7;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.grid.Location = new System.Drawing.Point(0, 0);
            this.grid.MultiSelect = false;
            this.grid.Name = "grid";
            this.grid.ReadOnly = false;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 60;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1232, 226);
            this.grid.TabIndex = 0;
            //
            // colSelect
            //
            this.colSelect.FillWeight = 40F;
            this.colSelect.HeaderText = "";
            this.colSelect.MinimumWidth = 34;
            this.colSelect.Name = "colSelect";
            this.colSelect.ReadOnly = false;
            //
            // colOfferingId
            //
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Consolas", 8.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.colOfferingId.DefaultCellStyle = dataGridViewCellStyle3;
            this.colOfferingId.FillWeight = 92F;
            this.colOfferingId.HeaderText = "Code";
            this.colOfferingId.MinimumWidth = 6;
            this.colOfferingId.Name = "colOfferingId";
            this.colOfferingId.ReadOnly = true;
            // 
            // colSubject
            // 
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colSubject.DefaultCellStyle = dataGridViewCellStyle4;
            this.colSubject.FillWeight = 170F;
            this.colSubject.HeaderText = "Title";
            this.colSubject.MinimumWidth = 6;
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            // 
            // colUnits
            // 
            this.colUnits.FillWeight = 55F;
            this.colUnits.HeaderText = "Units";
            this.colUnits.MinimumWidth = 6;
            this.colUnits.Name = "colUnits";
            this.colUnits.ReadOnly = true;
            // 
            // colDay
            // 
            this.colDay.FillWeight = 70F;
            this.colDay.HeaderText = "Day";
            this.colDay.MinimumWidth = 6;
            this.colDay.Name = "colDay";
            this.colDay.ReadOnly = true;
            // colTerm
            this.colTerm.FillWeight = 105F;
            this.colTerm.HeaderText = "Term";
            this.colTerm.MinimumWidth = 6;
            this.colTerm.Name = "colTerm";
            this.colTerm.ReadOnly = true;
            // colTime
            this.colTime.FillWeight = 100F;
            this.colTime.HeaderText = "Time";
            this.colTime.MinimumWidth = 6;
            this.colTime.Name = "colTime";
            this.colTime.ReadOnly = true;
            // colRoom
            this.colRoom.FillWeight = 78F;
            this.colRoom.HeaderText = "Room";
            this.colRoom.MinimumWidth = 6;
            this.colRoom.Name = "colRoom";
            this.colRoom.ReadOnly = true;
            // colProgram
            this.colProgram.FillWeight = 70F;
            this.colProgram.HeaderText = "Program";
            this.colProgram.MinimumWidth = 6;
            this.colProgram.Name = "colProgram";
            this.colProgram.ReadOnly = true;
            // 
            // colLoadingStatus
            // 
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colLoadingStatus.DefaultCellStyle = dataGridViewCellStyle5;
            this.colLoadingStatus.FillWeight = 90F;
            this.colLoadingStatus.HeaderText = "Status";
            this.colLoadingStatus.MinimumWidth = 6;
            this.colLoadingStatus.Name = "colLoadingStatus";
            this.colLoadingStatus.ReadOnly = true;
            // 
            // colAction
            // 
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(0);
            this.colAction.DefaultCellStyle = dataGridViewCellStyle6;
            this.colAction.FillWeight = 82F;
            this.colAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colAction.HeaderText = "Actions";
            this.colAction.MinimumWidth = 6;
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.Text = "";
            this.colAction.UseColumnTextForButtonValue = false;
            // 
            // RegistrarSubjectOfferingsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "RegistrarSubjectOfferingsControl";
            this.Size = new System.Drawing.Size(1280, 860);
            this.pageLayout.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.listCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.ResumeLayout(false);
        }

        private void InitializeOfferingFiltersAppearance()
        {
            programFilter.Items.Clear();
            yearFilter.Items.Clear();
            yearFilter.Items.Add("All Year Levels");
            yearFilter.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            yearFilter.SelectedIndex = 0;
            btnCreateOffering.Text = "+   Create Subject Offering";
        }

        private partial class OfferingEditorDialog
        {
            private readonly ComboBox subject = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox term = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox program = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox department = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox year = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly TextBox sections = new TextBox();
            private readonly TextBox classCode = new TextBox
            {
                ReadOnly = true,
                TabStop = false
            };
            private readonly TextBox days = new TextBox();
            private readonly TextBox room = new TextBox();
            private readonly NumericUpDown units = new NumericUpDown
            {
                Minimum = 1,
                Maximum = 30
            };
            private readonly DateTimePicker startTime = new DateTimePicker
            {
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            private readonly DateTimePicker endTime = new DateTimePicker
            {
                Format = DateTimePickerFormat.Time,
                ShowUpDown = true
            };
            private readonly CheckBox active = new CheckBox
            {
                Text = "Published offering"
            };
#region Presentation and responsive layout
            private void AddRow(string label, Control input, int top)
            {
                Controls.Add(new Label { Text = label, Location = new System.Drawing.Point(18, top + 5), AutoSize = true });
                input.SetBounds(165, top, 249, 28);
                Controls.Add(input);
            }

#endregion
            private void InitializeOfferingEditorAppearance(SubjectOffering existing)
            {
                Text = existing == null ? "Create Subject Offering" : "Manage Subject Offering";
                StartPosition = FormStartPosition.CenterParent;
                FormBorderStyle = FormBorderStyle.FixedDialog;
                ClientSize = new System.Drawing.Size(500, 610);
                MaximizeBox = false;
                MinimizeBox = false;
                AddRow("Subject", subject, 18);
                AddRow("Academic term", term, 60);
                AddRow("Department", department, 102);
                AddRow("Program", program, 144);
                AddRow("Year level", year, 186);
                AddRow("Class code", classCode, 228);
                AddRow("Meeting days", days, 270);
                AddRow("Room", room, 312);
                AddRow("Units", units, 354);
                AddRow("Start time", startTime, 396);
                AddRow("End time", endTime, 438);
                AddRow("Sections", sections, 480);
            }

            private void InitializeOfferingStatusAppearance()
            {
                active.Location = new System.Drawing.Point(165, 518);
                active.AutoSize = true;
                Controls.Add(active);
            }

            private void InitializeOfferingEditorButtons(SubjectOffering existing)
            {
                var save = new Button
                {
                    Text = "Save",
                    Location = new System.Drawing.Point(318, 560),
                    Size = new System.Drawing.Size(78, 32)
                };
                save.Click += Save;
                var cancel = new Button
                {
                    Text = "Cancel",
                    Location = new System.Drawing.Point(406, 560),
                    Size = new System.Drawing.Size(78, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(save);
                Controls.Add(cancel);
                if (existing != null && existing.SubjectOfferingId > 0)
                {
                    var delete = new Button
                    {
                        Text = "Cancel offering",
                        Location = new System.Drawing.Point(18, 560),
                        Size = new System.Drawing.Size(120, 32)
                    };
                    delete.Click += CancelOffering_Click;
                    Controls.Add(delete);
                }

                AcceptButton = save;
                CancelButton = cancel;
            }
        }
    }
}
