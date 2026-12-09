using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public partial class SystemSettings : UserControl
    {
        public SystemSettings()
        {
            InitializeComponent();
            AutoScroll = true;
            Resize += SystemSettings_Resize;
            LayoutSettings();
        }

        private void SystemSettings_Resize(object sender, EventArgs e)
        {
            LayoutSettings();
        }

        private void LayoutSettings()
        {
            const int margin = 24;
            const int gap = 16;
            const int top = 78;

            int width = Math.Max(ClientSize.Width, 900);
            int panelWidth = Math.Max(360, (width - (margin * 2) - gap) / 2);
            int rightColumn = margin + panelWidth + gap;

            lblTitle.Location = new Point(margin, 20);

            pnlAcadTerm.SetBounds(margin, top, panelWidth, 341);
            pnlSchedRules.SetBounds(rightColumn, top, panelWidth, 341);
            pnlFacultyLoadLimits.SetBounds(margin, top + 341 + gap, panelWidth, 348);
            pnlSecurityBackup.SetBounds(rightColumn, top + 341 + gap, panelWidth, 348);

            int buttonsTop = top + 341 + gap + 348 + gap;
            btnResetToDefaults.Location = new Point(Math.Max(margin, width - margin - btnResetToDefaults.Width - btnSaveChanges.Width - gap), buttonsTop);
            btnSaveChanges.Location = new Point(width - margin - btnSaveChanges.Width, buttonsTop);
            AutoScrollMinSize = new Size(width, buttonsTop + btnSaveChanges.Height + margin);
        }
    }
}
