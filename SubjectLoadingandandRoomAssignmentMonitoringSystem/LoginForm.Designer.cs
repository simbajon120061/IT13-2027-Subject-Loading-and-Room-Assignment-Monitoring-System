using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

#region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.brandPanel = new System.Windows.Forms.Panel();
            this.brandMark = new System.Windows.Forms.Label();
            this.lblAppName = new System.Windows.Forms.Label();
            this.lblAppTagline = new System.Windows.Forms.Label();
            this.lblBrandHeading = new System.Windows.Forms.Label();
            this.lblBrandBody = new System.Windows.Forms.Label();
            this.lblBrandFeatures = new System.Windows.Forms.Label();
            this.lblBrandFooter = new System.Windows.Forms.Label();
            this.loginPanel = new System.Windows.Forms.Panel();
            this.card = new System.Windows.Forms.Panel();
            this.lblEyebrow = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.lblEmailIcon = new System.Windows.Forms.Label();
            this.txtUsername = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.lblPasswordIcon = new System.Windows.Forms.Label();
            this.txtPassword = new System.Windows.Forms.TextBox();
            this.cbShowHide = new System.Windows.Forms.CheckBox();
            this.lblForgotPassword = new System.Windows.Forms.Label();
            this.lblError = new System.Windows.Forms.Label();
            this.btnLogin = new System.Windows.Forms.Button();
            this.lblFooter = new System.Windows.Forms.Label();
            this.lblVersion = new System.Windows.Forms.Label();
            this.brandPanel.SuspendLayout();
            this.loginPanel.SuspendLayout();
            this.card.SuspendLayout();
            this.SuspendLayout();
            // 
            // brandPanel
            // 
            this.brandPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.brandPanel.Controls.Add(this.brandMark);
            this.brandPanel.Controls.Add(this.lblAppName);
            this.brandPanel.Controls.Add(this.lblAppTagline);
            this.brandPanel.Controls.Add(this.lblBrandHeading);
            this.brandPanel.Controls.Add(this.lblBrandBody);
            this.brandPanel.Controls.Add(this.lblBrandFeatures);
            this.brandPanel.Controls.Add(this.lblBrandFooter);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(390, 560);
            this.brandPanel.TabIndex = 0;
            this.brandPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.brandPanel_Paint);
            // 
            // brandMark
            // 
            this.brandMark.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.brandMark.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.brandMark.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.brandMark.Location = new System.Drawing.Point(42, 46);
            this.brandMark.Name = "brandMark";
            this.brandMark.Size = new System.Drawing.Size(52, 52);
            this.brandMark.TabIndex = 0;
            this.brandMark.Text = "AP";
            this.brandMark.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblAppName
            // 
            this.lblAppName.AutoSize = true;
            this.lblAppName.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold);
            this.lblAppName.ForeColor = System.Drawing.Color.White;
            this.lblAppName.Location = new System.Drawing.Point(108, 49);
            this.lblAppName.Name = "lblAppName";
            this.lblAppName.Size = new System.Drawing.Size(198, 35);
            this.lblAppName.TabIndex = 1;
            this.lblAppName.Text = "Academic Pulse";
            // 
            // lblAppTagline
            // 
            this.lblAppTagline.AutoSize = true;
            this.lblAppTagline.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblAppTagline.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(182)))), ((int)(((byte)(220)))), ((int)(((byte)(212)))));
            this.lblAppTagline.Location = new System.Drawing.Point(110, 78);
            this.lblAppTagline.Name = "lblAppTagline";
            this.lblAppTagline.Size = new System.Drawing.Size(224, 20);
            this.lblAppTagline.TabIndex = 2;
            this.lblAppTagline.Text = "Academic scheduling workspace";
            // 
            // lblBrandHeading
            // 
            this.lblBrandHeading.Font = new System.Drawing.Font("Segoe UI", 25F, System.Drawing.FontStyle.Bold);
            this.lblBrandHeading.ForeColor = System.Drawing.Color.White;
            this.lblBrandHeading.Location = new System.Drawing.Point(42, 177);
            this.lblBrandHeading.Name = "lblBrandHeading";
            this.lblBrandHeading.Size = new System.Drawing.Size(300, 108);
            this.lblBrandHeading.TabIndex = 3;
            this.lblBrandHeading.Text = "A clearer way to plan every class.";
            // 
            // lblBrandBody
            // 
            this.lblBrandBody.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblBrandBody.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(231)))), ((int)(((byte)(225)))));
            this.lblBrandBody.Location = new System.Drawing.Point(44, 300);
            this.lblBrandBody.Name = "lblBrandBody";
            this.lblBrandBody.Size = new System.Drawing.Size(286, 50);
            this.lblBrandBody.TabIndex = 4;
            this.lblBrandBody.Text = "Coordinate subject loading, room assignments, and schedule updates in one place.";
            // 
            // lblBrandFeatures
            // 
            this.lblBrandFeatures.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblBrandFeatures.ForeColor = System.Drawing.Color.White;
            this.lblBrandFeatures.Location = new System.Drawing.Point(45, 382);
            this.lblBrandFeatures.Name = "lblBrandFeatures";
            this.lblBrandFeatures.Size = new System.Drawing.Size(285, 80);
            this.lblBrandFeatures.TabIndex = 5;
            this.lblBrandFeatures.Text = "✓  Teaching load visibility\r\n\r\n✓  Room and schedule coordination\r\n\r\n✓  Request up" +
    "dates in one workspace";
            // 
            // lblBrandFooter
            // 
            this.lblBrandFooter.AutoSize = true;
            this.lblBrandFooter.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblBrandFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(158)))), ((int)(((byte)(204)))), ((int)(((byte)(195)))));
            this.lblBrandFooter.Location = new System.Drawing.Point(44, 517);
            this.lblBrandFooter.Name = "lblBrandFooter";
            this.lblBrandFooter.Size = new System.Drawing.Size(216, 19);
            this.lblBrandFooter.TabIndex = 6;
            this.lblBrandFooter.Text = "SECURE ACADEMIC OPERATIONS";
            // 
            // loginPanel
            // 
            this.loginPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(247)))));
            this.loginPanel.Controls.Add(this.card);
            this.loginPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.loginPanel.Location = new System.Drawing.Point(390, 0);
            this.loginPanel.Name = "loginPanel";
            this.loginPanel.Size = new System.Drawing.Size(510, 560);
            this.loginPanel.TabIndex = 1;
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.Controls.Add(this.lblEyebrow);
            this.card.Controls.Add(this.lblTitle);
            this.card.Controls.Add(this.lblSubtitle);
            this.card.Controls.Add(this.label3);
            this.card.Controls.Add(this.lblEmailIcon);
            this.card.Controls.Add(this.txtUsername);
            this.card.Controls.Add(this.label4);
            this.card.Controls.Add(this.lblPasswordIcon);
            this.card.Controls.Add(this.txtPassword);
            this.card.Controls.Add(this.cbShowHide);
            this.card.Controls.Add(this.lblForgotPassword);
            this.card.Controls.Add(this.lblError);
            this.card.Controls.Add(this.btnLogin);
            this.card.Controls.Add(this.lblFooter);
            this.card.Controls.Add(this.lblVersion);
            this.card.Location = new System.Drawing.Point(54, 42);
            this.card.Name = "card";
            this.card.Size = new System.Drawing.Size(402, 476);
            this.card.TabIndex = 0;
            this.card.Paint += new System.Windows.Forms.PaintEventHandler(this.card_Paint);
            this.card.Resize += new System.EventHandler(this.card_Resize);
            // 
            // lblEyebrow
            // 
            this.lblEyebrow.AutoSize = true;
            this.lblEyebrow.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.lblEyebrow.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(112)))), ((int)(((byte)(101)))));
            this.lblEyebrow.Location = new System.Drawing.Point(38, 39);
            this.lblEyebrow.Name = "lblEyebrow";
            this.lblEyebrow.Size = new System.Drawing.Size(118, 19);
            this.lblEyebrow.TabIndex = 0;
            this.lblEyebrow.Text = "WELCOME BACK";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(43)))), ((int)(((byte)(42)))));
            this.lblTitle.Location = new System.Drawing.Point(37, 60);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(320, 40);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Sign in";
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(108)))), ((int)(((byte)(105)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 104);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(322, 36);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Use your institutional account to access your workspace.";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(57)))), ((int)(((byte)(56)))));
            this.label3.Location = new System.Drawing.Point(40, 157);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(91, 20);
            this.label3.TabIndex = 3;
            this.label3.Text = "USERNAME";
            // 
            // lblEmailIcon
            // 
            this.lblEmailIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 10F);
            this.lblEmailIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblEmailIcon.Location = new System.Drawing.Point(21, 180);
            this.lblEmailIcon.Name = "lblEmailIcon";
            this.lblEmailIcon.Size = new System.Drawing.Size(22, 30);
            this.lblEmailIcon.TabIndex = 4;
            this.lblEmailIcon.Text = "✉";
            this.lblEmailIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtUsername
            // 
            this.txtUsername.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            this.txtUsername.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtUsername.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(49)))), ((int)(((byte)(47)))));
            this.txtUsername.Location = new System.Drawing.Point(43, 181);
            this.txtUsername.Name = "txtUsername";
            this.txtUsername.Size = new System.Drawing.Size(316, 30);
            this.txtUsername.TabIndex = 0;
            this.txtUsername.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(57)))), ((int)(((byte)(56)))));
            this.label4.Location = new System.Drawing.Point(40, 232);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(91, 20);
            this.label4.TabIndex = 6;
            this.label4.Text = "PASSWORD";
            // 
            // lblPasswordIcon
            // 
            this.lblPasswordIcon.Font = new System.Drawing.Font("Segoe UI Symbol", 10F);
            this.lblPasswordIcon.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(100)))), ((int)(((byte)(91)))));
            this.lblPasswordIcon.Location = new System.Drawing.Point(18, 256);
            this.lblPasswordIcon.Name = "lblPasswordIcon";
            this.lblPasswordIcon.Size = new System.Drawing.Size(22, 30);
            this.lblPasswordIcon.TabIndex = 7;
            this.lblPasswordIcon.Text = "♢";
            this.lblPasswordIcon.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txtPassword
            // 
            this.txtPassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(252)))), ((int)(((byte)(251)))));
            this.txtPassword.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtPassword.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(49)))), ((int)(((byte)(47)))));
            this.txtPassword.Location = new System.Drawing.Point(43, 256);
            this.txtPassword.Name = "txtPassword";
            this.txtPassword.Size = new System.Drawing.Size(316, 30);
            this.txtPassword.TabIndex = 1;
            this.txtPassword.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txtPassword.UseSystemPasswordChar = true;
            // 
            // cbShowHide
            // 
            this.cbShowHide.AutoSize = true;
            this.cbShowHide.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.cbShowHide.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(92)))), ((int)(((byte)(88)))));
            this.cbShowHide.Location = new System.Drawing.Point(41, 300);
            this.cbShowHide.Name = "cbShowHide";
            this.cbShowHide.Size = new System.Drawing.Size(134, 24);
            this.cbShowHide.TabIndex = 2;
            this.cbShowHide.Text = "Show password";
            this.cbShowHide.CheckedChanged += new System.EventHandler(this.cbShowHide_CheckedChanged);
            // 
            // lblForgotPassword
            // 
            this.lblForgotPassword.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.lblForgotPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(85)))), ((int)(((byte)(101)))), ((int)(((byte)(97)))));
            this.lblForgotPassword.Location = new System.Drawing.Point(173, 299);
            this.lblForgotPassword.Name = "lblForgotPassword";
            this.lblForgotPassword.Size = new System.Drawing.Size(186, 20);
            this.lblForgotPassword.TabIndex = 10;
            this.lblForgotPassword.Text = "Password help? Contact the registrar";
            this.lblForgotPassword.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblError
            // 
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(174)))), ((int)(((byte)(44)))), ((int)(((byte)(42)))));
            this.lblError.Location = new System.Drawing.Point(42, 329);
            this.lblError.Name = "lblError";
            this.lblError.Size = new System.Drawing.Size(316, 23);
            this.lblError.TabIndex = 11;
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnLogin
            // 
            this.btnLogin.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(88)))), ((int)(((byte)(80)))));
            this.btnLogin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogin.FlatAppearance.BorderSize = 0;
            this.btnLogin.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(65)))), ((int)(((byte)(59)))));
            this.btnLogin.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(107)))), ((int)(((byte)(97)))));
            this.btnLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogin.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogin.ForeColor = System.Drawing.Color.White;
            this.btnLogin.Location = new System.Drawing.Point(42, 357);
            this.btnLogin.Name = "btnLogin";
            this.btnLogin.Size = new System.Drawing.Size(317, 44);
            this.btnLogin.TabIndex = 3;
            this.btnLogin.Text = "Sign in to Academic Pulse  →";
            this.btnLogin.UseVisualStyleBackColor = false;
            this.btnLogin.Click += new System.EventHandler(this.btnLogin_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(113)))), ((int)(((byte)(110)))));
            this.lblFooter.Location = new System.Drawing.Point(42, 423);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(220, 21);
            this.lblFooter.TabIndex = 13;
            this.lblFooter.Text = "Authorized users only";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblVersion
            // 
            this.lblVersion.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.lblVersion.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(113)))), ((int)(((byte)(110)))));
            this.lblVersion.Location = new System.Drawing.Point(273, 423);
            this.lblVersion.Name = "lblVersion";
            this.lblVersion.Size = new System.Drawing.Size(86, 21);
            this.lblVersion.TabIndex = 14;
            this.lblVersion.Text = "v2.4.8";
            this.lblVersion.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(247)))));
            this.ClientSize = new System.Drawing.Size(900, 560);
            this.Controls.Add(this.loginPanel);
            this.Controls.Add(this.brandPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Academic Pulse | Sign in";
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.loginPanel.ResumeLayout(false);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.ResumeLayout(false);

        }

