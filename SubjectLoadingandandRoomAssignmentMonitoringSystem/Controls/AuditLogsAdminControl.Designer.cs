using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using System;
using System.ComponentModel;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    public sealed partial class AuditLogsAdminControl
    {
        private TableLayoutPanel pageLayout, tableLayout;
        private RoundedPanel card;
        private Panel toolbar;
        private DataGridView grid;
        private TextBox search;
        private ComboBox cboModule;
        private Button export;
        private Label note;
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.card = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.tableLayout = new System.Windows.Forms.TableLayoutPanel();
            this.grid = new System.Windows.Forms.DataGridView();
            this.Timestamp = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Actor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Module = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Details = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Outcome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.note = new System.Windows.Forms.Label();
            this.toolbar = new System.Windows.Forms.Panel();
            this.search = new System.Windows.Forms.TextBox();
            this.cboModule = new System.Windows.Forms.ComboBox();
            this.export = new System.Windows.Forms.Button();
            this.pageLayout.SuspendLayout();
            this.card.SuspendLayout();
            this.tableLayout.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.grid)).BeginInit();
            this.toolbar.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pageLayout.Controls.Add(this.card);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.RowCount = 1;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 20F));
            this.pageLayout.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.TabIndex = 0;
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.card.Controls.Add(this.tableLayout);
            this.card.Controls.Add(this.toolbar);
            this.card.CornerRadius = 9;
            this.card.Dock = System.Windows.Forms.DockStyle.Top;
            this.card.Location = new System.Drawing.Point(0, 0);
            this.card.Margin = new System.Windows.Forms.Padding(0);
            this.card.Name = "card";
            this.card.Padding = new System.Windows.Forms.Padding(16, 14, 16, 10);
            this.card.Size = new System.Drawing.Size(1835, 100);
            this.card.TabIndex = 0;
            // 
            // tableLayout
            // 
            this.tableLayout.BackColor = System.Drawing.Color.White;
            this.tableLayout.ColumnCount = 1;
            this.tableLayout.Controls.Add(this.grid);
            this.tableLayout.Controls.Add(this.note);
            this.tableLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tableLayout.Location = new System.Drawing.Point(16, 66);
            this.tableLayout.Name = "tableLayout";
            this.tableLayout.RowCount = 2;
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 138F));
            this.tableLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 28F));
            this.tableLayout.Size = new System.Drawing.Size(1803, 24);
            this.tableLayout.TabIndex = 0;
            // 
            // grid
            // 
            this.grid.AllowUserToAddRows = false;
            this.grid.AllowUserToDeleteRows = false;
            this.grid.AllowUserToResizeRows = false;
            this.grid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.grid.BackgroundColor = System.Drawing.Color.White;
            this.grid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.grid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(62)))), ((int)(((byte)(73)))), ((int)(((byte)(71)))));
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.grid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.grid.ColumnHeadersHeight = 42;
            this.grid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.grid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] { this.Timestamp, this.Actor, this.Module, this.Details, this.Outcome });
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(246)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(36)))), ((int)(((byte)(35)))));
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.grid.DefaultCellStyle = dataGridViewCellStyle2;
            this.grid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grid.EnableHeadersVisualStyles = false;
            this.grid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.grid.Location = new System.Drawing.Point(3, 3);
            this.grid.Name = "grid";
            this.grid.ReadOnly = true;
            this.grid.RowHeadersVisible = false;
            this.grid.RowHeadersWidth = 51;
            this.grid.RowTemplate.Height = 48;
            this.grid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grid.Size = new System.Drawing.Size(1797, 132);
            this.grid.TabIndex = 0;
            // 
            // Timestamp
            // 
            this.Timestamp.FillWeight = 115F;
            this.Timestamp.HeaderText = "Timestamp";
            this.Timestamp.MinimumWidth = 6;
            this.Timestamp.Name = "Timestamp";
            this.Timestamp.ReadOnly = true;
            // 
            // Actor
            // 
            this.Actor.FillWeight = 135F;
            this.Actor.HeaderText = "Actor";
            this.Actor.MinimumWidth = 6;
            this.Actor.Name = "Actor";
            this.Actor.ReadOnly = true;
            // 
            // Module
            // 
            this.Module.FillWeight = 110F;
            this.Module.HeaderText = "Module";
            this.Module.MinimumWidth = 6;
            this.Module.Name = "Module";
            this.Module.ReadOnly = true;
            // 
            // Details
            // 
            this.Details.FillWeight = 265F;
            this.Details.HeaderText = "Transaction Details";
            this.Details.MinimumWidth = 6;
            this.Details.Name = "Details";
            this.Details.ReadOnly = true;
            // 
            // Outcome
            // 
            this.Outcome.FillWeight = 70F;
            this.Outcome.HeaderText = "Outcome";
            this.Outcome.MinimumWidth = 6;
            this.Outcome.Name = "Outcome";
            this.Outcome.ReadOnly = true;
            // 
            // note
            // 
            this.note.Dock = System.Windows.Forms.DockStyle.Fill;
            this.note.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.note.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.note.Location = new System.Drawing.Point(3, 138);
            this.note.Name = "note";
            this.note.Size = new System.Drawing.Size(1797, 28);
            this.note.TabIndex = 1;
            this.note.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // toolbar
            // 
            this.toolbar.BackColor = System.Drawing.Color.White;
            this.toolbar.Controls.Add(this.search);
            this.toolbar.Controls.Add(this.cboModule);
            this.toolbar.Controls.Add(this.export);
            this.toolbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbar.Location = new System.Drawing.Point(16, 14);
            this.toolbar.Name = "toolbar";
            this.toolbar.Size = new System.Drawing.Size(1803, 52);
            this.toolbar.TabIndex = 1;
            // 
            // search
            // 
            this.search.AccessibleName = "Search actor, module, or transaction";
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.Location = new System.Drawing.Point(0, 2);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(290, 27);
            this.search.TabIndex = 0;
            // 
            // cboModule
            // 
            this.cboModule.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboModule.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cboModule.Items.AddRange(new object[] { "All Modules", "Authentication" });
            this.cboModule.Location = new System.Drawing.Point(300, 2);
            this.cboModule.Name = "cboModule";
            this.cboModule.Size = new System.Drawing.Size(174, 28);
            this.cboModule.TabIndex = 1;
            // 
            // export
            // 
            this.export.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.export.BackColor = System.Drawing.Color.White;
            this.export.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(190)))), ((int)(((byte)(204)))), ((int)(((byte)(201)))));
            this.export.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.export.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold);
            this.export.Location = new System.Drawing.Point(2503, 2);
            this.export.Name = "export";
            this.export.Size = new System.Drawing.Size(142, 36);
            this.export.TabIndex = 2;
            this.export.Text = "↓  Export Log CSV";
            this.export.UseVisualStyleBackColor = false;
            // 
            // AuditLogsAdminControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "AuditLogsAdminControl";
            this.Size = new System.Drawing.Size(1835, 821);
            this.pageLayout.ResumeLayout(false);
            this.card.ResumeLayout(false);
            this.tableLayout.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.grid)).EndInit();
            this.toolbar.ResumeLayout(false);
            this.toolbar.PerformLayout();
            this.ResumeLayout(false);
        }

        private DataGridViewTextBoxColumn Timestamp;
        private DataGridViewTextBoxColumn Actor;
        private DataGridViewTextBoxColumn Module;
        private DataGridViewTextBoxColumn Details;
        private DataGridViewTextBoxColumn Outcome;
