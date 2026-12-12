namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class CreateSubjectOfferingDialog
    {
        private System.ComponentModel.IContainer components = null;
        private RoundedPanel card;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Panel divider;
        private System.Windows.Forms.Label subjectLabel;
        private System.Windows.Forms.ComboBox cboSubject;
        private System.Windows.Forms.Label programLabel;
        private System.Windows.Forms.ComboBox cboProgram;
        private System.Windows.Forms.Label yearLabel;
        private System.Windows.Forms.ComboBox cboYear;
        private System.Windows.Forms.Label sectionsLabel;
        private System.Windows.Forms.CheckedListBox checkedSections;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Button btnCreate;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.card = new RoundedPanel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.divider = new System.Windows.Forms.Panel();
            this.subjectLabel = new System.Windows.Forms.Label();
            this.cboSubject = new System.Windows.Forms.ComboBox();
            this.programLabel = new System.Windows.Forms.Label();
            this.cboProgram = new System.Windows.Forms.ComboBox();
            this.yearLabel = new System.Windows.Forms.Label();
            this.cboYear = new System.Windows.Forms.ComboBox();
            this.sectionsLabel = new System.Windows.Forms.Label();
            this.checkedSections = new System.Windows.Forms.CheckedListBox();
            this.btnCancel = new System.Windows.Forms.Button();
            this.btnCreate = new System.Windows.Forms.Button();
            this.card.Size = new System.Drawing.Size(500, 570);
            this.card.SuspendLayout();
            this.SuspendLayout();
            // Card surface
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.card.CornerRadius = 10;
            this.card.Dock = System.Windows.Forms.DockStyle.Fill;
            this.card.Margin = new System.Windows.Forms.Padding(0);
            this.card.Padding = new System.Windows.Forms.Padding(22);
            this.card.Controls.Add(this.btnCancel);
            this.card.Controls.Add(this.btnCreate);
            this.card.Controls.Add(this.checkedSections);
            this.card.Controls.Add(this.sectionsLabel);
            this.card.Controls.Add(this.cboYear);
            this.card.Controls.Add(this.yearLabel);
            this.card.Controls.Add(this.cboProgram);
            this.card.Controls.Add(this.programLabel);
            this.card.Controls.Add(this.cboSubject);
            this.card.Controls.Add(this.subjectLabel);
            this.card.Controls.Add(this.divider);
            this.card.Controls.Add(this.subtitleLabel);
            this.card.Controls.Add(this.titleLabel);
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 39, 37);
            this.titleLabel.Location = new System.Drawing.Point(22, 20);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Text = "Create Subject Offering";
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(78, 89, 87);
            this.subtitleLabel.Location = new System.Drawing.Point(22, 50);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Text = "Link a catalog subject to a program and its sections.";
            this.divider.BackColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.divider.Location = new System.Drawing.Point(22, 80);
            this.divider.Size = new System.Drawing.Size(436, 1);
            this.subjectLabel.AutoSize = true;
            this.subjectLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.subjectLabel.Location = new System.Drawing.Point(22, 101);
            this.subjectLabel.Text = "Catalog Subject";
            this.cboSubject.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboSubject.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboSubject.Items.AddRange(new object[] {
                "CS 301 — Algorithms & Complexity",
                "CS 402 — Machine Learning",
                "CS 105 — Discrete Structures"});
            this.cboSubject.Location = new System.Drawing.Point(22, 123);
            this.cboSubject.Size = new System.Drawing.Size(456, 28);
            this.cboSubject.SelectedIndex = 0;
            this.programLabel.AutoSize = true;
            this.programLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.programLabel.Location = new System.Drawing.Point(22, 167);
            this.programLabel.Text = "Academic Program";
            this.cboProgram.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboProgram.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboProgram.Items.AddRange(new object[] {
                "B.S. Computer Science (BSCS)",
                "B.S. Information Technology (BSIT)",
                "B.S. Computer Engineering (BSCPE)"});
            this.cboProgram.Location = new System.Drawing.Point(22, 189);
            this.cboProgram.Size = new System.Drawing.Size(456, 28);
            this.cboProgram.SelectedIndex = 0;
            this.yearLabel.AutoSize = true;
            this.yearLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.yearLabel.Location = new System.Drawing.Point(22, 233);
            this.yearLabel.Text = "Year Level";
            this.cboYear.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboYear.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboYear.Items.AddRange(new object[] { "1st Year", "2nd Year", "3rd Year", "4th Year" });
            this.cboYear.Location = new System.Drawing.Point(22, 255);
            this.cboYear.Size = new System.Drawing.Size(456, 28);
            this.cboYear.SelectedIndex = 2;
            this.sectionsLabel.AutoSize = true;
            this.sectionsLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.sectionsLabel.Location = new System.Drawing.Point(22, 299);
            this.sectionsLabel.Text = "Sections";
            this.checkedSections.CheckOnClick = true;
            this.checkedSections.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.checkedSections.Items.AddRange(new object[] {
                "BSCS-1A", "BSCS-1B", "BSCS-3A", "BSCS-3B", "BSCS-4A", "BSIT-2A", "BSCPE-3A"});
            this.checkedSections.Location = new System.Drawing.Point(22, 321);
            this.checkedSections.Size = new System.Drawing.Size(456, 148);
            this.btnCancel.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCancel.BackColor = System.Drawing.Color.White;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCancel.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(193, 207, 204);
            this.btnCancel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCancel.Location = new System.Drawing.Point(255, 502);
            this.btnCancel.Size = new System.Drawing.Size(100, 36);
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCreate.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.btnCreate.BackColor = System.Drawing.Color.FromArgb(0, 75, 69);
            this.btnCreate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCreate.FlatAppearance.BorderSize = 0;
            this.btnCreate.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.btnCreate.ForeColor = System.Drawing.Color.White;
            this.btnCreate.Location = new System.Drawing.Point(365, 502);
            this.btnCreate.Size = new System.Drawing.Size(103, 36);
            this.btnCreate.Text = "Create Offering";
            this.btnCreate.UseVisualStyleBackColor = false;
            // CreateSubjectOfferingDialog
            this.AcceptButton = this.btnCreate;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(247, 249, 247);
            this.ClientSize = new System.Drawing.Size(500, 570);
            this.Controls.Add(this.card);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "CreateSubjectOfferingDialog";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create Subject Offering";
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);
        }
    }
}