#endregion
        private System.Windows.Forms.Panel brandPanel;
        private System.Windows.Forms.Label brandMark, lblAppName, lblAppTagline, lblBrandHeading, lblBrandBody, lblBrandFeatures, lblBrandFooter;
        private System.Windows.Forms.Panel loginPanel, card;
        private System.Windows.Forms.Label lblEyebrow, lblTitle, lblSubtitle, label3, label4;
        private System.Windows.Forms.TextBox txtUsername, txtPassword;
        private System.Windows.Forms.Label lblEmailIcon, lblPasswordIcon, lblForgotPassword, lblFooter, lblVersion, lblError;
        private System.Windows.Forms.CheckBox cbShowHide;
        private System.Windows.Forms.Button btnLogin;
#region Presentation and responsive layout
        private void card_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var pen = new Pen(Color.FromArgb(210, 222, 218), 1F))
            using (var path = RoundedPath(new Rectangle(0, 0, card.Width - 1, card.Height - 1), 16))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        private void card_Resize(object sender, EventArgs e)
        {
            ApplyRoundedRegion(card, 16);
            card.Invalidate();
        }

        private void brandPanel_Paint(object sender, PaintEventArgs e)
        {
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var wash = new SolidBrush(Color.FromArgb(20, 255, 255, 255)))
            {
                e.Graphics.FillEllipse(wash, 250, -90, 260, 260);
                e.Graphics.FillEllipse(wash, -145, 405, 310, 310);
            }

            using (var line = new Pen(Color.FromArgb(65, 211, 234, 228), 1F))
                e.Graphics.DrawLine(line, 43, 356, 325, 356);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            if (control == null || control.Width < 2 || control.Height < 2)
                return;
            using (var path = RoundedPath(new Rectangle(0, 0, control.Width, control.Height), radius))
            {
                if (control.Region != null)
                    control.Region.Dispose();
                control.Region = new Region(path);
            }
        }

        private static GraphicsPath RoundedPath(Rectangle bounds, int radius)
        {
            int diameter = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            var path = new GraphicsPath();
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }

#endregion
        private void InitializeLoginAppearance()
        {
            AcceptButton = btnLogin;
            txtPassword.UseSystemPasswordChar = true;
            lblError.Text = "";
            ApplyRoundedRegion(card, 16);
            ApplyRoundedRegion(btnLogin, 8);
            ApplyRoundedRegion(brandMark, 14);
            lblEmailIcon.BringToFront();
            lblPasswordIcon.BringToFront();
        }
    }
}
