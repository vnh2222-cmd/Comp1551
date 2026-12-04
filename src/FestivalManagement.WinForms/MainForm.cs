using System.ComponentModel;
using FestivalManagement.Application.DTOs;
using FestivalManagement.Application.Enums;
using FestivalManagement.Domain.Enums;
using FestivalManagement.WinForms.Configuration;
using FestivalManagement.WinForms.Models;
using FestivalManagement.WinForms.Styling;
using FestivalManagement.WinForms.Views;

namespace FestivalManagement.WinForms;

/// <summary>
/// Displays searchable festival participant data and raises user actions for MainController.
/// </summary>
public partial class MainForm : Form, IMainView
{
    private readonly ThemePreferences _themePreferences;
    private int _desiredContentHeight = 420;

    public MainForm() : this(ThemePreferences.ForCurrentUser()) { }

    internal MainForm(ThemePreferences themePreferences)
    {
        _themePreferences = themePreferences;
        FestivalTheme.SetMode(_themePreferences.Load());
        InitializeComponent();
        ConfigureSelections();
        ApplyTheme();
        themeToggleButton.Click += (_, _) => ToggleTheme();

        // The layout is view-only logic: cap its width and table height on large screens.
        outerPanel.Resize += (_, _) => UpdateDashboardLayout();
        contentHost.Resize += (_, _) => UpdateContentHeight();
        peopleGrid.SelectionChanged += (_, _) => UpdateSelectedDetails();
        UpdateDashboardLayout();
        UpdateSelectedDetails();

        // The form raises intent-only events. No service or repository is referenced here.
        Shown += (_, _) => ViewLoaded?.Invoke(this, EventArgs.Empty);
        addButton.Click += (_, _) => AddRequested?.Invoke(this, EventArgs.Empty);
        editButton.Click += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);
        deleteButton.Click += (_, _) => DeleteRequested?.Invoke(this, EventArgs.Empty);
        recycleBinButton.Click += (_, _) => RecycleBinRequested?.Invoke(this, EventArgs.Empty);
        refreshButton.Click += (_, _) => RefreshRequested?.Invoke(this, EventArgs.Empty);
        searchButton.Click += (_, _) => SearchRequested?.Invoke(this, EventArgs.Empty);
        reportButton.Click += (_, _) => ReportRequested?.Invoke(this, EventArgs.Empty);
        exportExcelButton.Click += (_, _) => ExportExcelRequested?.Invoke(this, EventArgs.Empty);
        roleFilterComboBox.SelectedIndexChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);
        sortComboBox.SelectedIndexChanged += (_, _) => FilterChanged?.Invoke(this, EventArgs.Empty);
        peopleGrid.CellDoubleClick += (_, _) => EditRequested?.Invoke(this, EventArgs.Empty);
        searchTextBox.KeyDown += OnSearchTextBoxKeyDown;
    }

    public event EventHandler? ViewLoaded;
    public event EventHandler? AddRequested;
    public event EventHandler? EditRequested;
    public event EventHandler? DeleteRequested;
    public event EventHandler? RecycleBinRequested;
    public event EventHandler? RefreshRequested;
    public event EventHandler? FilterChanged;
    public event EventHandler? SearchRequested;
    public event EventHandler? ReportRequested;
    public event EventHandler? ExportExcelRequested;

    /// <summary>Switches colours in the current window and saves the choice for next time.</summary>
    private void ToggleTheme()
    {
        var next = FestivalTheme.Current == ThemeMode.Dark ? ThemeMode.Light : ThemeMode.Dark;
        FestivalTheme.SetMode(next);
        ApplyTheme();
        if (!_themePreferences.TrySave(next))
        {
            statusLabel.Text = "Theme changed for this session";
        }
    }

    private void ApplyTheme()
    {
        FestivalTheme.Apply(this);
        var next = FestivalTheme.Current == ThemeMode.Dark ? "Light mode" : "Dark mode";
        themeToggleButton.Text = next;
        themeToggleButton.AccessibleName = $"Switch to {next}";
    }

    /// <summary>Gets the ID represented by the currently selected DTO row.</summary>
    public int? SelectedPersonId =>
        peopleGrid.SelectedRows.Count > 0 &&
        peopleGrid.SelectedRows[0].DataBoundItem is PersonSummaryDto person
            ? person.PersonId
            : null;

    /// <summary>Gets trimmed search input so whitespace does not reach Application.</summary>
    public string SearchText => searchTextBox.Text.Trim();

    /// <summary>Returns null for the All roles selection.</summary>
    public PersonRole? SelectedRoleFilter =>
        roleFilterComboBox.SelectedItem is SelectionItem<PersonRole?> item ? item.Value : null;

    /// <summary>Gets the chosen presentation ordering with a safe default.</summary>
    public PersonSortOption SelectedSortOption =>
        sortComboBox.SelectedItem is SelectionItem<PersonSortOption> item
            ? item.Value
            : PersonSortOption.NameAscending;

    /// <summary>Rebinds the grid and updates counts for the current search/filter result.</summary>
    public void ShowPeople(IReadOnlyList<PersonSummaryDto> people)
    {
        peopleGrid.DataSource = new BindingList<PersonSummaryDto>(people.ToList());
        peopleGrid.ClearSelection();
        peopleGrid.CurrentCell = null;

        shownCountLabel.Text = people.Count.ToString();
        performerCountLabel.Text = people.Count(person => person.Role == nameof(PersonRole.Performer)).ToString();
        crewCountLabel.Text = people.Count(person => person.Role == nameof(PersonRole.Crew)).ToString();
        vendorCountLabel.Text = people.Count(person => person.Role == nameof(PersonRole.Vendor)).ToString();
        recordCountLabel.Text = $"{people.Count} record{(people.Count == 1 ? string.Empty : "s")} shown";

        // Only visible records determine card height; longer lists scroll inside the grid.
        _desiredContentHeight = Math.Clamp(56 + 40 + people.Count * 40 + 24, 420, 560);
        UpdateContentHeight();
        UpdateSelectedDetails();
    }

    public void ShowError(string message) => MessageBox.Show(
        this,
        message,
        "Festival Management",
        MessageBoxButtons.OK,
        MessageBoxIcon.Warning);

    public void ShowSuccess(string message) => MessageBox.Show(
        this,
        message,
        "Festival Management",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);

    public bool ConfirmDelete(string message) => MessageBox.Show(
        this,
        message,
        "Move to Recycle Bin",
        MessageBoxButtons.YesNo,
        MessageBoxIcon.Warning,
        MessageBoxDefaultButton.Button2) == DialogResult.Yes;

    public int? ChoosePersonToRestore(IReadOnlyList<DeletedPersonDto> people)
    {
        using var dialog = new RecycleBinForm(people);
        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.SelectedPersonId : null;
    }

    /// <summary>Opens the report using the prepared data from ReportService.</summary>
    public void ShowCostReport(CostReportDto report)
    {
        using var dialog = new CostReportForm(report);
        dialog.ShowDialog(this);
    }

    /// <summary>Only the View interacts with the Windows file picker.</summary>
    public string? ChooseExcelExportPath()
    {
        using var dialog = new SaveFileDialog
        {
            Title = "Export visible people to Excel",
            Filter = "Excel Workbook (*.xlsx)|*.xlsx",
            DefaultExt = "xlsx",
            AddExtension = true,
            CheckPathExists = true,
            OverwritePrompt = true,
            FileName = $"festival-people-{DateTime.Now:yyyyMMdd-HHmm}.xlsx"
        };

        return dialog.ShowDialog(this) == DialogResult.OK ? dialog.FileName : null;
    }

    /// <summary>Prevents duplicate UI commands while a controller awaits work.</summary>
    public void SetBusy(bool isBusy)
    {
        UseWaitCursor = isBusy;
        controlsPanel.Enabled = !isBusy;
        actionPanel.Enabled = !isBusy;
        peopleGrid.Enabled = !isBusy;
        statusLabel.Text = isBusy ? "Working..." : "Ready";
    }

    /// <summary>Centres a readable dashboard width instead of stretching across a large monitor.</summary>
    private void UpdateDashboardLayout()
    {
        // SetBounds receives physical pixels; Designer sizes were scaled by WinForms for DPI.
        // Scale these runtime dimensions too, or the toolbar cells become narrower than buttons.
        var scale = DeviceDpi / 96F;
        var sideMargin = (int)Math.Round(24 * scale);
        var topMargin = (int)Math.Round(18 * scale);
        var bottomMargin = (int)Math.Round(12 * scale);
        var maxWidth = (int)Math.Round(1500 * scale);
        var width = Math.Min(maxWidth, Math.Max(0, outerPanel.ClientSize.Width - sideMargin * 2));
        var height = Math.Max(0, outerPanel.ClientSize.Height - topMargin - bottomMargin);
        rootLayout.SetBounds((outerPanel.ClientSize.Width - width) / 2, topMargin, width, height);
        UpdateContentHeight();
    }

    private void UpdateContentHeight()
    {
        var desiredPixels = (int)Math.Round(_desiredContentHeight * DeviceDpi / 96F);
        contentLayout.Height = Math.Min(desiredPixels, Math.Max(0, contentHost.ClientSize.Height));
    }

    /// <summary>Shows the full selected DTO without asking the controller to fetch it again.</summary>
    private void UpdateSelectedDetails()
    {
        var selected = peopleGrid.SelectedRows.Count > 0
            ? peopleGrid.SelectedRows[0].DataBoundItem as PersonSummaryDto
            : null;

        editButton.Enabled = selected is not null;
        deleteButton.Enabled = selected is not null;
        if (selected is null)
        {
            detailsNameLabel.Text = "Select a row";
            detailsRoleLabel.Text = "Details will appear here";
            detailsIdLabel.Text = string.Empty;
            detailsTelephoneLabel.Text = string.Empty;
            detailsEmailLabel.Text = string.Empty;
            detailsSummaryBox.Text = string.Empty;
            return;
        }

        detailsNameLabel.Text = selected.Name;
        detailsRoleLabel.Text = selected.Role.ToUpperInvariant();
        detailsIdLabel.Text = $"ID  {selected.PersonId}";
        detailsTelephoneLabel.Text = $"TELEPHONE\n{selected.Telephone}";
        detailsEmailLabel.Text = $"EMAIL\n{selected.Email}";
        detailsSummaryBox.Text = $"ROLE DETAILS\n{selected.RoleDetails}";
    }

    /// <summary>Builds typed combo-box options instead of relying on display strings.</summary>
    private void ConfigureSelections()
    {
        roleFilterComboBox.Items.AddRange(
        [
            new SelectionItem<PersonRole?>("All roles", null),
            new SelectionItem<PersonRole?>("Performers", PersonRole.Performer),
            new SelectionItem<PersonRole?>("Crew", PersonRole.Crew),
            new SelectionItem<PersonRole?>("Vendors", PersonRole.Vendor)
        ]);
        roleFilterComboBox.SelectedIndex = 0;

        sortComboBox.Items.AddRange(
        [
            new SelectionItem<PersonSortOption>("Name A-Z", PersonSortOption.NameAscending),
            new SelectionItem<PersonSortOption>("Name Z-A", PersonSortOption.NameDescending),
            new SelectionItem<PersonSortOption>("Role, then name", PersonSortOption.RoleThenName)
        ]);
        sortComboBox.SelectedIndex = 0;
    }

    /// <summary>Allows Enter in the search box without setting a default form button.</summary>
    private void OnSearchTextBoxKeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter)
        {
            return;
        }

        e.SuppressKeyPress = true;
        SearchRequested?.Invoke(this, EventArgs.Empty);
    }
}
