using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class SubjectForm
    {
        private ComboBox cboProgram;
        private void InitializeProgramAppearance()
        {
            cboProgram = new ComboBox
            {
                Name = "cboProgram",
                DropDownStyle = ComboBoxStyle.DropDownList,
                Location = new Point(24, 294),
                Size = new Size(488, 28),
                DropDownWidth = 488
            };
            var caption = new Label
            {
                Text = "Program",
                Location = new Point(24, 272),
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold)
            };
            editorCard.Controls.Add(caption);
            editorCard.Controls.Add(cboProgram);
            lblUnits.Top += 66;
            lblTotalUnits.Top += 66;
            lblLectureUnits.Top += 66;
            lblLabUnits.Top += 66;
            nudLectureUnits.Top += 66;
            nudLabUnits.Top += 66;
            btnSave.Top += 45;
            btnCancel.Top += 45;
            btnDelete.Top += 45;
            editorCard.Height += 45;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height + 45);
        }

        private System.ComponentModel.IContainer components = null;
        private RoundedPanel editorCard;
        private Label lblHeader;
        private Label lblSubtitle;
        private Label lblCode;
        private Label lblTitle;
        private Label lblDepartment;
        private Label lblUnits;
        private Label lblTotalUnits;
        private Label lblLectureUnits;
        private Label lblLabUnits;
        private TextBox txtCode;
        private TextBox txtTitle;
        private ComboBox cboDepartment;
        private NumericUpDown nudLectureUnits;
        private NumericUpDown nudLabUnits;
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
            lblUnits = new Label();
            lblTotalUnits = new Label();
            lblLectureUnits = new Label();
            lblLabUnits = new Label();
            txtCode = new TextBox();
            txtTitle = new TextBox();
            cboDepartment = new ComboBox();
            nudLectureUnits = new NumericUpDown();
            nudLabUnits = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)nudLectureUnits).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudLabUnits).BeginInit();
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
            lblUnits.AutoSize = true;
            lblUnits.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblUnits.Location = new Point(24, 278);
            lblUnits.Text = "Total Units";
            lblTotalUnits.BorderStyle = BorderStyle.FixedSingle;
            lblTotalUnits.Font = new Font("Segoe UI", 9F);
            lblTotalUnits.Location = new Point(24, 300);
            lblTotalUnits.Name = "lblTotalUnits";
            lblTotalUnits.Size = new Size(100, 27);
            lblTotalUnits.Text = "0.0";
            lblTotalUnits.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalUnits.Padding = new Padding(4, 0, 0, 0);
            lblLectureUnits.AutoSize = true;
            lblLectureUnits.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLectureUnits.Location = new Point(190, 278);
            lblLectureUnits.Text = "Lec Units";
            lblLabUnits.AutoSize = true;
            lblLabUnits.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            lblLabUnits.Location = new Point(356, 278);
            lblLabUnits.Text = "Lab Units";
            ConfigureNumeric(nudLectureUnits, new Point(190, 300), 100, 0, 20, 0, 1);
            ConfigureNumeric(nudLabUnits, new Point(356, 300), 100, 0, 20, 0, 2);
            btnDelete.BackColor = Color.FromArgb(255, 247, 246);
            btnDelete.FlatAppearance.BorderColor = Color.FromArgb(224, 190, 186);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnDelete.ForeColor = Color.FromArgb(145, 54, 48);
            btnDelete.Location = new Point(24, 398);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(130, 38);
            btnDelete.TabIndex = 6;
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
            btnCancel.TabIndex = 5;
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
            btnSave.TabIndex = 4;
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
            editorCard.Controls.Add(lblUnits);
            editorCard.Controls.Add(lblTotalUnits);
            editorCard.Controls.Add(lblLectureUnits);
            editorCard.Controls.Add(lblLabUnits);
            editorCard.Controls.Add(nudLectureUnits);
            editorCard.Controls.Add(nudLabUnits);
            editorCard.Controls.Add(btnDelete);
            editorCard.Controls.Add(btnCancel);
            editorCard.Controls.Add(btnSave);
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            ((System.ComponentModel.ISupportInitialize)nudLectureUnits).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudLabUnits).EndInit();
            ResumeLayout(false);
        }

        private static void ConfigureNumeric(NumericUpDown control, Point location, int width, decimal minimum, decimal maximum, decimal value, int tabIndex)
        {
            control.Font = new Font("Segoe UI", 9F);
            control.Location = location;
            control.Minimum = minimum;
            control.Maximum = maximum;
            control.Value = value;
            control.Size = new Size(width, 27);
            control.TabIndex = tabIndex;
        }
    }
}
