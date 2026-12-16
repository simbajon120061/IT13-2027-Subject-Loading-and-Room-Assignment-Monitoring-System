using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class SubjectForm
    {
        private System.ComponentModel.IContainer components = null;
        private RoundedPanel editorCard;
        private Label lblHeader;
        private Label lblSubtitle;
        private Label lblCode;
        private Label lblTitle;
        private Label lblDepartment;
        private Label lblLectureHours;
        private Label lblLabHours;
        private TextBox txtCode;
        private TextBox txtTitle;
        private ComboBox cboDepartment;
        private NumericUpDown nudLectureHours;
        private NumericUpDown nudLabHours;
        private Label hoursHint;
        private Button btnSave;
        private Button btnCancel;
        private Button btnDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            editorCard = new RoundedPanel();
            lblHeader = new Label();
            lblSubtitle = new Label();
            lblCode = new Label();
            lblTitle = new Label();
            lblDepartment = new Label();
            lblLectureHours = new Label();
            lblLabHours = new Label();
            txtCode = new TextBox();
            txtTitle = new TextBox();
            cboDepartment = new ComboBox();
            nudLectureHours = new NumericUpDown();
            nudLabHours = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)nudLectureHours).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLabHours).BeginInit();
            SuspendLayout();

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(560, 490);
            Controls.Add(editorCard);
            Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "SubjectForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Add New Subject";

            editorCard.BackColor = Color.White;
            editorCard.BorderColor = Color.FromArgb(193, 207, 204);
            editorCard.CornerRadius = 10;
            editorCard.Location = new Point(12, 12);
            editorCard.Name = "editorCard";
            editorCard.Size = new Size(536, 466);
            editorCard.TabIndex = 0;

            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 14F, FontStyle.Bold, GraphicsUnit.Point);
            lblHeader.ForeColor = Color.FromArgb(30, 39, 37);
            lblHeader.Location = new Point(24, 20);
            lblHeader.Name = "lblHeader";
            lblHeader.Text = "Add New Subject";

            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Regular, GraphicsUnit.Point);
            lblSubtitle.ForeColor = Color.FromArgb(78, 89, 87);
            lblSubtitle.Location = new Point(25, 53);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Add a subject to the master curriculum catalog.";

            lblCode.AutoSize = true;
            lblCode.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblCode.Location = new Point(24, 92);
            lblCode.Text = "Subject Code";
            txtCode.BorderStyle = BorderStyle.FixedSingle;
            txtCode.Font = new Font("Segoe UI", 9F);
            txtCode.Location = new Point(24, 114);
            txtCode.MaxLength = 30;
            txtCode.Size = new Size(488, 27);
            txtCode.Name = "txtCode";
            txtCode.TabIndex = 0;

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblTitle.Location = new Point(24, 151);
            lblTitle.Text = "Subject Title";
            txtTitle.BorderStyle = BorderStyle.FixedSingle;
            txtTitle.Font = new Font("Segoe UI", 9F);
            txtTitle.Location = new Point(24, 173);
            txtTitle.MaxLength = 150;
            txtTitle.Size = new Size(488, 27);
            txtTitle.Name = "txtTitle";
            txtTitle.TabIndex = 1;

            lblDepartment.AutoSize = true;
            lblDepartment.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblDepartment.Location = new Point(24, 210);
            lblDepartment.Text = "Department";
            cboDepartment.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDepartment.Font = new Font("Segoe UI", 9F);
            cboDepartment.Location = new Point(24, 232);
            cboDepartment.Size = new Size(488, 28);
            cboDepartment.Name = "cboDepartment";
            cboDepartment.TabIndex = 2;

            lblLectureHours.AutoSize = true;
            lblLectureHours.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLectureHours.Location = new Point(24, 278);
            lblLectureHours.Text = "Lec Hrs";
            lblLabHours.AutoSize = true;
            lblLabHours.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLabHours.Location = new Point(280, 278);
            lblLabHours.Text = "Lab Hrs";

            ConfigureNumeric(nudLectureHours, new Point(24, 300), 232, 0, 20, 0, 3);
            ConfigureNumeric(nudLabHours, new Point(280, 300), 232, 0, 60, 0, 4);
            nudLectureHours.Name = "nudLectureHours";
            nudLabHours.Name = "nudLabHours";
            hoursHint = new Label
            {
                Name = "hoursHint", Text = "Units are calculated as Lec Hrs + Lab Hrs.",
                Location = new Point(24, 342), Size = new Size(488, 45),
                Font = new Font("Segoe UI", 8F), ForeColor = Color.FromArgb(78, 89, 87)
            };
            editorCard.Controls.Add(hoursHint);

            btnDelete.BackColor = Color.FromArgb(255, 247, 246);
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(224, 190, 186);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(145, 54, 48);
            btnDelete.Location = new Point(24, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 38);
            btnDelete.TabIndex = 7;
            btnDelete.Text = "Delete Subject";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Visible = false;

            btnCancel.BackColor = Color.White;
            btnCancel.FlatAppearance.BorderColor = Color.FromArgb(193, 207, 204);
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnCancel.ForeColor = Color.FromArgb(48, 62, 59);
            btnCancel.Location = new Point(342, 398);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(82, 38);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Cancel";
            btnCancel.DialogResult = DialogResult.Cancel;
            btnCancel.UseVisualStyleBackColor = false;

            btnSave.BackColor = Color.FromArgb(11, 83, 69);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(430, 398);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(82, 38);
            btnSave.TabIndex = 5;
            btnSave.Text = "Save Subject";
            btnSave.UseVisualStyleBackColor = false;

            editorCard.Controls.Add(lblHeader);
            editorCard.Controls.Add(lblSubtitle);
            editorCard.Controls.Add(lblCode);
            editorCard.Controls.Add(txtCode);
            editorCard.Controls.Add(lblTitle);
            editorCard.Controls.Add(txtTitle);
            editorCard.Controls.Add(lblDepartment);
            editorCard.Controls.Add(cboDepartment);
            editorCard.Controls.Add(lblLectureHours);
            editorCard.Controls.Add(lblLabHours);
            editorCard.Controls.Add(nudLectureHours);
            editorCard.Controls.Add(nudLabHours);
            editorCard.Controls.Add(btnDelete);
            editorCard.Controls.Add(btnCancel);
            editorCard.Controls.Add(btnSave);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ((System.ComponentModel.ISupportInitialize)nudLectureHours).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLabHours).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureNumeric(NumericUpDown control, Point location, int width, decimal minimum, decimal maximum, decimal value, int tabIndex)
        {
            control.Font = new Font("Segoe UI", 9F);
            control.Location = location;
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.DecimalPlaces = 2;
            control.Value = value;
            control.Size = new Size(width, 27);
            control.TabIndex = tabIndex;
        }
    }
}
