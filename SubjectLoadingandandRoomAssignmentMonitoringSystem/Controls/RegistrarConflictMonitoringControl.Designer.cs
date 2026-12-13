using System;
using System.Drawing;
using System.Windows.Forms;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Data;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Models;
using SubjectLoadingandandRoomAssignmentMonitoringSystem.Services;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Runtime.InteropServices;

namespace SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls
{
    partial class RegistrarConflictMonitoringControl
    {
        private TableLayoutPanel pageLayout;
        private TableLayoutPanel metricsLayout;
        private TableLayoutPanel contentLayout;
        private TableLayoutPanel leftLayout;
        private RoundedPanel toolbarCard;
        private RoundedPanel issuesCard;
        private RoundedPanel readinessCard;
        private RoundedPanel detailCard;
        private FlowLayoutPanel categoryFilters;
        private FlowLayoutPanel issuesList;
        private TextBox search;
        private ComboBox departmentFilter;
        private Button btnRunScan;
        private Label activeValue;
        private Label activeNote;
        private Label healthValue;
        private Label healthNote;
        private Label unassignedValue;
        private Label unassignedNote;
        private Label resolvedValue;
        private Label resolvedNote;
        private Label issueHeading;
        private Label issueCount;
        private Label readinessTitle;
        private Label readinessTarget;
        private FlowLayoutPanel readinessItems;
        private Label detailBadge;
        private Label detailCode;
        private Label detailTitle;
        private Label detailDescription;
        private TableLayoutPanel conflictPairLayout;
        private RoundedPanel conflictA;
        private RoundedPanel conflictB;
        private Label conflictATitle;
        private Label conflictABody;
        private Label conflictBTitle;
        private Label conflictBBody;
        private RoundedPanel recommendationCard;
        private TableLayoutPanel detailLayout;
        private Label recommendationTitle;
        private Label recommendationBody;
        private Label overrideTitle;
        private TableLayoutPanel overrideLayout;
        private ComboBox slotPicker;
        private ComboBox roomPicker;
        private Label precheck;
        private FlowLayoutPanel actionLayout;
        private Button btnMarkReviewed;
        private Button btnApplyResolution;
        private Button btnApproveOverload;
        private Panel detailDivider;
        private void InitializeComponent()
        {
            this.pageLayout = new System.Windows.Forms.TableLayoutPanel();
            this.metricsLayout = new System.Windows.Forms.TableLayoutPanel();
            this.toolbarCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.categoryFilters = new System.Windows.Forms.FlowLayoutPanel();
            this.search = new System.Windows.Forms.TextBox();
            this.departmentFilter = new System.Windows.Forms.ComboBox();
            this.btnRunScan = new System.Windows.Forms.Button();
            this.contentLayout = new System.Windows.Forms.TableLayoutPanel();
            this.leftLayout = new System.Windows.Forms.TableLayoutPanel();
            this.issuesCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.issuesList = new System.Windows.Forms.FlowLayoutPanel();
            this.issueCount = new System.Windows.Forms.Label();
            this.issueHeading = new System.Windows.Forms.Label();
            this.readinessCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.readinessItems = new System.Windows.Forms.FlowLayoutPanel();
            this.readinessTarget = new System.Windows.Forms.Label();
            this.readinessTitle = new System.Windows.Forms.Label();
            this.detailCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.detailLayout = new System.Windows.Forms.TableLayoutPanel();
            this.detailCode = new System.Windows.Forms.Label();
            this.detailBadge = new System.Windows.Forms.Label();
            this.detailTitle = new System.Windows.Forms.Label();
            this.detailDescription = new System.Windows.Forms.Label();
            this.conflictPairLayout = new System.Windows.Forms.TableLayoutPanel();
            this.conflictA = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.conflictB = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.conflictATitle = new System.Windows.Forms.Label();
            this.conflictABody = new System.Windows.Forms.Label();
            this.conflictBTitle = new System.Windows.Forms.Label();
            this.conflictBBody = new System.Windows.Forms.Label();
            this.recommendationCard = new SubjectLoadingandandRoomAssignmentMonitoringSystem.Controls.RoundedPanel();
            this.recommendationTitle = new System.Windows.Forms.Label();
            this.recommendationBody = new System.Windows.Forms.Label();
            this.overrideTitle = new System.Windows.Forms.Label();
            this.overrideLayout = new System.Windows.Forms.TableLayoutPanel();
            this.slotPicker = new System.Windows.Forms.ComboBox();
            this.roomPicker = new System.Windows.Forms.ComboBox();
            this.precheck = new System.Windows.Forms.Label();
            this.actionLayout = new System.Windows.Forms.FlowLayoutPanel();
            this.btnMarkReviewed = new System.Windows.Forms.Button();
            this.btnApplyResolution = new System.Windows.Forms.Button();
            this.btnApproveOverload = new System.Windows.Forms.Button();
            this.detailDivider = new System.Windows.Forms.Panel();
            this.activeValue = new System.Windows.Forms.Label();
            this.activeNote = new System.Windows.Forms.Label();
            this.healthValue = new System.Windows.Forms.Label();
            this.healthNote = new System.Windows.Forms.Label();
            this.unassignedValue = new System.Windows.Forms.Label();
            this.unassignedNote = new System.Windows.Forms.Label();
            this.resolvedValue = new System.Windows.Forms.Label();
            this.resolvedNote = new System.Windows.Forms.Label();
            this.pageLayout.SuspendLayout();
            this.toolbarCard.SuspendLayout();
            this.contentLayout.SuspendLayout();
            this.leftLayout.SuspendLayout();
            this.issuesCard.SuspendLayout();
            this.readinessCard.SuspendLayout();
            this.detailCard.SuspendLayout();
            this.SuspendLayout();
            // 
            // pageLayout
            // 
            this.pageLayout.BackColor = this.BackColor;
            this.pageLayout.ColumnCount = 1;
            this.pageLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Controls.Add(this.metricsLayout, 0, 0);
            this.pageLayout.Controls.Add(this.toolbarCard, 0, 2);
            this.pageLayout.Controls.Add(this.contentLayout, 0, 4);
            this.pageLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageLayout.Location = new System.Drawing.Point(0, 0);
            this.pageLayout.Margin = new System.Windows.Forms.Padding(0);
            this.pageLayout.Name = "pageLayout";
            this.pageLayout.RowCount = 5;
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 112F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 108F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 16F));
            this.pageLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pageLayout.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.TabIndex = 0;
            // 
            // metricsLayout
            // 
            this.metricsLayout.ColumnCount = 4;
            this.metricsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.metricsLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.metricsLayout.Location = new System.Drawing.Point(0, 0);
            this.metricsLayout.Margin = new System.Windows.Forms.Padding(0);
            this.metricsLayout.Name = "metricsLayout";
            this.metricsLayout.RowCount = 1;
            this.metricsLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.metricsLayout.Size = new System.Drawing.Size(1629, 112);
            this.metricsLayout.TabIndex = 0;
            // 
            // toolbarCard
            // 
            this.toolbarCard.BackColor = System.Drawing.Color.White;
            this.toolbarCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.toolbarCard.Controls.Add(this.categoryFilters);
            this.toolbarCard.Controls.Add(this.search);
            this.toolbarCard.Controls.Add(this.departmentFilter);
            this.toolbarCard.Controls.Add(this.btnRunScan);
            this.toolbarCard.CornerRadius = 9;
            this.toolbarCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toolbarCard.Location = new System.Drawing.Point(0, 128);
            this.toolbarCard.Margin = new System.Windows.Forms.Padding(0);
            this.toolbarCard.Name = "toolbarCard";
            this.toolbarCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 10);
            this.toolbarCard.Size = new System.Drawing.Size(1629, 108);
            this.toolbarCard.TabIndex = 1;
            // 
            // categoryFilters
            // 
            this.categoryFilters.AutoScroll = true;
            this.categoryFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(244)))), ((int)(((byte)(243)))));
            this.categoryFilters.Location = new System.Drawing.Point(14, 10);
            this.categoryFilters.Margin = new System.Windows.Forms.Padding(0);
            this.categoryFilters.Name = "categoryFilters";
            this.categoryFilters.Padding = new System.Windows.Forms.Padding(2);
            this.categoryFilters.Size = new System.Drawing.Size(520, 32);
            this.categoryFilters.TabIndex = 0;
            this.categoryFilters.WrapContents = false;
            // 
            // search
            // 
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.search.Location = new System.Drawing.Point(14, 54);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(245, 26);
            this.search.TabIndex = 1;
            // 
            // departmentFilter
            // 
            this.departmentFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.departmentFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.departmentFilter.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.departmentFilter.Location = new System.Drawing.Point(270, 53);
            this.departmentFilter.Name = "departmentFilter";
            this.departmentFilter.Size = new System.Drawing.Size(190, 27);
            this.departmentFilter.TabIndex = 2;
            // 
            // btnRunScan
            // 
            this.btnRunScan.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRunScan.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(75)))), ((int)(((byte)(69)))));
            this.btnRunScan.FlatAppearance.BorderSize = 0;
            this.btnRunScan.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(87)))), ((int)(((byte)(80)))));
            this.btnRunScan.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRunScan.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.btnRunScan.ForeColor = System.Drawing.Color.White;
            this.btnRunScan.Location = new System.Drawing.Point(1899, 51);
            this.btnRunScan.Name = "btnRunScan";
            this.btnRunScan.Size = new System.Drawing.Size(130, 34);
            this.btnRunScan.TabIndex = 3;
            this.btnRunScan.Text = "☷  Run Full Scan";
            this.btnRunScan.UseVisualStyleBackColor = false;
            // 
            // contentLayout
            // 
            this.contentLayout.ColumnCount = 2;
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 58F));
            this.contentLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 42F));
            this.contentLayout.Controls.Add(this.leftLayout, 0, 0);
            this.contentLayout.Controls.Add(this.detailCard, 1, 0);
            this.contentLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentLayout.Location = new System.Drawing.Point(0, 252);
            this.contentLayout.Margin = new System.Windows.Forms.Padding(0);
            this.contentLayout.Name = "contentLayout";
            this.contentLayout.RowCount = 1;
            this.contentLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.contentLayout.Size = new System.Drawing.Size(1629, 459);
            this.contentLayout.TabIndex = 2;
            // 
            // leftLayout
            // 
            this.leftLayout.ColumnCount = 1;
            this.leftLayout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.Controls.Add(this.issuesCard, 0, 0);
            this.leftLayout.Controls.Add(this.readinessCard, 0, 2);
            this.leftLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.leftLayout.Location = new System.Drawing.Point(0, 0);
            this.leftLayout.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.leftLayout.Name = "leftLayout";
            this.leftLayout.RowCount = 3;
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 14F));
            this.leftLayout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 140F));
            this.leftLayout.Size = new System.Drawing.Size(934, 459);
            this.leftLayout.TabIndex = 0;
            // 
            // issuesCard
            // 
            this.issuesCard.BackColor = System.Drawing.Color.White;
            this.issuesCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.issuesCard.Controls.Add(this.issuesList);
            this.issuesCard.Controls.Add(this.issueCount);
            this.issuesCard.Controls.Add(this.issueHeading);
            this.issuesCard.CornerRadius = 9;
            this.issuesCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.issuesCard.Location = new System.Drawing.Point(0, 0);
            this.issuesCard.Margin = new System.Windows.Forms.Padding(0);
            this.issuesCard.Name = "issuesCard";
            this.issuesCard.Padding = new System.Windows.Forms.Padding(1);
            this.issuesCard.Size = new System.Drawing.Size(934, 311);
            this.issuesCard.TabIndex = 0;
            // 
            // issuesList
            // 
            this.issuesList.AutoScroll = true;
            this.issuesList.BackColor = System.Drawing.Color.White;
            this.issuesList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.issuesList.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.issuesList.Location = new System.Drawing.Point(1, 43);
            this.issuesList.Margin = new System.Windows.Forms.Padding(0);
            this.issuesList.Name = "issuesList";
            this.issuesList.Padding = new System.Windows.Forms.Padding(12, 0, 12, 8);
            this.issuesList.Size = new System.Drawing.Size(932, 267);
            this.issuesList.TabIndex = 0;
            this.issuesList.WrapContents = false;
            // 
            // issueCount
            // 
            this.issueCount.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.issueCount.Font = new System.Drawing.Font("Segoe UI", 8F);
            this.issueCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.issueCount.Location = new System.Drawing.Point(1064, 12);
            this.issueCount.Name = "issueCount";
            this.issueCount.Size = new System.Drawing.Size(180, 20);
            this.issueCount.TabIndex = 1;
            this.issueCount.Text = "Showing 0 of 0";
            this.issueCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // issueHeading
            // 
            this.issueHeading.Dock = System.Windows.Forms.DockStyle.Top;
            this.issueHeading.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.issueHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.issueHeading.Location = new System.Drawing.Point(1, 1);
            this.issueHeading.Name = "issueHeading";
            this.issueHeading.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.issueHeading.Size = new System.Drawing.Size(932, 42);
            this.issueHeading.TabIndex = 2;
            this.issueHeading.Text = "Detected Schedule & Load Issues";
            this.issueHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // readinessCard
            // 
            this.readinessCard.BackColor = System.Drawing.Color.White;
            this.readinessCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.readinessCard.Controls.Add(this.readinessItems);
            this.readinessCard.Controls.Add(this.readinessTarget);
            this.readinessCard.Controls.Add(this.readinessTitle);
            this.readinessCard.CornerRadius = 9;
            this.readinessCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.readinessCard.Location = new System.Drawing.Point(0, 325);
            this.readinessCard.Margin = new System.Windows.Forms.Padding(0);
            this.readinessCard.Name = "readinessCard";
            this.readinessCard.Padding = new System.Windows.Forms.Padding(14, 10, 14, 8);
            this.readinessCard.Size = new System.Drawing.Size(934, 134);
            this.readinessCard.TabIndex = 1;
            // 
            // readinessItems
            // 
            this.readinessItems.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.readinessItems.BackColor = System.Drawing.Color.White;
            this.readinessItems.Location = new System.Drawing.Point(14, 38);
            this.readinessItems.Margin = new System.Windows.Forms.Padding(0);
            this.readinessItems.Name = "readinessItems";
            this.readinessItems.Size = new System.Drawing.Size(1234, 128);
            this.readinessItems.TabIndex = 0;
            this.readinessItems.WrapContents = false;
            // 
            // readinessTarget
            // 
            this.readinessTarget.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.readinessTarget.Font = new System.Drawing.Font("Segoe UI", 7.5F);
            this.readinessTarget.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.readinessTarget.Location = new System.Drawing.Point(954, 8);
            this.readinessTarget.Name = "readinessTarget";
            this.readinessTarget.Size = new System.Drawing.Size(290, 24);
            this.readinessTarget.TabIndex = 1;
            this.readinessTarget.Text = "Target: 100% conflict-free before publishing";
            this.readinessTarget.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // readinessTitle
            // 
            this.readinessTitle.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.readinessTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(40)))), ((int)(((byte)(39)))));
            this.readinessTitle.Location = new System.Drawing.Point(14, 8);
            this.readinessTitle.Name = "readinessTitle";
            this.readinessTitle.Size = new System.Drawing.Size(240, 24);
            this.readinessTitle.TabIndex = 2;
            this.readinessTitle.Text = "Department Schedule Readiness";
            // 
            // detailCard
            // 
            this.detailCard.BackColor = System.Drawing.Color.White;
            this.detailCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.detailCard.Controls.Add(this.detailLayout);
            this.detailCard.Controls.Add(this.detailCode);
            this.detailCard.CornerRadius = 9;
            this.detailCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailCard.Location = new System.Drawing.Point(954, 0);
            this.detailCard.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.detailCard.Name = "detailCard";
            this.detailCard.Padding = new System.Windows.Forms.Padding(16, 12, 16, 14);
            this.detailCard.Size = new System.Drawing.Size(675, 459);
            this.detailCard.TabIndex = 1;
            // 
            // detailLayout
            // 
            this.detailLayout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.detailLayout.Location = new System.Drawing.Point(16, 12);
            this.detailLayout.Margin = new System.Windows.Forms.Padding(0);
            this.detailLayout.Name = "detailLayout";
            this.detailLayout.Size = new System.Drawing.Size(643, 433);
            this.detailLayout.TabIndex = 0;
            // 
            // detailCode
            // 
            this.detailCode.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.detailCode.AutoEllipsis = true;
            this.detailCode.Font = new System.Drawing.Font("Consolas", 7.5F, System.Drawing.FontStyle.Bold);
            this.detailCode.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(77)))), ((int)(((byte)(91)))), ((int)(((byte)(89)))));
            this.detailCode.Location = new System.Drawing.Point(475, 13);
            this.detailCode.Name = "detailCode";
            this.detailCode.Size = new System.Drawing.Size(75, 20);
            this.detailCode.TabIndex = 1;
            this.detailCode.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // detailBadge
            // 
            this.detailBadge.Location = new System.Drawing.Point(0, 0);
            this.detailBadge.Name = "detailBadge";
            this.detailBadge.Size = new System.Drawing.Size(100, 23);
            this.detailBadge.TabIndex = 0;
            // 
            // detailTitle
            // 
            this.detailTitle.Location = new System.Drawing.Point(0, 0);
            this.detailTitle.Name = "detailTitle";
            this.detailTitle.Size = new System.Drawing.Size(100, 23);
            this.detailTitle.TabIndex = 0;
            // 
            // detailDescription
            // 
            this.detailDescription.Location = new System.Drawing.Point(0, 0);
            this.detailDescription.Name = "detailDescription";
            this.detailDescription.Size = new System.Drawing.Size(100, 23);
            this.detailDescription.TabIndex = 0;
            // 
            // conflictPairLayout
            // 
            this.conflictPairLayout.Location = new System.Drawing.Point(0, 0);
            this.conflictPairLayout.Name = "conflictPairLayout";
            this.conflictPairLayout.Size = new System.Drawing.Size(200, 100);
            this.conflictPairLayout.TabIndex = 0;
            // 
            // conflictA
            // 
            this.conflictA.BackColor = System.Drawing.Color.White;
            this.conflictA.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.conflictA.CornerRadius = 10;
            this.conflictA.Location = new System.Drawing.Point(0, 0);
            this.conflictA.Name = "conflictA";
            this.conflictA.Padding = new System.Windows.Forms.Padding(16);
            this.conflictA.Size = new System.Drawing.Size(200, 100);
            this.conflictA.TabIndex = 0;
            // 
            // conflictB
            // 
            this.conflictB.BackColor = System.Drawing.Color.White;
            this.conflictB.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.conflictB.CornerRadius = 10;
            this.conflictB.Location = new System.Drawing.Point(0, 0);
            this.conflictB.Name = "conflictB";
            this.conflictB.Padding = new System.Windows.Forms.Padding(16);
            this.conflictB.Size = new System.Drawing.Size(200, 100);
            this.conflictB.TabIndex = 0;
            // 
            // conflictATitle
            // 
            this.conflictATitle.Location = new System.Drawing.Point(0, 0);
            this.conflictATitle.Name = "conflictATitle";
            this.conflictATitle.Size = new System.Drawing.Size(100, 23);
            this.conflictATitle.TabIndex = 0;
            // 
            // conflictABody
            // 
            this.conflictABody.Location = new System.Drawing.Point(0, 0);
            this.conflictABody.Name = "conflictABody";
            this.conflictABody.Size = new System.Drawing.Size(100, 23);
            this.conflictABody.TabIndex = 0;
            // 
            // conflictBTitle
            // 
            this.conflictBTitle.Location = new System.Drawing.Point(0, 0);
            this.conflictBTitle.Name = "conflictBTitle";
            this.conflictBTitle.Size = new System.Drawing.Size(100, 23);
            this.conflictBTitle.TabIndex = 0;
            // 
            // conflictBBody
            // 
            this.conflictBBody.Location = new System.Drawing.Point(0, 0);
            this.conflictBBody.Name = "conflictBBody";
            this.conflictBBody.Size = new System.Drawing.Size(100, 23);
            this.conflictBBody.TabIndex = 0;
            // 
            // recommendationCard
            // 
            this.recommendationCard.BackColor = System.Drawing.Color.White;
            this.recommendationCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(193)))), ((int)(((byte)(207)))), ((int)(((byte)(204)))));
            this.recommendationCard.CornerRadius = 10;
            this.recommendationCard.Location = new System.Drawing.Point(0, 0);
            this.recommendationCard.Name = "recommendationCard";
            this.recommendationCard.Padding = new System.Windows.Forms.Padding(16);
            this.recommendationCard.Size = new System.Drawing.Size(200, 100);
            this.recommendationCard.TabIndex = 0;
            // 
            // recommendationTitle
            // 
            this.recommendationTitle.Location = new System.Drawing.Point(0, 0);
            this.recommendationTitle.Name = "recommendationTitle";
            this.recommendationTitle.Size = new System.Drawing.Size(100, 23);
            this.recommendationTitle.TabIndex = 0;
            // 
            // recommendationBody
            // 
            this.recommendationBody.Location = new System.Drawing.Point(0, 0);
            this.recommendationBody.Name = "recommendationBody";
            this.recommendationBody.Size = new System.Drawing.Size(100, 23);
            this.recommendationBody.TabIndex = 0;
            // 
            // overrideTitle
            // 
            this.overrideTitle.Location = new System.Drawing.Point(0, 0);
            this.overrideTitle.Name = "overrideTitle";
            this.overrideTitle.Size = new System.Drawing.Size(100, 23);
            this.overrideTitle.TabIndex = 0;
            // 
            // overrideLayout
            // 
            this.overrideLayout.Location = new System.Drawing.Point(0, 0);
            this.overrideLayout.Name = "overrideLayout";
            this.overrideLayout.Size = new System.Drawing.Size(200, 100);
            this.overrideLayout.TabIndex = 0;
            // 
            // slotPicker
            // 
            this.slotPicker.Location = new System.Drawing.Point(0, 0);
            this.slotPicker.Name = "slotPicker";
            this.slotPicker.Size = new System.Drawing.Size(121, 24);
            this.slotPicker.TabIndex = 0;
            // 
            // roomPicker
            // 
            this.roomPicker.Location = new System.Drawing.Point(0, 0);
            this.roomPicker.Name = "roomPicker";
            this.roomPicker.Size = new System.Drawing.Size(121, 24);
            this.roomPicker.TabIndex = 0;
            // 
            // precheck
            // 
            this.precheck.Location = new System.Drawing.Point(0, 0);
            this.precheck.Name = "precheck";
            this.precheck.Size = new System.Drawing.Size(100, 23);
            this.precheck.TabIndex = 0;
            // 
            // actionLayout
            // 
            this.actionLayout.Location = new System.Drawing.Point(0, 0);
            this.actionLayout.Name = "actionLayout";
            this.actionLayout.Size = new System.Drawing.Size(200, 100);
            this.actionLayout.TabIndex = 0;
            // 
            // btnMarkReviewed
            // 
            this.btnMarkReviewed.Location = new System.Drawing.Point(0, 0);
            this.btnMarkReviewed.Name = "btnMarkReviewed";
            this.btnMarkReviewed.Size = new System.Drawing.Size(75, 23);
            this.btnMarkReviewed.TabIndex = 0;
            // 
            // btnApplyResolution
            // 
            this.btnApplyResolution.Location = new System.Drawing.Point(0, 0);
            this.btnApplyResolution.Name = "btnApplyResolution";
            this.btnApplyResolution.Size = new System.Drawing.Size(75, 23);
            this.btnApplyResolution.TabIndex = 0;
            // 
            // btnApproveOverload
            // 
            this.btnApproveOverload.Location = new System.Drawing.Point(0, 0);
            this.btnApproveOverload.Name = "btnApproveOverload";
            this.btnApproveOverload.Size = new System.Drawing.Size(75, 23);
            this.btnApproveOverload.TabIndex = 0;
            // 
            // detailDivider
            // 
            this.detailDivider.Location = new System.Drawing.Point(0, 0);
            this.detailDivider.Name = "detailDivider";
            this.detailDivider.Size = new System.Drawing.Size(200, 100);
            this.detailDivider.TabIndex = 0;
            // 
            // activeValue
            // 
            this.activeValue.Location = new System.Drawing.Point(0, 0);
            this.activeValue.Name = "activeValue";
            this.activeValue.Size = new System.Drawing.Size(100, 23);
            this.activeValue.TabIndex = 0;
            // 
            // activeNote
            // 
            this.activeNote.Location = new System.Drawing.Point(0, 0);
            this.activeNote.Name = "activeNote";
            this.activeNote.Size = new System.Drawing.Size(100, 23);
            this.activeNote.TabIndex = 0;
            // 
            // healthValue
            // 
            this.healthValue.Location = new System.Drawing.Point(0, 0);
            this.healthValue.Name = "healthValue";
            this.healthValue.Size = new System.Drawing.Size(100, 23);
            this.healthValue.TabIndex = 0;
            // 
            // healthNote
            // 
            this.healthNote.Location = new System.Drawing.Point(0, 0);
            this.healthNote.Name = "healthNote";
            this.healthNote.Size = new System.Drawing.Size(100, 23);
            this.healthNote.TabIndex = 0;
            // 
            // unassignedValue
            // 
            this.unassignedValue.Location = new System.Drawing.Point(0, 0);
            this.unassignedValue.Name = "unassignedValue";
            this.unassignedValue.Size = new System.Drawing.Size(100, 23);
            this.unassignedValue.TabIndex = 0;
            // 
            // unassignedNote
            // 
            this.unassignedNote.Location = new System.Drawing.Point(0, 0);
            this.unassignedNote.Name = "unassignedNote";
            this.unassignedNote.Size = new System.Drawing.Size(100, 23);
            this.unassignedNote.TabIndex = 0;
            // 
            // resolvedValue
            // 
            this.resolvedValue.Location = new System.Drawing.Point(0, 0);
            this.resolvedValue.Name = "resolvedValue";
            this.resolvedValue.Size = new System.Drawing.Size(100, 23);
            this.resolvedValue.TabIndex = 0;
            // 
            // resolvedNote
            // 
            this.resolvedNote.Location = new System.Drawing.Point(0, 0);
            this.resolvedNote.Name = "resolvedNote";
            this.resolvedNote.Size = new System.Drawing.Size(100, 23);
            this.resolvedNote.TabIndex = 0;
            // 
            // RegistrarConflictMonitoringControl
            // 
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(247)))));
            this.Controls.Add(this.pageLayout);
            this.Name = "RegistrarConflictMonitoringControl";
            this.Size = new System.Drawing.Size(1629, 711);
            this.pageLayout.ResumeLayout(false);
            this.toolbarCard.ResumeLayout(false);
            this.toolbarCard.PerformLayout();
            this.contentLayout.ResumeLayout(false);
            this.leftLayout.ResumeLayout(false);
            this.issuesCard.ResumeLayout(false);
            this.readinessCard.ResumeLayout(false);
            this.detailCard.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private Control BuildMetricCard(string title, string value, string note, string symbol, Color iconBack, Color iconFore, out Label valueLabel, out Label noteLabel)
        {
            var card = new RoundedPanel
            {
                BackColor = Color.White,
                BorderColor = Color.FromArgb(193, 207, 204),
                CornerRadius = 9,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 10, 0),
                Padding = new Padding(15, 12, 54, 10)
            };
            var titleLabel = new Label
            {
                Text = title,
                Dock = DockStyle.Top,
                Height = 23,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 73, 71)
            };
            valueLabel = new Label
            {
                Text = value,
                Dock = DockStyle.Top,
                Height = 38,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = iconFore
            };
            noteLabel = new Label
            {
                Text = note,
                Dock = DockStyle.Top,
                Height = 20,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                AutoEllipsis = true
            };
            var icon = new Label
            {
                Text = symbol,
                BackColor = iconBack,
                ForeColor = iconFore,
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Size = new Size(38, 38),
                Location = new Point(0, 12),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Controls.Add(noteLabel);
            card.Controls.Add(valueLabel);
            card.Controls.Add(titleLabel);
            card.Controls.Add(icon);
            card.SizeChanged += (sender, args) =>
            {
                icon.Left = Math.Max(12, card.ClientSize.Width - icon.Width - 12);
                icon.Top = 12;
            };
            return card;
        }

        private Control CreateDetailLayout()
        {
            var layout = new TableLayoutPanel();
            layout.ColumnCount = 1;
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.Dock = DockStyle.Fill;
            layout.Margin = Padding.Empty;
            layout.RowCount = 10;
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 24F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 1F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 34F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
            layout.Controls.Add(this.detailBadge, 0, 0);
            layout.Controls.Add(this.detailTitle, 0, 1);
            layout.Controls.Add(this.detailDescription, 0, 2);
            layout.Controls.Add(this.detailDivider, 0, 3);
            layout.Controls.Add(this.CreateConflictPair(), 0, 4);
            layout.Controls.Add(this.recommendationCard, 0, 5);
            layout.Controls.Add(this.overrideTitle, 0, 6);
            layout.Controls.Add(this.CreateOverrideLayout(), 0, 7);
            layout.Controls.Add(this.precheck, 0, 8);
            layout.Controls.Add(this.CreateActionLayout(), 0, 9);
            this.detailBadge.Dock = DockStyle.Fill;
            this.detailBadge.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.detailBadge.ForeColor = Color.FromArgb(0, 75, 69);
            this.detailBadge.Text = "Select an issue";
            this.detailBadge.Name = "detailBadge";
            this.detailBadge.AutoEllipsis = true;
            this.detailBadge.Padding = new Padding(0, 0, 82, 0);
            this.detailTitle.Dock = DockStyle.Fill;
            this.detailTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            this.detailTitle.ForeColor = Color.FromArgb(31, 40, 39);
            this.detailTitle.Text = "Resolve Schedule Issue";
            this.detailTitle.Name = "detailTitle";
            this.detailDescription.Dock = DockStyle.Fill;
            this.detailDescription.Font = new Font("Segoe UI", 8F);
            this.detailDescription.ForeColor = Color.FromArgb(77, 91, 89);
            this.detailDescription.Text = "Choose an issue to review its schedule details and safe resolution options.";
            this.detailDescription.Name = "detailDescription";
            this.detailDivider.Dock = DockStyle.Fill;
            this.detailDivider.BackColor = Color.FromArgb(193, 207, 204);
            this.detailDivider.Margin = new Padding(0, 0, 0, 2);
            this.detailDivider.Name = "detailDivider";
            this.recommendationCard.BackColor = Color.FromArgb(232, 249, 238);
            this.recommendationCard.BorderColor = Color.FromArgb(196, 231, 208);
            this.recommendationCard.CornerRadius = 8;
            this.recommendationCard.Dock = DockStyle.Fill;
            this.recommendationCard.Margin = new Padding(0, 4, 0, 5);
            this.recommendationCard.Padding = new Padding(10, 7, 10, 5);
            this.recommendationCard.Controls.Add(this.recommendationBody);
            this.recommendationCard.Controls.Add(this.recommendationTitle);
            this.recommendationTitle.Dock = DockStyle.Top;
            this.recommendationTitle.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            this.recommendationTitle.ForeColor = Color.FromArgb(15, 100, 53);
            this.recommendationTitle.Height = 20;
            this.recommendationTitle.Text = "Recommended Conflict-Free Action";
            this.recommendationTitle.Name = "recommendationTitle";
            this.recommendationBody.Dock = DockStyle.Fill;
            this.recommendationBody.Font = new Font("Segoe UI", 7.5F);
            this.recommendationBody.ForeColor = Color.FromArgb(42, 74, 56);
            this.recommendationBody.Text = "Select a class and available slot to preview the change.";
            this.recommendationBody.Name = "recommendationBody";
            this.overrideTitle.Dock = DockStyle.Fill;
            this.overrideTitle.Font = new Font("Segoe UI", 8F, FontStyle.Bold);
            this.overrideTitle.ForeColor = Color.FromArgb(31, 40, 39);
            this.overrideTitle.Text = "Override Slot or Room";
            this.overrideTitle.Name = "overrideTitle";
            this.slotPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            this.slotPicker.FlatStyle = FlatStyle.Flat;
            this.slotPicker.Font = new Font("Segoe UI", 7.5F);
            this.slotPicker.Dock = DockStyle.Fill;
            this.slotPicker.Name = "slotPicker";
            this.roomPicker.DropDownStyle = ComboBoxStyle.DropDownList;
            this.roomPicker.FlatStyle = FlatStyle.Flat;
            this.roomPicker.Font = new Font("Segoe UI", 7.5F);
            this.roomPicker.Dock = DockStyle.Fill;
            this.roomPicker.Name = "roomPicker";
            this.precheck.BackColor = Color.FromArgb(241, 244, 243);
            this.precheck.Dock = DockStyle.Fill;
            this.precheck.Font = new Font("Segoe UI", 7.5F);
            this.precheck.ForeColor = Color.FromArgb(62, 73, 71);
            this.precheck.Padding = new Padding(9, 4, 6, 4);
            this.precheck.Text = "Select an issue to run a conflict pre-check.";
            this.precheck.Name = "precheck";
            return layout;
        }

        private Control CreateConflictPair()
        {
            this.conflictPairLayout.ColumnCount = 2;
            this.conflictPairLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.conflictPairLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            this.conflictPairLayout.Dock = DockStyle.Fill;
            this.conflictPairLayout.Margin = new Padding(0, 6, 0, 3);
            this.conflictPairLayout.RowCount = 1;
            this.conflictPairLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.conflictPairLayout.Controls.Add(this.conflictA, 0, 0);
            this.conflictPairLayout.Controls.Add(this.conflictB, 1, 0);
            this.StyleConflictCard(this.conflictA, this.conflictATitle, this.conflictABody, "Class A", "Schedule details");
            this.StyleConflictCard(this.conflictB, this.conflictBTitle, this.conflictBBody, "Class B", "Schedule details");
            return this.conflictPairLayout;
        }

        private void StyleConflictCard(RoundedPanel card, Label heading, Label body, string headingText, string bodyText)
        {
            card.BackColor = Color.FromArgb(241, 244, 243);
            card.BorderColor = Color.FromArgb(193, 207, 204);
            card.CornerRadius = 7;
            card.Dock = DockStyle.Fill;
            card.Margin = new Padding(0, 0, 6, 0);
            card.Padding = new Padding(9, 7, 7, 5);
            card.Controls.Add(body);
            card.Controls.Add(heading);
            heading.Dock = DockStyle.Top;
            heading.Height = 22;
            heading.Font = new Font("Consolas", 7.5F, FontStyle.Bold);
            heading.ForeColor = Color.FromArgb(0, 75, 69);
            heading.Text = headingText;
            heading.AutoEllipsis = true;
            body.Dock = DockStyle.Fill;
            body.Font = new Font("Segoe UI", 7.5F);
            body.ForeColor = Color.FromArgb(62, 73, 71);
            body.Text = bodyText;
            body.AutoEllipsis = true;
        }

        private Control CreateOverrideLayout()
        {
            this.overrideLayout.ColumnCount = 2;
            this.overrideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
            this.overrideLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            this.overrideLayout.Dock = DockStyle.Fill;
            this.overrideLayout.Margin = Padding.Empty;
            this.overrideLayout.RowCount = 2;
            this.overrideLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 19F));
            this.overrideLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            this.overrideLayout.Controls.Add(this.MakeSmallLabel("New Time Slot"), 0, 0);
            this.overrideLayout.Controls.Add(this.MakeSmallLabel("Assigned Room"), 1, 0);
            this.overrideLayout.Controls.Add(this.slotPicker, 0, 1);
            this.overrideLayout.Controls.Add(this.roomPicker, 1, 1);
            this.slotPicker.Margin = new Padding(0, 1, 7, 0);
            this.roomPicker.Margin = new Padding(0, 1, 0, 0);
            return this.overrideLayout;
        }

        private Control CreateActionLayout()
        {
            this.actionLayout.Dock = DockStyle.Fill;
            this.actionLayout.Height = 43;
            this.actionLayout.FlowDirection = FlowDirection.RightToLeft;
            this.actionLayout.Margin = new Padding(0, 3, 0, 0);
            this.actionLayout.Padding = Padding.Empty;
            this.actionLayout.WrapContents = false;
            this.actionLayout.Controls.Add(this.btnApplyResolution);
            this.actionLayout.Controls.Add(this.btnApproveOverload);
            this.actionLayout.Controls.Add(this.btnMarkReviewed);
            this.StyleButton(this.btnMarkReviewed, "Mark Reviewed", false);
            this.btnMarkReviewed.Name = "btnMarkReviewed";
            this.btnMarkReviewed.Width = 112;
            this.btnMarkReviewed.Margin = new Padding(0, 3, 6, 0);
            this.StyleButton(this.btnApplyResolution, "✓  Apply Resolution", true);
            this.btnApplyResolution.Name = "btnApplyResolution";
            this.btnApplyResolution.Width = 160;
            this.btnApplyResolution.Margin = new Padding(0, 3, 0, 0);
            this.StyleButton(this.btnApproveOverload, "Approve Overload", true);
            this.btnApproveOverload.Name = "btnApproveOverload";
            this.btnApproveOverload.Width = 160;
            this.btnApproveOverload.Margin = new Padding(0, 3, 0, 0);
            this.btnApproveOverload.Visible = false;
            return this.actionLayout;
        }

        private void StyleButton(Button button, string text, bool primary)
        {
            button.BackColor = primary ? Color.FromArgb(0, 75, 69) : Color.White;
            button.FlatAppearance.BorderColor = Color.FromArgb(177, 196, 192);
            button.FlatAppearance.BorderSize = primary ? 0 : 1;
            button.FlatAppearance.MouseOverBackColor = primary ? Color.FromArgb(0, 87, 80) : Color.FromArgb(240, 246, 244);
            button.FlatStyle = FlatStyle.Flat;
            button.Font = new Font("Segoe UI", 7.5F, FontStyle.Bold);
            button.ForeColor = primary ? Color.White : Color.FromArgb(31, 40, 39);
            button.Size = new Size(145, 36);
            button.Text = text;
            button.UseVisualStyleBackColor = false;
            ApplyRoundedRegion(button, 7);
        }

        private Label MakeSmallLabel(string text)
        {
            return new Label
            {
                Text = text,
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                ForeColor = Color.FromArgb(62, 73, 71),
                TextAlign = ContentAlignment.BottomLeft
            };
        }

