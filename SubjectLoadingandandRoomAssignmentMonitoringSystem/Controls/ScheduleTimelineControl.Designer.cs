using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    internal sealed partial class ScheduleTimelineControl
    {
        private IContainer components;
        private ToolTip meetingToolTip;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new Container();
            meetingToolTip = new ToolTip(components) { InitialDelay = 200, ReshowDelay = 100, AutoPopDelay = 15000 };
            Name = "weeklyTimetableGrid";
            BackColor = Color.White;
            Dock = DockStyle.Fill;
            Margin = Padding.Empty;
            Padding = Padding.Empty;
            AutoScroll = false;
            DoubleBuffered = true;
            ResizeRedraw = true;
            Font = new Font("Segoe UI", 8F);
            Paint += PaintTimeline;
        }

        private void PaintTimeline(object sender, PaintEventArgs e)
        {
            if (ClientSize.Width <= LeftGutter || ClientSize.Height <= HeaderHeight) return;
            Graphics graphics = e.Graphics;
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            int dayWidth = Math.Max(1, (ClientSize.Width - LeftGutter - 1) / days.Length);
            int right = LeftGutter + days.Length * dayWidth;
            int bottom = TimelineY(SchedulingHours.LastMinute);
            using (var header = new SolidBrush(Color.FromArgb(241, 244, 243)))
            using (var line = new Pen(Color.FromArgb(218, 226, 224)))
            using (var dayFont = new Font("Segoe UI", 7.5F, FontStyle.Bold))
            using (var timeFont = new Font("Segoe UI", 7F))
            {
                graphics.FillRectangle(header, LeftGutter, 0, right - LeftGutter, HeaderHeight);
                for (int day = 0; day < days.Length; day++)
                {
                    int x = LeftGutter + day * dayWidth;
                    TextRenderer.DrawText(graphics, days[day], dayFont, new Rectangle(x + 2, 0, dayWidth - 4, HeaderHeight), Color.FromArgb(0, 75, 69), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                    graphics.DrawLine(line, x, 0, x, bottom);
                }
                graphics.DrawLine(line, right, 0, right, bottom);
                for (int minute = FirstMinute; minute <= SchedulingHours.LastMinute; minute += 30)
                {
                    int y = TimelineY(minute);
                    TextRenderer.DrawText(graphics, FormatTimelineTime(TimeSpan.FromMinutes(minute)), timeFont, new Rectangle(0, y - 7, LeftGutter - 8, 14), Color.FromArgb(77, 91, 89), TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    graphics.DrawLine(line, LeftGutter, y, right, y);
                }
            }
            foreach (var meeting in Meetings()) PaintMeeting(graphics, meeting);
            if (schedules.Count == 0)
                TextRenderer.DrawText(graphics, "No schedules are available for this section and day.", Font, new Rectangle(LeftGutter, HeaderHeight, right - LeftGutter, Math.Max(1, bottom - HeaderHeight)), Color.FromArgb(108, 119, 117), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
        }

        private void PaintMeeting(Graphics graphics, TimelineMeeting meeting)
        {
            Rectangle bounds = meeting.Bounds;
            if (bounds.Width < 3 || bounds.Height < 3) return;
            bool conflict = conflicts.Contains(meeting.Schedule.ScheduleId);
            bool selected = selectedId == meeting.Schedule.ScheduleId;
            Color fill = conflict ? Color.FromArgb(255, 232, 230) : Color.FromArgb(218, 250, 231);
            Color ink = conflict ? Color.FromArgb(177, 24, 24) : Color.FromArgb(21, 91, 55);
            Color border = selected ? Color.FromArgb(0, 75, 69) : conflict ? Color.FromArgb(211, 50, 50) : Color.FromArgb(71, 166, 110);
            int radius = Math.Max(1, Math.Min(6, Math.Min(bounds.Width, bounds.Height) / 2));
            using (var path = MeetingPath(bounds, radius))
            using (var brush = new SolidBrush(fill))
            using (var pen = new Pen(border, selected ? 2F : 1F))
            {
                graphics.FillPath(brush, path);
                graphics.DrawPath(pen, path);
            }
            bool compact = bounds.Height < 25;
            string text = meeting.Schedule.SubjectCode;
            if (!compact) text += "\n" + FormatTimelineTime(meeting.Schedule.StartTime) + "–" + FormatTimelineTime(meeting.Schedule.EndTime);
            if (bounds.Height >= 48) text += "\n" + meeting.Schedule.Room + " · " + meeting.Schedule.FacultyName;
            using (var font = new Font("Segoe UI", compact ? 6.25F : 6.75F, FontStyle.Bold))
                TextRenderer.DrawText(graphics, text, font, new Rectangle(bounds.X + 3, bounds.Y + 1, Math.Max(1, bounds.Width - 6), Math.Max(1, bounds.Height - 2)), ink, TextFormatFlags.Left | TextFormatFlags.EndEllipsis | (compact ? TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine : TextFormatFlags.Top | TextFormatFlags.WordBreak));
        }

        private static GraphicsPath MeetingPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            int diameter = radius * 2;
            path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
            path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
            path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
            path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
