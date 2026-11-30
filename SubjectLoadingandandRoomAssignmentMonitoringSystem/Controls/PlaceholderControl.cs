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
    public partial class PlaceholderControl : UserControl
    {
        public PlaceholderControl(string title)
        {
            BackColor = Color.FromArgb(241, 244, 247);
            Controls.Add(new Label
            {
                Text = title + "\r\n\r\nThis page is coming soon.",
                Dock = DockStyle.Fill,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 14f),
                ForeColor = Color.FromArgb(75, 85, 99)
            });
        }


    }
}
