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
        private System.Windows.Forms.ComboBox yearFilter;
        private System.Windows.Forms.Button btnCreateOffering;
        private System.Windows.Forms.Button btnCopyPreviousTerm;
        private System.Windows.Forms.DataGridView grid;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOfferingId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSubject;
        private System.Windows.Forms.DataGridViewTextBoxColumn colProgramYear;
        private System.Windows.Forms.DataGridViewTextBoxColumn colSections;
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
            this.yearFilter = new System.Windows.Forms.ComboBox();
            this.btnCreateOffering = new System.Windows.Forms.Button();
            this.btnCopyPreviousTerm = new System.Windows.Forms.Button();
            this.listCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.colOfferingId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSubject = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colProgramYear = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colSections = new System.Windows.Forms.DataGridViewTextBoxColumn();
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
            this.toolbarCard.Controls.Add(this.yearFilter);
            this.toolbarCard.Controls.Add(this.btnCopyPreviousTerm);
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
            this.programFilter.Location = new System.Drawing.Point(16, 18);
            this.programFilter.Name = "programFilter";
            this.programFilter.Size = new System.Drawing.Size(322, 28);
            this.programFilter.TabIndex = 0;
            this.programFilter.SelectedIndex = 0;
            //
            // yearFilter
            //
            this.yearFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.yearFilter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.yearFilter.Items.AddRange(new object[] { "All Year Levels", "1st Year", "2nd Year", "3rd Year", "4th Year" });
            this.yearFilter.Location = new System.Drawing.Point(350, 18);
            this.yearFilter.Name = "yearFilter";
            this.yearFilter.Size = new System.Drawing.Size(118, 28);
            this.yearFilter.TabIndex = 1;
            this.yearFilter.SelectedIndex = 0;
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
            // btnCopyPreviousTerm
            //
            this.btnCopyPreviousTerm.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnCopyPreviousTerm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(248)))), ((int)(((byte)(246)))));
            this.btnCopyPreviousTerm.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(212)))), ((int)(((byte)(205)))));
            this.btnCopyPreviousTerm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCopyPreviousTerm.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCopyPreviousTerm.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.btnCopyPreviousTerm.Location = new System.Drawing.Point(808, 15);
            this.btnCopyPreviousTerm.Name = "btnCopyPreviousTerm";
            this.btnCopyPreviousTerm.Size = new System.Drawing.Size(190, 36);
            this.btnCopyPreviousTerm.TabIndex = 2;
            this.btnCopyPreviousTerm.Text = "Copy from Previous Term";
            this.btnCopyPreviousTerm.UseVisualStyleBackColor = false;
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
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.colOfferingId, this.colSubject, this.colProgramYear, this.colSections, this.colLoadingStatus, this.colAction });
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
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 60;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1232, 226);
            this.grid.TabIndex = 0;
            //
            // colOfferingId
            //
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Consolas", 8.5F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.colOfferingId.DefaultCellStyle = dataGridViewCellStyle3;
            this.colOfferingId.FillWeight = 92F;
            this.colOfferingId.HeaderText = "Offering ID";
            this.colOfferingId.MinimumWidth = 6;
            this.colOfferingId.Name = "colOfferingId";
            this.colOfferingId.ReadOnly = true;
            //
            // colSubject
            //
            dataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.colSubject.DefaultCellStyle = dataGridViewCellStyle4;
            this.colSubject.FillWeight = 225F;
            this.colSubject.HeaderText = "Subject";
            this.colSubject.MinimumWidth = 6;
            this.colSubject.Name = "colSubject";
            this.colSubject.ReadOnly = true;
            //
            // colProgramYear
            //
            this.colProgramYear.FillWeight = 128F;
            this.colProgramYear.HeaderText = "Program & Year";
            this.colProgramYear.MinimumWidth = 6;
            this.colProgramYear.Name = "colProgramYear";
            this.colProgramYear.ReadOnly = true;
            //
            // colSections
            //
            this.colSections.FillWeight = 132F;
            this.colSections.HeaderText = "Sections";
            this.colSections.MinimumWidth = 6;
            this.colSections.Name = "colSections";
            this.colSections.ReadOnly = true;
            //
            // colLoadingStatus
            //
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            this.colLoadingStatus.DefaultCellStyle = dataGridViewCellStyle5;
            this.colLoadingStatus.FillWeight = 156F;
            this.colLoadingStatus.HeaderText = "Loading Status";
            this.colLoadingStatus.MinimumWidth = 6;
            this.colLoadingStatus.Name = "colLoadingStatus";
            this.colLoadingStatus.ReadOnly = true;
            //
            // colAction
            //
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(0);
            this.colAction.DefaultCellStyle = dataGridViewCellStyle6;
            this.colAction.FillWeight = 132F;
            this.colAction.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.colAction.HeaderText = "Action";
            this.colAction.MinimumWidth = 6;
            this.colAction.Name = "colAction";
            this.colAction.ReadOnly = true;
            this.colAction.Text = "Manage Load";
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
                DropDownStyle = ComboBoxStyle.DropDown
            };
            private readonly Label subjectDetails = new Label
            {
                AutoSize = false,
                Font = new System.Drawing.Font("Segoe UI", 7.5F),
                ForeColor = System.Drawing.Color.FromArgb(78, 89, 87),
                TextAlign = System.Drawing.ContentAlignment.MiddleLeft
            };
            private readonly TextBox termSubjectCode = new TextBox { BorderStyle = BorderStyle.FixedSingle, MaxLength = 30 };
            private readonly ComboBox term = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox program = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly ComboBox year = new ComboBox
            {
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            private readonly SectionPickerControl sections = new SectionPickerControl();
            private readonly CheckBox active = new CheckBox
            {
                Text = "Active offering"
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
                ClientSize = new System.Drawing.Size(430, 420);
                MaximizeBox = false;
                MinimizeBox = false;
                AddRow("Academic term", term, 18);
                AddRow("Program", program, 66);
                AddRow("Subject", subject, 114);
                subjectDetails.Location = new System.Drawing.Point(165, 145);
                subjectDetails.Size = new System.Drawing.Size(249, 36);
                Controls.Add(subjectDetails);
                AddRow("Term subject code", termSubjectCode, 190);
                AddRow("Year level", year, 234);
                AddRow("Sections", sections, 282);
            }

            private void InitializeOfferingStatusAppearance()
            {
                active.Location = new System.Drawing.Point(165, 326);
                active.AutoSize = true;
                Controls.Add(active);
            }

            private void InitializeOfferingEditorButtons(SubjectOffering existing)
            {
                saveButton = new Button
                {
                    Text = "Save",
                    Location = new System.Drawing.Point(248, 372),
                    Size = new System.Drawing.Size(78, 32)
                };
                saveButton.Click += Save;
                var cancel = new Button
                {
                    Text = "Cancel",
                    Location = new System.Drawing.Point(336, 372),
                    Size = new System.Drawing.Size(78, 32),
                    DialogResult = DialogResult.Cancel
                };
                Controls.Add(saveButton);
                Controls.Add(cancel);
                if (existing == null)
                {
                    saveAndAddButton = new Button
                    {
                        Text = "Save and Add Another",
                        Location = new System.Drawing.Point(125, 372),
                        Size = new System.Drawing.Size(116, 32),
                        Font = new System.Drawing.Font("Segoe UI", 7.5F, System.Drawing.FontStyle.Bold),
                        BackColor = System.Drawing.Color.FromArgb(242, 248, 246),
                        ForeColor = System.Drawing.Color.FromArgb(0, 75, 69),
                        FlatStyle = FlatStyle.Flat
                    };
                    saveAndAddButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(190, 212, 205);
                    saveAndAddButton.Click += SaveAndAddAnother;
                    Controls.Add(saveAndAddButton);
                }
                if (existing != null)
                {
                    var delete = new Button
                    {
                        Text = "Delete",
                        Location = new System.Drawing.Point(18, 372),
                        Size = new System.Drawing.Size(78, 32)
                    };
                    delete.Click += DeleteOffering_Click;
                    Controls.Add(delete);
                }

                AcceptButton = saveButton;
                CancelButton = cancel;
            }
        }
    }
}