#region Presentation and responsive layout
        private void LayoutToolbar()
        {
            if (toolbar == null)
                return;
            int width = toolbar.ClientSize.Width;
            if (LicenseManager.UsageMode == LicenseUsageMode.Designtime && width <= 0)
                width = ClientSize.Width - card.Padding.Horizontal;
            search.SetBounds(0, 2, Math.Min(290, Math.Max(180, width - 500)), 36);
            cboModule.SetBounds(search.Right + 12, 2, 174, 36);
            export.SetBounds(width - export.Width, 2, export.Width, 36);
        }

        private void LayoutAuditCard()
        {
            if (card == null || grid == null || tableLayout == null)
                return;
            int rowHeight = grid.RowTemplate.Height;
            int gridHeight = grid.ColumnHeadersHeight + grid.Rows.Count * rowHeight;
            tableLayout.RowStyles[0].SizeType = SizeType.Absolute;
            tableLayout.RowStyles[0].Height = Math.Max(gridHeight, grid.ColumnHeadersHeight);
            tableLayout.RowStyles[1].SizeType = SizeType.Absolute;
            tableLayout.RowStyles[1].Height = 28;
            card.Dock = DockStyle.Top;
            card.Height = card.Padding.Vertical + toolbar.Height + gridHeight + 28 + 8;
        }
#endregion
    }
}
