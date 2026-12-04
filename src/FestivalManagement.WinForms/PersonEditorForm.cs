using FestivalManagement.Application.DTOs;
using FestivalManagement.Domain.Enums;
using FestivalManagement.WinForms.Models;
using FestivalManagement.WinForms.Styling;
using FestivalManagement.WinForms.Views;

namespace FestivalManagement.WinForms;

/// <summary>
/// Collects common and role-specific values for creating or editing one person.
/// </summary>
public partial class PersonEditorForm : Form, IPersonEditorView
{
    public PersonEditorForm()
    {
        InitializeComponent();
        ConfigureSelections();
        FestivalTheme.Apply(this);

        // Role selection changes only presentation panels; validation remains in Domain.
        roleComboBox.SelectedIndexChanged += (_, _) =>
        {
            UpdateRolePanels();
            RoleChanged?.Invoke(this, EventArgs.Empty);
        };
        saveButton.Click += (_, _) => SaveRequested?.Invoke(this, EventArgs.Empty);
    }

    public event EventHandler? SaveRequested;
    public event EventHandler? RoleChanged;

    // These properties expose snapshots of control values without exposing controls themselves.
    public PersonRole SelectedRole =>
        roleComboBox.SelectedItem is SelectionItem<PersonRole> item
            ? item.Value
            : PersonRole.Performer;

    public string PersonName => nameTextBox.Text.Trim();
    public string Telephone => telephoneTextBox.Text.Trim();
    public string Email => emailTextBox.Text.Trim();
    public decimal Fee => feeNumericUpDown.Value;
    public decimal HourlyRate => hourlyRateNumericUpDown.Value;
    public int WeeklyHours => (int)weeklyHoursNumericUpDown.Value;
    public string BusinessName => businessNameTextBox.Text.Trim();

    public EmploymentType EmploymentType =>
        employmentTypeComboBox.SelectedItem is SelectionItem<EmploymentType> item
            ? item.Value
            : EmploymentType.FullTime;

    public IReadOnlyCollection<int> SelectedGenreIds => genreCheckedListBox.CheckedItems
        .OfType<LookupItemDto>()
        .Select(item => item.Id)
        .ToList();

    public IReadOnlyCollection<int> SelectedCategoryIds => categoryCheckedListBox.CheckedItems
        .OfType<LookupItemDto>()
        .Select(item => item.Id)
        .ToList();

    /// <summary>Copies authoritative lookup DTOs into the checked-list controls.</summary>
    public void SetLookupData(LookupDataDto lookupData)
    {
        genreCheckedListBox.Items.Clear();
        genreCheckedListBox.Items.AddRange(lookupData.Genres.Cast<object>().ToArray());

        categoryCheckedListBox.Items.Clear();
        categoryCheckedListBox.Items.AddRange(lookupData.Categories.Cast<object>().ToArray());
    }

    /// <summary>Populates common and subtype controls from one details DTO.</summary>
    public void LoadPerson(PersonDetailsDto person)
    {
        Text = $"Edit Person ID {person.PersonId}";
        editorTitleLabel.Text = "Edit person";
        editorSubtitleLabel.Text = $"Update Person ID {person.PersonId}";
        SelectComboValue(roleComboBox, person.Role);
        nameTextBox.Text = person.Name;
        telephoneTextBox.Text = person.Telephone;
        emailTextBox.Text = person.Email;

        if (person.Fee is decimal fee)
        {
            feeNumericUpDown.Value = fee;
        }

        if (person.HourlyRate is decimal hourlyRate)
        {
            hourlyRateNumericUpDown.Value = hourlyRate;
        }

        if (person.EmploymentType is { } employmentType)
        {
            SelectComboValue(employmentTypeComboBox, employmentType);
        }

        if (person.WeeklyHours is int weeklyHours)
        {
            weeklyHoursNumericUpDown.Value = weeklyHours;
        }

        businessNameTextBox.Text = person.BusinessName ?? string.Empty;
        SetCheckedItems(genreCheckedListBox, person.GenreIds);
        SetCheckedItems(categoryCheckedListBox, person.CategoryIds);
        UpdateRolePanels();
    }

    /// <summary>Locks subtype identity because normal editing cannot migrate tables.</summary>
    public void LockRoleSelection() => roleComboBox.Enabled = false;

    /// <summary>Displays validation beside Save and in an accessible modal message.</summary>
    public void ShowError(string message)
    {
        errorProvider.SetError(saveButton, message);
        MessageBox.Show(this, message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    /// <summary>Closes the modal dialog only after Application reports success.</summary>
    public void CloseWithSuccess()
    {
        errorProvider.Clear();
        DialogResult = DialogResult.OK;
        Close();
    }

    /// <summary>Disables all editable controls while asynchronous work is pending.</summary>
    public void SetBusy(bool isBusy)
    {
        UseWaitCursor = isBusy;
        saveButton.Enabled = !isBusy;
        cancelButton.Enabled = !isBusy;
        editorFlowPanel.Enabled = !isBusy;
    }

    /// <summary>Initialises typed role and employment options.</summary>
    private void ConfigureSelections()
    {
        roleComboBox.Items.AddRange(
        [
            new SelectionItem<PersonRole>("Performer", PersonRole.Performer),
            new SelectionItem<PersonRole>("Crew", PersonRole.Crew),
            new SelectionItem<PersonRole>("Vendor", PersonRole.Vendor)
        ]);
        roleComboBox.SelectedIndex = 0;

        employmentTypeComboBox.Items.AddRange(
        [
            new SelectionItem<EmploymentType>("Full time", EmploymentType.FullTime),
            new SelectionItem<EmploymentType>("Part time", EmploymentType.PartTime)
        ]);
        employmentTypeComboBox.SelectedIndex = 0;
        UpdateRolePanels();
    }

    /// <summary>Shows exactly one role-specific group without changing stored values.</summary>
    private void UpdateRolePanels()
    {
        performerGroupBox.Visible = SelectedRole == PersonRole.Performer;
        crewGroupBox.Visible = SelectedRole == PersonRole.Crew;
        vendorGroupBox.Visible = SelectedRole == PersonRole.Vendor;
    }

    /// <summary>Restores persisted many-to-many choices in a CheckedListBox.</summary>
    private static void SetCheckedItems(CheckedListBox listBox, IEnumerable<int> selectedIds)
    {
        var ids = selectedIds.ToHashSet();
        for (var index = 0; index < listBox.Items.Count; index++)
        {
            if (listBox.Items[index] is LookupItemDto item)
            {
                listBox.SetItemChecked(index, ids.Contains(item.Id));
            }
        }
    }

    /// <summary>Selects a typed enum value without comparing user-visible labels.</summary>
    private static void SelectComboValue<T>(ComboBox comboBox, T value)
        where T : struct, Enum
    {
        for (var index = 0; index < comboBox.Items.Count; index++)
        {
            if (comboBox.Items[index] is SelectionItem<T> item && EqualityComparer<T>.Default.Equals(item.Value, value))
            {
                comboBox.SelectedIndex = index;
                return;
            }
        }
    }
}
