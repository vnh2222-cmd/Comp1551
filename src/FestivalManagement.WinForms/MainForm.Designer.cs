#nullable enable
using FestivalManagement.WinForms.Styling;

namespace FestivalManagement.WinForms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;
    private Panel outerPanel = null!;
    private TableLayoutPanel rootLayout = null!;
    private Panel headerPanel = null!;
    private Panel headerAccent = null!;
    private Label titleLabel = null!;
    private Label subtitleLabel = null!;
    private Button themeToggleButton = null!;
    private TableLayoutPanel summaryLayout = null!;
    private Label shownCountLabel = null!;
    private Label performerCountLabel = null!;
    private Label crewCountLabel = null!;
    private Label vendorCountLabel = null!;
    private TableLayoutPanel controlsPanel = null!;
    private TextBox searchTextBox = null!;
    private Button searchButton = null!;
    private ComboBox roleFilterComboBox = null!;
    private ComboBox sortComboBox = null!;
    private Button refreshButton = null!;
    private Button recycleBinButton = null!;
    private Panel contentHost = null!;
    private TableLayoutPanel contentLayout = null!;
    private TableLayoutPanel peoplePanel = null!;
    private Panel peopleHeaderPanel = null!;
    private Label peopleHeadingLabel = null!;
    private FlowLayoutPanel actionPanel = null!;
    private Button addButton = null!;
    private Button editButton = null!;
    private Button deleteButton = null!;
    private Button reportButton = null!;
    private Button exportExcelButton = null!;
    private DataGridView peopleGrid = null!;
    private TableLayoutPanel detailsPanel = null!;
    private Label detailsHeadingLabel = null!;
    private Label detailsNameLabel = null!;
    private Label detailsRoleLabel = null!;
    private Label detailsIdLabel = null!;
    private Label detailsTelephoneLabel = null!;
    private Label detailsEmailLabel = null!;
    private RichTextBox detailsSummaryBox = null!;
    private TableLayoutPanel statusPanel = null!;
    private Label statusLabel = null!;
    private Label recordCountLabel = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }

        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        outerPanel = new Panel();
        rootLayout = new TableLayoutPanel();
        headerPanel = new Panel();
        headerAccent = new Panel();
        titleLabel = new Label();
        subtitleLabel = new Label();
        themeToggleButton = new RoundedButton();
        summaryLayout = new TableLayoutPanel();
        controlsPanel = new TableLayoutPanel();
        searchTextBox = new TextBox();
        searchButton = new RoundedButton();
        roleFilterComboBox = new ComboBox();
        sortComboBox = new ComboBox();
        refreshButton = new RoundedButton();
        recycleBinButton = new RoundedButton();
        contentHost = new Panel();
        contentLayout = new TableLayoutPanel();
        peoplePanel = new TableLayoutPanel();
        peopleHeaderPanel = new Panel();
        peopleHeadingLabel = new Label();
        actionPanel = new FlowLayoutPanel();
        addButton = new RoundedButton();
        editButton = new RoundedButton();
        deleteButton = new RoundedButton();
        reportButton = new RoundedButton();
        exportExcelButton = new RoundedButton();
        peopleGrid = new DataGridView();
        detailsPanel = new TableLayoutPanel();
        detailsHeadingLabel = new Label();
        detailsNameLabel = new Label();
        detailsRoleLabel = new Label();
        detailsIdLabel = new Label();
        detailsTelephoneLabel = new Label();
        detailsEmailLabel = new Label();
        detailsSummaryBox = new RichTextBox();
        statusPanel = new TableLayoutPanel();
        statusLabel = new Label();
        recordCountLabel = new Label();

        SuspendLayout();

        outerPanel.Dock = DockStyle.Fill;
        outerPanel.BackColor = FestivalTheme.Canvas;
        outerPanel.Controls.Add(rootLayout);

        // The view centres a capped dashboard width so large monitors do not stretch the table.
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowCount = 5;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 78F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        rootLayout.BackColor = FestivalTheme.Canvas;

        headerPanel.Dock = DockStyle.Fill;
        headerPanel.BackColor = Color.White;
        headerPanel.Margin = new Padding(0, 0, 0, 10);
        headerAccent.Dock = DockStyle.Left;
        headerAccent.Width = 6;
        headerAccent.BackColor = FestivalTheme.Blue;
        titleLabel.AutoSize = true;
        titleLabel.Text = "Festival Management";
        titleLabel.Location = new Point(22, 8);
        titleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        titleLabel.ForeColor = FestivalTheme.Ink;
        subtitleLabel.AutoSize = true;
        subtitleLabel.Text = "People and operations";
        subtitleLabel.Location = new Point(24, 40);
        subtitleLabel.Font = new Font("Segoe UI", 9F);
        subtitleLabel.ForeColor = FestivalTheme.Muted;
        headerPanel.Controls.Add(headerAccent);
        headerPanel.Controls.Add(titleLabel);
        headerPanel.Controls.Add(subtitleLabel);
        var themeActions = new FlowLayoutPanel
        {
            Dock = DockStyle.Right,
            Width = 144,
            Padding = new Padding(8, 12, 12, 0),
            WrapContents = false
        };
        FestivalTheme.StyleButton(themeToggleButton, FestivalTheme.Sky, 124);
        themeToggleButton.Margin = new Padding(0);
        themeActions.Controls.Add(themeToggleButton);
        headerPanel.Controls.Add(themeActions);

        summaryLayout.Dock = DockStyle.Fill;
        summaryLayout.Margin = new Padding(0, 0, 0, 12);
        summaryLayout.ColumnCount = 4;
        summaryLayout.RowCount = 1;
        for (var index = 0; index < 4; index++)
        {
            summaryLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        }
        summaryLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        summaryLayout.Controls.Add(CreateSummaryCard("SHOWN PEOPLE", FestivalTheme.Blue, out shownCountLabel), 0, 0);
        summaryLayout.Controls.Add(CreateSummaryCard("PERFORMERS", FestivalTheme.Sky, out performerCountLabel), 1, 0);
        summaryLayout.Controls.Add(CreateSummaryCard("CREW", FestivalTheme.Mint, out crewCountLabel), 2, 0);
        summaryLayout.Controls.Add(CreateSummaryCard("VENDORS", FestivalTheme.Pink, out vendorCountLabel), 3, 0);

        // A two-row toolbar keeps field labels aligned while remaining one compact strip.
        controlsPanel.Dock = DockStyle.Fill;
        controlsPanel.BackColor = Color.White;
        controlsPanel.Margin = new Padding(0, 0, 0, 12);
        controlsPanel.Padding = new Padding(14, 6, 14, 8);
        controlsPanel.ColumnCount = 6;
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 98F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 29F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 31F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 102F));
        controlsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 116F));
        controlsPanel.RowCount = 2;
        controlsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 17F));
        controlsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        controlsPanel.Controls.Add(CreateToolbarLabel("SEARCH"), 0, 0);
        controlsPanel.Controls.Add(CreateToolbarLabel("ROLE"), 2, 0);
        controlsPanel.Controls.Add(CreateToolbarLabel("SORT BY"), 3, 0);
        searchTextBox.Dock = DockStyle.Fill;
        searchTextBox.PlaceholderText = "Name or email";
        searchTextBox.Margin = new Padding(0, 2, 10, 2);
        searchTextBox.BorderStyle = BorderStyle.FixedSingle;
        searchTextBox.Font = new Font("Segoe UI", 9.5F);
        searchButton.Text = "Search";
        FestivalTheme.StyleButton(searchButton, FestivalTheme.Blue, 88);
        searchButton.MinimumSize = new Size(88, 36);
        searchButton.Margin = new Padding(0, 0, 10, 0);
        roleFilterComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        roleFilterComboBox.Dock = DockStyle.Fill;
        roleFilterComboBox.Margin = new Padding(0, 2, 10, 2);
        roleFilterComboBox.FlatStyle = FlatStyle.Flat;
        sortComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        sortComboBox.Dock = DockStyle.Fill;
        sortComboBox.Margin = new Padding(0, 2, 10, 2);
        sortComboBox.FlatStyle = FlatStyle.Flat;
        refreshButton.Text = "Refresh";
        FestivalTheme.StyleButton(refreshButton, FestivalTheme.Sky, 92);
        refreshButton.MinimumSize = new Size(92, 36);
        refreshButton.Margin = new Padding(0, 0, 10, 0);
        recycleBinButton.Text = "Recycle Bin";
        FestivalTheme.StyleButton(recycleBinButton, FestivalTheme.Pink, 116);
        recycleBinButton.Margin = new Padding(0);
        controlsPanel.Controls.Add(searchTextBox, 0, 1);
        controlsPanel.Controls.Add(searchButton, 1, 1);
        controlsPanel.Controls.Add(roleFilterComboBox, 2, 1);
        controlsPanel.Controls.Add(sortComboBox, 3, 1);
        controlsPanel.Controls.Add(refreshButton, 4, 1);
        controlsPanel.Controls.Add(recycleBinButton, 5, 1);

        contentHost.Dock = DockStyle.Fill;
        contentHost.BackColor = FestivalTheme.Canvas;
        contentHost.Controls.Add(contentLayout);
        contentLayout.Dock = DockStyle.Top;
        contentLayout.Height = 400;
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        peoplePanel.Dock = DockStyle.Fill;
        peoplePanel.BackColor = Color.White;
        peoplePanel.Margin = new Padding(0, 0, 10, 0);
        peoplePanel.ColumnCount = 1;
        peoplePanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        peoplePanel.RowCount = 2;
        peoplePanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        peoplePanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        peopleHeaderPanel.Dock = DockStyle.Fill;
        peopleHeadingLabel.AutoSize = true;
        peopleHeadingLabel.Text = "People";
        peopleHeadingLabel.Location = new Point(16, 17);
        peopleHeadingLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
        peopleHeadingLabel.ForeColor = FestivalTheme.Ink;
        peopleHeaderPanel.Controls.Add(peopleHeadingLabel);

        actionPanel.Dock = DockStyle.Right;
        actionPanel.Width = 510;
        actionPanel.FlowDirection = FlowDirection.LeftToRight;
        actionPanel.WrapContents = false;
        actionPanel.Padding = new Padding(0, 10, 0, 0);
        addButton.Text = "Add";
        FestivalTheme.StyleButton(addButton, FestivalTheme.Blue, 78);
        editButton.Text = "Edit";
        FestivalTheme.StyleButton(editButton, FestivalTheme.Sky, 72);
        deleteButton.Text = "Delete";
        FestivalTheme.StyleButton(deleteButton, FestivalTheme.Pink, 82);
        reportButton.Text = "Cost report";
        FestivalTheme.StyleButton(reportButton, FestivalTheme.Mint, 114);
        exportExcelButton.Text = "Export Excel";
        FestivalTheme.StyleButton(exportExcelButton, FestivalTheme.Blue, 120);
        addButton.Margin = new Padding(0, 0, 8, 0);
        editButton.Margin = new Padding(0, 0, 8, 0);
        deleteButton.Margin = new Padding(0, 0, 8, 0);
        reportButton.Margin = new Padding(0, 0, 8, 0);
        exportExcelButton.Margin = new Padding(0);
        actionPanel.Controls.AddRange([addButton, editButton, deleteButton, reportButton, exportExcelButton]);
        peopleHeaderPanel.Controls.Add(actionPanel);

        peopleGrid.AllowUserToAddRows = false;
        peopleGrid.AllowUserToDeleteRows = false;
        peopleGrid.AutoGenerateColumns = false;
        peopleGrid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        peopleGrid.Dock = DockStyle.Fill;
        peopleGrid.Margin = new Padding(0);
        peopleGrid.MultiSelect = false;
        peopleGrid.ReadOnly = true;
        peopleGrid.RowHeadersVisible = false;
        peopleGrid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        peopleGrid.Columns.AddRange(
        [
            new DataGridViewTextBoxColumn { DataPropertyName = "PersonId", HeaderText = "ID", FillWeight = 38F, MinimumWidth = 45 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Name", HeaderText = "Name", FillWeight = 110F, MinimumWidth = 110 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Telephone", HeaderText = "Telephone", FillWeight = 90F, MinimumWidth = 95 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Email", HeaderText = "Email", FillWeight = 160F, MinimumWidth = 145 },
            new DataGridViewTextBoxColumn { DataPropertyName = "Role", HeaderText = "Role", FillWeight = 72F, MinimumWidth = 80 }
        ]);
        FestivalTheme.StylePeopleGrid(peopleGrid);
        peoplePanel.Controls.Add(peopleHeaderPanel, 0, 0);
        peoplePanel.Controls.Add(peopleGrid, 0, 1);

        // The selected row's full details move here instead of being clipped in the grid.
        detailsPanel.Dock = DockStyle.Fill;
        detailsPanel.BackColor = Color.White;
        detailsPanel.Margin = new Padding(10, 0, 0, 0);
        detailsPanel.ColumnCount = 1;
        detailsPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        detailsPanel.RowCount = 7;
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        detailsPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ConfigureDetailsLabel(detailsHeadingLabel, "Selected person", 11F, FontStyle.Bold, FestivalTheme.Ink);
        ConfigureDetailsLabel(detailsNameLabel, "Select a row", 15F, FontStyle.Bold, FestivalTheme.Ink);
        ConfigureDetailsLabel(detailsRoleLabel, "Details will appear here", 9.5F, FontStyle.Regular, FestivalTheme.Muted);
        ConfigureDetailsLabel(detailsIdLabel, string.Empty, 9.5F, FontStyle.Regular, FestivalTheme.Muted);
        ConfigureDetailsLabel(detailsTelephoneLabel, string.Empty, 9.5F, FontStyle.Regular, FestivalTheme.Ink);
        ConfigureDetailsLabel(detailsEmailLabel, string.Empty, 9.5F, FontStyle.Regular, FestivalTheme.Ink);
        detailsSummaryBox.ReadOnly = true;
        detailsSummaryBox.BorderStyle = BorderStyle.None;
        detailsSummaryBox.BackColor = Color.White;
        detailsSummaryBox.ForeColor = FestivalTheme.Ink;
        detailsSummaryBox.Font = new Font("Segoe UI", 9.5F);
        detailsSummaryBox.ScrollBars = RichTextBoxScrollBars.Vertical;
        detailsSummaryBox.Dock = DockStyle.Fill;
        detailsSummaryBox.Margin = new Padding(18, 8, 12, 10);
        detailsSummaryBox.TabStop = false;
        detailsPanel.Controls.Add(detailsHeadingLabel, 0, 0);
        detailsPanel.Controls.Add(detailsNameLabel, 0, 1);
        detailsPanel.Controls.Add(detailsRoleLabel, 0, 2);
        detailsPanel.Controls.Add(detailsIdLabel, 0, 3);
        detailsPanel.Controls.Add(detailsTelephoneLabel, 0, 4);
        detailsPanel.Controls.Add(detailsEmailLabel, 0, 5);
        detailsPanel.Controls.Add(detailsSummaryBox, 0, 6);
        contentLayout.Controls.Add(peoplePanel, 0, 0);
        contentLayout.Controls.Add(detailsPanel, 1, 0);

        statusPanel.Dock = DockStyle.Fill;
        statusPanel.BackColor = FestivalTheme.Canvas;
        statusPanel.ForeColor = FestivalTheme.Muted;
        statusPanel.ColumnCount = 2;
        statusPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        statusPanel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        statusPanel.RowCount = 1;
        statusPanel.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statusLabel.Text = "Ready";
        statusLabel.Dock = DockStyle.Fill;
        statusLabel.TextAlign = ContentAlignment.MiddleLeft;
        recordCountLabel.Text = "0 records shown";
        recordCountLabel.Dock = DockStyle.Fill;
        recordCountLabel.TextAlign = ContentAlignment.MiddleRight;
        statusPanel.Controls.Add(statusLabel, 0, 0);
        statusPanel.Controls.Add(recordCountLabel, 1, 0);

        rootLayout.Controls.Add(headerPanel, 0, 0);
        rootLayout.Controls.Add(summaryLayout, 0, 1);
        rootLayout.Controls.Add(controlsPanel, 0, 2);
        rootLayout.Controls.Add(contentHost, 0, 3);
        rootLayout.Controls.Add(statusPanel, 0, 4);

        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1260, 730);
        Controls.Add(outerPanel);
        Font = new Font("Segoe UI", 9F);
        MinimumSize = new Size(940, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Festival Management System";

        ResumeLayout(false);
    }

    private static Panel CreateSummaryCard(string title, Color accent, out Label countLabel)
    {
        var card = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Margin = new Padding(0, 0, 10, 0) };
        var stripe = new Panel { Dock = DockStyle.Left, Width = 5, BackColor = accent };
        var titleLabel = new Label
        {
            Text = title,
            AutoSize = true,
            Location = new Point(17, 8),
            Font = new Font("Segoe UI", 8F, FontStyle.Bold),
            ForeColor = FestivalTheme.Muted
        };
        countLabel = new Label
        {
            Text = "0",
            AutoSize = true,
            Location = new Point(17, 27),
            Font = new Font("Segoe UI", 17F, FontStyle.Bold),
            ForeColor = FestivalTheme.Ink
        };
        card.Controls.Add(stripe);
        card.Controls.Add(titleLabel);
        card.Controls.Add(countLabel);
        return card;
    }

    private static Label CreateToolbarLabel(string text) => new()
    {
        Text = text,
        Dock = DockStyle.Fill,
        Font = new Font("Segoe UI", 8F, FontStyle.Bold),
        ForeColor = FestivalTheme.Muted,
        Margin = new Padding(0)
    };

    private static void ConfigureDetailsLabel(Label label, string text, float size, FontStyle style, Color colour)
    {
        label.Text = text;
        label.Dock = DockStyle.Fill;
        label.Padding = new Padding(18, 8, 12, 0);
        label.Font = new Font("Segoe UI", size, style);
        label.ForeColor = colour;
        label.AutoEllipsis = false;
    }
}
