using System.Drawing;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class ClassCalendarForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblClass;
        private Label lblEnrollment;
        private Panel calendarScrollPanel;
        private Panel calendarCanvas;
        private Button btnClose;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblClass = new Label();
            lblEnrollment = new Label();
            calendarScrollPanel = new Panel();
            calendarCanvas = new Panel();
            btnClose = new Button();
            SuspendLayout();

            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1260, 800);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "ClassCalendarForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Text = "Class Calendar";

            lblClass.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblClass.ForeColor = Color.FromArgb(31, 40, 39);
            lblClass.Location = new Point(20, 17);
            lblClass.Name = "lblClass";
            lblClass.Size = new Size(850, 30);
            lblClass.TabIndex = 0;
            lblClass.Text = "Subject · Section";

            lblEnrollment.Font = new Font("Segoe UI", 8.5F);
            lblEnrollment.ForeColor = Color.FromArgb(77, 91, 89);
            lblEnrollment.Location = new Point(22, 51);
            lblEnrollment.Name = "lblEnrollment";
            lblEnrollment.Size = new Size(980, 24);
            lblEnrollment.TabIndex = 1;
            lblEnrollment.Text = "0 students";

            calendarScrollPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            calendarScrollPanel.AutoScroll = true;
            calendarScrollPanel.BackColor = Color.White;
            calendarScrollPanel.BorderStyle = BorderStyle.FixedSingle;
            calendarScrollPanel.Location = new Point(18, 86);
            calendarScrollPanel.Name = "calendarScrollPanel";
            calendarScrollPanel.Size = new Size(1224, 650);
            calendarScrollPanel.TabIndex = 2;

            calendarCanvas.BackColor = Color.White;
            calendarCanvas.Location = new Point(0, 0);
            calendarCanvas.Name = "calendarCanvas";
            calendarCanvas.Size = new Size(1200, 670);
            calendarCanvas.TabIndex = 0;
            calendarScrollPanel.Controls.Add(calendarCanvas);

            btnClose.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnClose.BackColor = Color.FromArgb(0, 69, 65);
            btnClose.FlatAppearance.BorderSize = 0;
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(1144, 752);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(98, 34);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += (sender, args) => Close();

            Controls.Add(lblClass);
            Controls.Add(lblEnrollment);
            Controls.Add(calendarScrollPanel);
            Controls.Add(btnClose);
            AcceptButton = btnClose;
            ResumeLayout(false);
        }
    }
}