#region Presentation and responsive layout
        private Control CreateReadinessCard(string name, int clear, int total, int cardCount, bool isLast)
        {
            double percent = total == 0 ? 0D : clear * 100D / total;
            var card = new RoundedPanel
            {
                BackColor = Color.FromArgb(243, 246, 245),
                BorderColor = Color.FromArgb(193, 207, 204),
                CornerRadius = 7,
                Height = 88,
                Width = Math.Max(130, (readinessItems.ClientSize.Width - 8 * (cardCount - 1)) / cardCount),
                Margin = isLast ? Padding.Empty : new Padding(0, 0, 8, 0),
                Padding = new Padding(9, 6, 9, 5),
                Tag = name
            };
            var title = new Label
            {
                Text = name,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 40, 39),
                Location = new Point(9, 6),
                Size = new Size(card.Width - 50, 30),
                AutoEllipsis = true
            };
            var percentage = new Label
            {
                Text = percent.ToString("0.0") + "%",
                Font = new Font("Consolas", 7.5F, FontStyle.Bold),
                ForeColor = percent >= 100 ? Color.FromArgb(15, 107, 54) : Color.FromArgb(0, 75, 69),
                TextAlign = ContentAlignment.MiddleRight,
                Location = new Point(card.Width - 54, 6),
                Size = new Size(44, 25)
            };
            var bar = new Panel
            {
                BackColor = Color.FromArgb(223, 230, 228),
                Location = new Point(9, 39),
                Size = new Size(card.Width - 18, 7),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            var fill = new Panel
            {
                BackColor = percent >= 100 ? Color.FromArgb(25, 125, 68) : Color.FromArgb(0, 75, 69),
                Location = Point.Empty,
                Size = new Size((int)Math.Round(bar.Width * percent / 100D), 7)
            };
            bar.Controls.Add(fill);
            var note = new Label
            {
                Text = total == 0 ? "No scheduled classes" : total + " classes · " + (total - clear) + " issues",
                Font = new Font("Segoe UI", 7F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(9, 53),
                Size = new Size(card.Width - 18, 20),
                AutoEllipsis = true
            };
            card.Controls.Add(note);
            card.Controls.Add(bar);
            card.Controls.Add(percentage);
            card.Controls.Add(title);
            card.SizeChanged += (sender, args) =>
            {
                title.Width = Math.Max(30, card.ClientSize.Width - 68);
                percentage.Left = card.ClientSize.Width - percentage.Width - 9;
                bar.Width = Math.Max(0, card.ClientSize.Width - 18);
                fill.Width = Math.Min(bar.Width, (int)Math.Round(bar.Width * percent / 100D));
                note.Width = Math.Max(30, card.ClientSize.Width - 18);
            };
            return card;
        }

        private void RebuildFilterButtons()
        {
            if (categoryFilters == null)
                return;
            categoryFilters.SuspendLayout();
            categoryFilters.Controls.Clear();
            filterButtons.Clear();
            int activeCount = activeIssues.Count;
            foreach (FilterDefinition definition in filters)
            {
                string text = definition.Key == "All" ? "All (" + activeCount + ")" : definition.Key == "Resolved" ? "Resolved (" + resolvedIssues.Count + ")" : definition.Key;
                var button = new Button
                {
                    Text = text,
                    Tag = definition.Key,
                    AutoSize = true,
                    Height = 26,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                    Margin = new Padding(2, 0, 3, 0),
                    Padding = new Padding(7, 0, 7, 0),
                    Cursor = Cursors.Hand,
                    UseVisualStyleBackColor = false
                };
                button.FlatAppearance.BorderSize = 0;
                button.Click += FilterButton_Click;
                StyleFilterButton(button);
                categoryFilters.Controls.Add(button);
                filterButtons.Add(button);
            }

            categoryFilters.ResumeLayout();
        }

        private void StyleFilterButton(Button button)
        {
            bool selected = string.Equals(Convert.ToString(button.Tag), selectedFilter, StringComparison.OrdinalIgnoreCase);
            button.BackColor = selected ? Color.FromArgb(0, 75, 69) : Color.FromArgb(241, 244, 243);
            button.ForeColor = selected ? Color.White : Color.FromArgb(62, 73, 71);
            ApplyRoundedRegion(button, 12);
        }

        private Control CreateIssueCard(ScheduleIssue issue)
        {
            bool isSelected = selectedIssue != null && selectedIssue.Key == issue.Key;
            bool resolved = issue.Kind == IssueKind.ResolvedRequest;
            Color surface = isSelected ? Color.FromArgb(255, 244, 243) : Color.White;
            var card = new RoundedPanel
            {
                BackColor = surface,
                BorderColor = isSelected ? Color.FromArgb(224, 143, 139) : Color.FromArgb(205, 216, 213),
                CornerRadius = 7,
                Height = 94,
                Width = Math.Max(250, issuesList.ClientSize.Width - 30),
                Margin = new Padding(0, 0, 0, 7),
                Padding = new Padding(10, 7, 10, 5),
                Tag = issue,
                Cursor = Cursors.Hand
            };
            var badges = new FlowLayoutPanel
            {
                BackColor = surface,
                FlowDirection = FlowDirection.LeftToRight,
                Location = new Point(10, 6),
                Size = new Size(card.Width - 20, 21),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                WrapContents = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty
            };
            badges.Controls.Add(CreatePill(issue.KindLabel, resolved ? Color.FromArgb(220, 249, 231) : Color.FromArgb(255, 220, 218), resolved ? Color.FromArgb(15, 107, 54) : Color.FromArgb(174, 30, 30)));
            badges.Controls.Add(CreatePill(issue.Severity, issue.Severity == "Warning" ? Color.FromArgb(255, 242, 199) : resolved ? Color.FromArgb(220, 249, 231) : Color.FromArgb(221, 235, 232), issue.Severity == "Warning" ? Color.FromArgb(159, 84, 10) : resolved ? Color.FromArgb(15, 107, 54) : Color.FromArgb(62, 73, 71)));
            badges.Controls.Add(new Label { Text = issue.TimeText, Font = new Font("Consolas", 7.5F), ForeColor = Color.FromArgb(62, 73, 71), AutoSize = true, Margin = new Padding(3, 3, 4, 0) });
            badges.Controls.Add(new Label { Text = resolved ? issue.PrimaryRequest.Status : reviewedIssueKeys.Contains(issue.Key) ? "Reviewed" : isSelected ? "Selected" : "Inspect", AutoSize = true, Font = new Font("Segoe UI", 7.5F, FontStyle.Bold), ForeColor = isSelected ? Color.FromArgb(0, 75, 69) : Color.FromArgb(77, 91, 89), TextAlign = ContentAlignment.MiddleRight, Margin = new Padding(4, 3, 0, 0) });
            var title = new Label
            {
                Text = issue.Title,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(31, 40, 39),
                Location = new Point(10, 31),
                Size = new Size(card.Width - 20, 20),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                BackColor = surface
            };
            var description = new Label
            {
                Text = issue.Description,
                Font = new Font("Segoe UI", 7.5F),
                ForeColor = Color.FromArgb(77, 91, 89),
                Location = new Point(10, 54),
                Size = new Size(card.Width - 20, 30),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right,
                AutoEllipsis = true,
                BackColor = surface
            };
            card.Controls.Add(description);
            card.Controls.Add(title);
            card.Controls.Add(badges);
            AttachIssueClick(card, issue);
            card.SizeChanged += (sender, args) =>
            {
                badges.Width = Math.Max(150, card.ClientSize.Width - 20);
                title.Width = Math.Max(150, card.ClientSize.Width - 20);
                description.Width = Math.Max(150, card.ClientSize.Width - 20);
            };
            return card;
        }

        private Control CreateEmptyIssueCard(string text)
        {
            return new Label
            {
                Text = text,
                Width = Math.Max(250, issuesList.ClientSize.Width - 30),
                Height = 80,
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.FromArgb(108, 119, 117),
                Margin = new Padding(0, 12, 0, 0)
            };
        }

        private Label CreatePill(string text, Color backColor, Color foreColor)
        {
            var pill = new Label
            {
                Text = text,
                AutoSize = true,
                BackColor = backColor,
                ForeColor = foreColor,
                Font = new Font("Segoe UI", 7F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter,
                Padding = new Padding(7, 2, 7, 2),
                Margin = new Padding(0, 1, 6, 0)
            };
            ApplyRoundedRegion(pill, 9);
            return pill;
        }

        private void SetDetailRows(bool isConflict)
        {
            if (detailLayout == null || selectedIssue == null)
                return;
            bool isOverload = selectedIssue.Kind == IssueKind.Overload;
            bool isResolved = selectedIssue.Kind == IssueKind.ResolvedRequest;
            // Keep the comparison cards for conflicts, overload reviews, and resolved requests.
            conflictPairLayout.Visible = true;
            recommendationCard.Visible = !isResolved;
            overrideTitle.Visible = isConflict;
            overrideLayout.Visible = isConflict;
            precheck.Visible = isConflict || isOverload;
            actionLayout.Visible = !isResolved;
            detailLayout.SuspendLayout();
            detailLayout.RowStyles[4].SizeType = SizeType.Percent;
            detailLayout.RowStyles[4].Height = 42F;
            detailLayout.RowStyles[5].SizeType = isResolved ? SizeType.Absolute : SizeType.Percent;
            detailLayout.RowStyles[5].Height = isResolved ? 0F : 34F;
            detailLayout.RowStyles[6].Height = isConflict ? 22F : 0F;
            detailLayout.RowStyles[7].Height = isConflict ? 52F : 0F;
            detailLayout.RowStyles[8].Height = (isConflict || isOverload) ? 44F : 0F;
            detailLayout.RowStyles[9].Height = isResolved ? 0F : 44F;
            detailLayout.ResumeLayout(true);
        }

        private void ResizeIssueCards()
        {
            if (issuesList == null)
                return;
            int width = Math.Max(250, issuesList.ClientSize.Width - 30);
            foreach (Control control in issuesList.Controls)
            {
                RoundedPanel card = control as RoundedPanel;
                if (card != null)
                    card.Width = width;
                else
                    control.Width = width;
            }
        }

        private void ResizeReadinessCards()
        {
            if (readinessItems == null)
                return;
            int count = readinessItems.Controls.Count;
            if (count == 0)
                return;
            int gaps = readinessItems.Controls.Cast<Control>().Sum(control => control.Margin.Horizontal);
            int cardWidth = Math.Max(130, (readinessItems.ClientSize.Width - gaps) / count);
            for (int index = 0; index < count; index++)
            {
                Control control = readinessItems.Controls[index];
                control.Width = cardWidth;
            }
        }

        private void LayoutReadinessCard()
        {
            if (readinessCard == null || readinessItems == null || readinessCard.ClientSize.Width < 1)
                return;
            int contentWidth = Math.Max(1, readinessCard.ClientSize.Width - 28);
            int targetWidth = Math.Min(290, Math.Max(150, (int)(contentWidth * 0.55)));
            int titleWidth = Math.Max(100, contentWidth - targetWidth - 10);
            readinessTitle.Location = new Point(14, 8);
            readinessTitle.Size = new Size(titleWidth, 24);
            readinessTarget.Location = new Point(14 + titleWidth + 10, 8);
            readinessTarget.Size = new Size(targetWidth, 24);
            readinessItems.Location = new Point(14, 38);
            readinessItems.Size = new Size(contentWidth, Math.Max(0, readinessCard.ClientSize.Height - 48));
            ResizeReadinessCards();
        }

        private void LayoutDetailHeader()
        {
            if (detailCode == null || detailCard == null)
                return;
            detailCode.Location = new Point(Math.Max(100, detailCard.ClientSize.Width - detailCode.Width - 16), 13);
        }

        private void LayoutToolbarActions()
        {
            if (toolbarCard == null || btnRunScan == null)
                return;
            btnRunScan.Location = new Point(Math.Max(14, toolbarCard.ClientSize.Width - btnRunScan.Width - 14), 51);
        }

        private void FitPickerDropDown(object sender, EventArgs e)
        {
            var picker = (ComboBox)sender;
            int width = picker.Width;
            foreach (object item in picker.Items)
                width = Math.Max(width, TextRenderer.MeasureText(picker.GetItemText(item), picker.Font).Width + SystemInformation.VerticalScrollBarWidth + 12);
            picker.DropDownWidth = Math.Min(width, Screen.FromControl(picker).WorkingArea.Width - 40);
        }

        private static void ApplyRoundedRegion(Control control, int radius)
        {
            EventHandler resize = null;
            resize = (sender, args) =>
            {
                if (control.Width < 2 || control.Height < 2)
                    return;
                float diameter = Math.Min(radius * 2F, Math.Min(control.Width, control.Height));
                using (var path = new GraphicsPath())
                {
                    path.AddArc(0, 0, diameter, diameter, 180, 90);
                    path.AddArc(control.Width - diameter, 0, diameter, diameter, 270, 90);
                    path.AddArc(control.Width - diameter, control.Height - diameter, diameter, diameter, 0, 90);
                    path.AddArc(0, control.Height - diameter, diameter, diameter, 90, 90);
                    path.CloseFigure();
                    if (control.Region != null)
                        control.Region.Dispose();
                    control.Region = new Region(path);
                }
            };
            control.SizeChanged += resize;
            resize(control, EventArgs.Empty);
        }

#endregion
        private void InitializeConflictDashboardAppearance()
        {
            this.metricsLayout.Controls.Add(this.BuildMetricCard("Active Issues", "0", "Schedule and load flags", "!", Color.FromArgb(255, 230, 228), Color.FromArgb(185, 35, 35), out this.activeValue, out this.activeNote), 0, 0);
            this.metricsLayout.Controls.Add(this.BuildMetricCard("Schedule Health", "100%", "0 / 0 classes clear", "✿", Color.FromArgb(220, 249, 231), Color.FromArgb(15, 107, 54), out this.healthValue, out this.healthNote), 1, 0);
            this.metricsLayout.Controls.Add(this.BuildMetricCard("Unassigned Offerings", "0", "Active subjects without a class", "▣", Color.FromArgb(255, 242, 199), Color.FromArgb(159, 84, 10), out this.unassignedValue, out this.unassignedNote), 2, 0);
            this.metricsLayout.Controls.Add(this.BuildMetricCard("Resolved Today", "0", "Requests reviewed today", "✓", Color.FromArgb(221, 235, 232), Color.FromArgb(0, 75, 69), out this.resolvedValue, out this.resolvedNote), 3, 0);
            this.detailCard.Controls.Remove(this.detailLayout);
            this.detailLayout.Dispose();
            this.detailLayout = (TableLayoutPanel)this.CreateDetailLayout();
            this.detailCard.Controls.Add(this.detailLayout);
        }

        private void InitializeResolutionPickerAppearance()
        {
            slotPicker.DropDown += FitPickerDropDown;
            roomPicker.DropDown += FitPickerDropDown;
        }

        private void InitializeConflictLayoutEvents()
        {
            issuesCard.SizeChanged += (sender, args) => ResizeIssueCards();
            readinessItems.SizeChanged += (sender, args) => ResizeReadinessCards();
            readinessCard.SizeChanged += (sender, args) => LayoutReadinessCard();
            detailCard.SizeChanged += (sender, args) => LayoutDetailHeader();
            toolbarCard.SizeChanged += (sender, args) => LayoutToolbarActions();
            ApplyRoundedRegion(btnRunScan, 8);
        }

        private void InitializeConflictLayout()
        {
            LayoutReadinessCard();
            LayoutDetailHeader();
            LayoutToolbarActions();
            search.HandleCreated += (sender, args) => SendMessage(search.Handle, 0x1501, 1, "Search subject, room, faculty...");
        }
    }
}
