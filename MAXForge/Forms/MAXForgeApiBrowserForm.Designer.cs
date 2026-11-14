using System;
using System.Drawing;
using System.Windows.Forms;

namespace MAXForge.Forms
{
    partial class MAXForgeApiBrowserForm
    {
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>Required method for Designer support.</summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            this.search = new MAXForge.Controls.MAXForgeTextBox();
            this.category = new MAXForge.Controls.MAXForgeComboBox();
            this.version = new MAXForge.Controls.MAXForgeTextBox();
            this.results = new System.Windows.Forms.DataGridView();
            this.symbol = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.owner = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.kind = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.availability = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.details = new MAXForge.Controls.MAXForgeTextBox();
            this.status = new System.Windows.Forms.Label();
            this.documentation = new MAXForge.Controls.MAXForgeButton();
            this.layout = new System.Windows.Forms.TableLayoutPanel();
            this.introduction = new System.Windows.Forms.Label();
            this.filters = new System.Windows.Forms.TableLayoutPanel();
            this.nameLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.versionLabel = new System.Windows.Forms.Label();
            this.actions = new System.Windows.Forms.FlowLayoutPanel();
            this.close = new MAXForge.Controls.MAXForgeButton();
            this.importCatalogue = new MAXForge.Controls.MAXForgeButton();
            this.importReport = new MAXForge.Controls.MAXForgeButton();
            this.exportCatalogue = new MAXForge.Controls.MAXForgeButton();
            this.discoverRuntime = new MAXForge.Controls.MAXForgeButton();
            ((System.ComponentModel.ISupportInitialize)(this.results)).BeginInit();
            this.layout.SuspendLayout();
            this.filters.SuspendLayout();
            this.actions.SuspendLayout();
            this.SuspendLayout();
            // 
            // search
            // 
            this.search.AccessibleName = "API name prefix";
            this.search.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.search.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.search.Dock = System.Windows.Forms.DockStyle.Fill;
            this.search.Enabled = false;
            this.search.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.search.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.search.Location = new System.Drawing.Point(3, 26);
            this.search.Name = "search";
            this.search.Size = new System.Drawing.Size(494, 23);
            this.search.TabIndex = 0;
            this.search.TextChanged += new System.EventHandler(this.RefreshResults);
            // 
            // category
            // 
            this.category.AccessibleName = "API category";
            this.category.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.category.Dock = System.Windows.Forms.DockStyle.Fill;
            this.category.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.category.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.category.Enabled = false;
            this.category.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.category.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.category.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.category.ItemHeight = 20;
            this.category.Location = new System.Drawing.Point(503, 26);
            this.category.Name = "category";
            this.category.Size = new System.Drawing.Size(221, 26);
            this.category.TabIndex = 1;
            this.category.SelectedIndexChanged += new System.EventHandler(this.RefreshResults);
            // 
            // version
            // 
            this.version.AccessibleName = "Target release year";
            this.version.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.version.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.version.Dock = System.Windows.Forms.DockStyle.Fill;
            this.version.Enabled = false;
            this.version.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.version.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.version.Location = new System.Drawing.Point(730, 26);
            this.version.Name = "version";
            this.version.Size = new System.Drawing.Size(177, 23);
            this.version.TabIndex = 2;
            this.version.Text = "2026";
            this.version.TextChanged += new System.EventHandler(this.RefreshResults);
            // 
            // results
            // 
            this.results.AccessibleName = "API search results";
            this.results.AllowUserToAddRows = false;
            this.results.AllowUserToDeleteRows = false;
            this.results.AllowUserToResizeRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(59)))), ((int)(((byte)(64)))));
            this.results.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.results.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.results.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.results.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.results.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.symbol,
            this.owner,
            this.kind,
            this.availability});
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(113)))), ((int)(((byte)(151)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.results.DefaultCellStyle = dataGridViewCellStyle3;
            this.results.Dock = System.Windows.Forms.DockStyle.Fill;
            this.results.EnableHeadersVisualStyles = false;
            this.results.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(86)))), ((int)(((byte)(92)))), ((int)(((byte)(99)))));
            this.results.Location = new System.Drawing.Point(15, 109);
            this.results.MultiSelect = false;
            this.results.Name = "results";
            this.results.ReadOnly = true;
            this.results.VirtualMode = true;
            this.results.CellValueNeeded += new System.Windows.Forms.DataGridViewCellValueEventHandler(this.ResultCellValueNeeded);
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(62)))), ((int)(((byte)(67)))));
            dataGridViewCellStyle4.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.results.RowHeadersDefaultCellStyle = dataGridViewCellStyle4;
            this.results.RowHeadersVisible = false;
            this.results.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.results.Size = new System.Drawing.Size(910, 202);
            this.results.TabIndex = 2;
            this.results.SelectionChanged += new System.EventHandler(this.ShowSelection);
            // 
            // symbol
            // 
            this.symbol.HeaderText = "Symbol";
            this.symbol.Name = "symbol";
            this.symbol.ReadOnly = true;
            this.symbol.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // owner
            // 
            this.owner.HeaderText = "Owner";
            this.owner.Name = "owner";
            this.owner.ReadOnly = true;
            this.owner.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // kind
            // 
            this.kind.HeaderText = "Category";
            this.kind.Name = "kind";
            this.kind.ReadOnly = true;
            this.kind.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // availability
            // 
            this.availability.FillWeight = 150F;
            this.availability.HeaderText = "Evidence for release";
            this.availability.Name = "availability";
            this.availability.ReadOnly = true;
            this.availability.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            // 
            // details
            // 
            this.details.AccessibleName = "Selected API details";
            this.details.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(53)))), ((int)(((byte)(57)))), ((int)(((byte)(62)))));
            this.details.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.details.Dock = System.Windows.Forms.DockStyle.Fill;
            this.details.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.details.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.details.Location = new System.Drawing.Point(15, 317);
            this.details.Multiline = true;
            this.details.Name = "details";
            this.details.ReadOnly = true;
            this.details.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.details.Size = new System.Drawing.Size(910, 239);
            this.details.TabIndex = 3;
            // 
            // status
            // 
            this.status.Dock = System.Windows.Forms.DockStyle.Fill;
            this.status.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.status.Location = new System.Drawing.Point(15, 559);
            this.status.Name = "status";
            this.status.Size = new System.Drawing.Size(910, 30);
            this.status.TabIndex = 4;
            this.status.Text = "Loading catalogue...";
            this.status.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // documentation
            // 
            this.documentation.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.documentation.Enabled = false;
            this.documentation.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.documentation.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.documentation.Location = new System.Drawing.Point(636, 3);
            this.documentation.Name = "documentation";
            this.documentation.Size = new System.Drawing.Size(175, 30);
            this.documentation.TabIndex = 1;
            this.documentation.Text = "Open Autodesk Help";
            this.documentation.UseVisualStyleBackColor = false;
            this.documentation.Click += new System.EventHandler(this.OpenDocumentation);
            // 
            // layout
            // 
            this.layout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.layout.ColumnCount = 1;
            this.layout.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.layout.Controls.Add(this.introduction, 0, 0);
            this.layout.Controls.Add(this.filters, 0, 1);
            this.layout.Controls.Add(this.results, 0, 2);
            this.layout.Controls.Add(this.details, 0, 3);
            this.layout.Controls.Add(this.status, 0, 4);
            this.layout.Controls.Add(this.actions, 0, 5);
            this.layout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.layout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.layout.Location = new System.Drawing.Point(0, 0);
            this.layout.Name = "layout";
            this.layout.Padding = new System.Windows.Forms.Padding(12);
            this.layout.RowCount = 6;
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 0F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 58F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 46F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 54F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 30F));
            this.layout.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 74F));
            this.layout.Size = new System.Drawing.Size(940, 640);
            this.layout.TabIndex = 0;
            // 
            // introduction
            // 
            this.introduction.Dock = System.Windows.Forms.DockStyle.Fill;
            this.introduction.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.introduction.Location = new System.Drawing.Point(15, 12);
            this.introduction.Name = "introduction";
            this.introduction.Size = new System.Drawing.Size(910, 36);
            this.introduction.TabIndex = 0;
            this.introduction.Text = "";
            this.introduction.Visible = false;
            this.introduction.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // filters
            // 
            this.filters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.filters.ColumnCount = 3;
            this.filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 55F));
            this.filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.filters.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 20F));
            this.filters.Controls.Add(this.nameLabel, 0, 0);
            this.filters.Controls.Add(this.categoryLabel, 1, 0);
            this.filters.Controls.Add(this.versionLabel, 2, 0);
            this.filters.Controls.Add(this.search, 0, 1);
            this.filters.Controls.Add(this.category, 1, 1);
            this.filters.Controls.Add(this.version, 2, 1);
            this.filters.Dock = System.Windows.Forms.DockStyle.Fill;
            this.filters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.filters.Location = new System.Drawing.Point(15, 51);
            this.filters.Name = "filters";
            this.filters.RowCount = 2;
            this.filters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 23F));
            this.filters.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.filters.Size = new System.Drawing.Size(910, 52);
            this.filters.TabIndex = 1;
            // 
            // nameLabel
            // 
            this.nameLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.nameLabel.Location = new System.Drawing.Point(3, 0);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(494, 23);
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Name starts with";
            this.nameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // categoryLabel
            // 
            this.categoryLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.categoryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.categoryLabel.Location = new System.Drawing.Point(503, 0);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(221, 23);
            this.categoryLabel.TabIndex = 1;
            this.categoryLabel.Text = "Category";
            this.categoryLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // versionLabel
            // 
            this.versionLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.versionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.versionLabel.Location = new System.Drawing.Point(730, 0);
            this.versionLabel.Name = "versionLabel";
            this.versionLabel.Size = new System.Drawing.Size(177, 23);
            this.versionLabel.TabIndex = 2;
            this.versionLabel.Text = "Year (blank = any)";
            this.versionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // actions
            // 
            this.actions.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(49)))), ((int)(((byte)(53)))));
            this.actions.Controls.Add(this.close);
            this.actions.Controls.Add(this.documentation);
            this.actions.Controls.Add(this.exportCatalogue);
            this.actions.Controls.Add(this.importReport);
            this.actions.Controls.Add(this.importCatalogue);
            this.actions.Controls.Add(this.discoverRuntime);
            this.actions.Dock = System.Windows.Forms.DockStyle.Fill;
            this.actions.FlowDirection = System.Windows.Forms.FlowDirection.RightToLeft;
            this.actions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.actions.Location = new System.Drawing.Point(15, 592);
            this.actions.Name = "actions";
            this.actions.Size = new System.Drawing.Size(910, 33);
            this.actions.TabIndex = 5;
            // 
            // close
            // 
            this.close.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(110)))), ((int)(((byte)(118)))));
            this.close.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.close.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.close.Location = new System.Drawing.Point(817, 3);
            this.close.Name = "close";
            this.close.Size = new System.Drawing.Size(90, 30);
            this.close.TabIndex = 0;
            this.close.Text = "Close";
            this.close.UseVisualStyleBackColor = false;
            this.close.Click += new System.EventHandler(this.CloseBrowser);
            // discoverRuntime: MAXForgePalette.ButtonBackground / TextPrimary defaults.
            this.discoverRuntime.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.discoverRuntime.Enabled = false;
            this.discoverRuntime.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.discoverRuntime.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.discoverRuntime.Location = new System.Drawing.Point(82, 3);
            this.discoverRuntime.Name = "discoverRuntime";
            this.discoverRuntime.Size = new System.Drawing.Size(130, 30);
            this.discoverRuntime.TabIndex = 5;
            this.discoverRuntime.Text = "Discover runtime";
            this.discoverRuntime.UseVisualStyleBackColor = false;
            this.discoverRuntime.Click += new System.EventHandler(this.DiscoverRuntime);
            // exportCatalogue: MAXForgePalette.ButtonBackground / TextPrimary design-time defaults.
            this.exportCatalogue.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.exportCatalogue.Enabled = false;
            this.exportCatalogue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exportCatalogue.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.exportCatalogue.Location = new System.Drawing.Point(500, 3);
            this.exportCatalogue.Name = "exportCatalogue";
            this.exportCatalogue.Size = new System.Drawing.Size(130, 30);
            this.exportCatalogue.TabIndex = 2;
            this.exportCatalogue.Text = "Export catalogue";
            this.exportCatalogue.UseVisualStyleBackColor = false;
            this.exportCatalogue.Click += new System.EventHandler(this.ExportCatalogue);
            // importReport: MAXForgePalette.ButtonBackground / TextPrimary design-time defaults.
            this.importReport.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.importReport.Enabled = false;
            this.importReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.importReport.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.importReport.Location = new System.Drawing.Point(364, 3);
            this.importReport.Name = "importReport";
            this.importReport.Size = new System.Drawing.Size(130, 30);
            this.importReport.TabIndex = 3;
            this.importReport.Text = "Import report";
            this.importReport.UseVisualStyleBackColor = false;
            this.importReport.Click += new System.EventHandler(this.ImportReport);
            // importCatalogue: MAXForgePalette.ButtonBackground / TextPrimary design-time defaults.
            this.importCatalogue.BackColor = System.Drawing.Color.FromArgb(104, 110, 118);
            this.importCatalogue.Enabled = false;
            this.importCatalogue.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.importCatalogue.ForeColor = System.Drawing.Color.FromArgb(228, 230, 232);
            this.importCatalogue.Location = new System.Drawing.Point(218, 3);
            this.importCatalogue.Name = "importCatalogue";
            this.importCatalogue.Size = new System.Drawing.Size(140, 30);
            this.importCatalogue.TabIndex = 4;
            this.importCatalogue.Text = "Import catalogue";
            this.importCatalogue.UseVisualStyleBackColor = false;
            this.importCatalogue.Click += new System.EventHandler(this.ImportCatalogue);
            // 
            // MAXForgeApiBrowserForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(41)))), ((int)(((byte)(43)))), ((int)(((byte)(46)))));
            this.CancelButton = this.close;
            this.ClientSize = new System.Drawing.Size(940, 640);
            this.Controls.Add(this.layout);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(230)))), ((int)(((byte)(232)))));
            this.MinimumSize = new System.Drawing.Size(760, 560);
            this.Name = "MAXForgeApiBrowserForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MAXForge - API Catalogue";
            ((System.ComponentModel.ISupportInitialize)(this.results)).EndInit();
            this.layout.ResumeLayout(false);
            this.layout.PerformLayout();
            this.filters.ResumeLayout(false);
            this.filters.PerformLayout();
            this.actions.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private MAXForge.Controls.MAXForgeTextBox search;
        private MAXForge.Controls.MAXForgeComboBox category;
        private MAXForge.Controls.MAXForgeTextBox version;
        private System.Windows.Forms.DataGridView results;
        private MAXForge.Controls.MAXForgeTextBox details;
        private System.Windows.Forms.Label status;
        private MAXForge.Controls.MAXForgeButton documentation;
        private System.Windows.Forms.TableLayoutPanel layout;
        private System.Windows.Forms.Label introduction;
        private System.Windows.Forms.TableLayoutPanel filters;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Label versionLabel;
        private System.Windows.Forms.FlowLayoutPanel actions;
        private MAXForge.Controls.MAXForgeButton close;
        private MAXForge.Controls.MAXForgeButton importCatalogue;
        private MAXForge.Controls.MAXForgeButton importReport;
        private MAXForge.Controls.MAXForgeButton exportCatalogue;
        private MAXForge.Controls.MAXForgeButton discoverRuntime;
        private System.Windows.Forms.DataGridViewTextBoxColumn symbol;
        private System.Windows.Forms.DataGridViewTextBoxColumn owner;
        private System.Windows.Forms.DataGridViewTextBoxColumn kind;
        private System.Windows.Forms.DataGridViewTextBoxColumn availability;
    }
}
