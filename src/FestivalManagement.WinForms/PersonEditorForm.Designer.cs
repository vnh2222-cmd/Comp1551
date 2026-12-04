#nullable enable
using FestivalManagement.WinForms.Styling;

namespace FestivalManagement.WinForms;

partial class PersonEditorForm
{
    private System.ComponentModel.IContainer? components = null;
    private TableLayoutPanel rootLayout = null!;
    private Panel editorHeaderPanel = null!;
    private Panel editorHeaderAccent = null!;
    private Label editorTitleLabel = null!;
    private Label editorSubtitleLabel = null!;
    private FlowLayoutPanel editorFlowPanel = null!;
    private GroupBox commonGroupBox = null!;
    private TableLayoutPanel commonLayout = null!;
    private ComboBox roleComboBox = null!;
    private TextBox nameTextBox = null!;
    private TextBox telephoneTextBox = null!;
    private TextBox emailTextBox = null!;
    private GroupBox performerGroupBox = null!;
    private TableLayoutPanel performerLayout = null!;
    private NumericUpDown feeNumericUpDown = null!;
    private CheckedListBox genreCheckedListBox = null!;
    private GroupBox crewGroupBox = null!;
    private TableLayoutPanel crewLayout = null!;
    private NumericUpDown hourlyRateNumericUpDown = null!;
    private ComboBox employmentTypeComboBox = null!;
    private NumericUpDown weeklyHoursNumericUpDown = null!;
    private GroupBox vendorGroupBox = null!;
    private TableLayoutPanel vendorLayout = null!;
    private TextBox businessNameTextBox = null!;
    private CheckedListBox categoryCheckedListBox = null!;
    private FlowLayoutPanel actionPanel = null!;
    private Button saveButton = null!;
    private Button cancelButton = null!;
    private ErrorProvider errorProvider = null!;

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
        rootLayout = new TableLayoutPanel();
        editorHeaderPanel = new Panel();
        editorHeaderAccent = new Panel();
        editorTitleLabel = new Label();
        editorSubtitleLabel = new Label();
        editorFlowPanel = new FlowLayoutPanel();
        commonGroupBox = new GroupBox();
        commonLayout = new TableLayoutPanel();
        roleComboBox = new ComboBox();
        nameTextBox = new TextBox();
        telephoneTextBox = new TextBox();
        emailTextBox = new TextBox();
        performerGroupBox = new GroupBox();
        performerLayout = new TableLayoutPanel();
        feeNumericUpDown = new NumericUpDown();
        genreCheckedListBox = new CheckedListBox();
        crewGroupBox = new GroupBox();
        crewLayout = new TableLayoutPanel();
        hourlyRateNumericUpDown = new NumericUpDown();
        employmentTypeComboBox = new ComboBox();
        weeklyHoursNumericUpDown = new NumericUpDown();
        vendorGroupBox = new GroupBox();
        vendorLayout = new TableLayoutPanel();
        businessNameTextBox = new TextBox();
        categoryCheckedListBox = new CheckedListBox();
        actionPanel = new FlowLayoutPanel();
        saveButton = new RoundedButton();
        cancelButton = new RoundedButton();
        errorProvider = new ErrorProvider(components);

        SuspendLayout();

        rootLayout.Dock = DockStyle.Fill;
        rootLayout.BackColor = FestivalTheme.Canvas;
        rootLayout.Padding = new Padding(18, 16, 18, 16);
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 76F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 66F));

        editorHeaderPanel.Dock = DockStyle.Fill;
        editorHeaderPanel.BackColor = Color.White;
        editorHeaderPanel.Margin = new Padding(0, 0, 0, 10);
        editorHeaderAccent.Dock = DockStyle.Left;
        editorHeaderAccent.Width = 6;
        editorHeaderAccent.BackColor = FestivalTheme.Blue;
        editorTitleLabel.AutoSize = true;
        editorTitleLabel.Location = new Point(22, 7);
        editorTitleLabel.Text = "Add person";
        editorTitleLabel.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
        editorTitleLabel.ForeColor = FestivalTheme.Ink;
        editorSubtitleLabel.AutoSize = true;
        editorSubtitleLabel.Location = new Point(24, 37);
        editorSubtitleLabel.Text = "Choose a role and enter the required information";
        editorSubtitleLabel.Font = new Font("Segoe UI", 9.5F);
        editorSubtitleLabel.ForeColor = FestivalTheme.Muted;
        editorHeaderPanel.Controls.Add(editorHeaderAccent);
        editorHeaderPanel.Controls.Add(editorTitleLabel);
        editorHeaderPanel.Controls.Add(editorSubtitleLabel);

        editorFlowPanel.AutoScroll = true;
        editorFlowPanel.Dock = DockStyle.Fill;
        editorFlowPanel.BackColor = FestivalTheme.Canvas;
        editorFlowPanel.FlowDirection = FlowDirection.TopDown;
        editorFlowPanel.Padding = new Padding(2, 2, 2, 6);
        editorFlowPanel.WrapContents = false;

        ConfigureGroup(commonGroupBox, "Person details", 575, 205);
        ConfigureTable(commonLayout, 4);
        AddLabelAndControl(commonLayout, 0, "Role", roleComboBox);
        AddLabelAndControl(commonLayout, 1, "Name", nameTextBox);
        AddLabelAndControl(commonLayout, 2, "Telephone", telephoneTextBox);
        AddLabelAndControl(commonLayout, 3, "Email", emailTextBox);
        roleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        commonGroupBox.Controls.Add(commonLayout);

        ConfigureGroup(performerGroupBox, "Performer information", 575, 205);
        ConfigureTable(performerLayout, 2);
        feeNumericUpDown.DecimalPlaces = 2;
        feeNumericUpDown.Maximum = 1000000;
        feeNumericUpDown.ThousandsSeparator = true;
        AddLabelAndControl(performerLayout, 0, "Fee", feeNumericUpDown);
        genreCheckedListBox.CheckOnClick = true;
        genreCheckedListBox.Dock = DockStyle.Fill;
        AddLabelAndControl(performerLayout, 1, "Select exactly 2 genres", genreCheckedListBox);
        performerLayout.RowStyles[1] = new RowStyle(SizeType.Percent, 100F);
        performerGroupBox.Controls.Add(performerLayout);

        ConfigureGroup(crewGroupBox, "Crew information", 575, 170);
        ConfigureTable(crewLayout, 3);
        hourlyRateNumericUpDown.DecimalPlaces = 2;
        hourlyRateNumericUpDown.Maximum = 10000;
        hourlyRateNumericUpDown.ThousandsSeparator = true;
        employmentTypeComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        weeklyHoursNumericUpDown.Minimum = 1;
        weeklyHoursNumericUpDown.Maximum = 40;
        AddLabelAndControl(crewLayout, 0, "Hourly rate", hourlyRateNumericUpDown);
        AddLabelAndControl(crewLayout, 1, "Employment type", employmentTypeComboBox);
        AddLabelAndControl(crewLayout, 2, "Weekly hours", weeklyHoursNumericUpDown);
        crewGroupBox.Controls.Add(crewLayout);

        ConfigureGroup(vendorGroupBox, "Vendor information", 575, 205);
        ConfigureTable(vendorLayout, 2);
        AddLabelAndControl(vendorLayout, 0, "Business name", businessNameTextBox);
        categoryCheckedListBox.CheckOnClick = true;
        categoryCheckedListBox.Dock = DockStyle.Fill;
        AddLabelAndControl(vendorLayout, 1, "Select exactly 3 categories", categoryCheckedListBox);
        vendorLayout.RowStyles[1] = new RowStyle(SizeType.Percent, 100F);
        vendorGroupBox.Controls.Add(vendorLayout);

        actionPanel.Dock = DockStyle.Fill;
        actionPanel.BackColor = Color.White;
        actionPanel.FlowDirection = FlowDirection.RightToLeft;
        actionPanel.Margin = new Padding(0, 10, 0, 0);
        actionPanel.Padding = new Padding(12, 12, 12, 8);
        saveButton.Text = "Save";
        FestivalTheme.StyleButton(saveButton, FestivalTheme.Blue, 118);
        cancelButton.Text = "Cancel";
        FestivalTheme.StyleButton(cancelButton, FestivalTheme.Sky, 118);
        cancelButton.DialogResult = DialogResult.Cancel;
        actionPanel.Controls.Add(saveButton);
        actionPanel.Controls.Add(cancelButton);

        editorFlowPanel.Controls.Add(commonGroupBox);
        editorFlowPanel.Controls.Add(performerGroupBox);
        editorFlowPanel.Controls.Add(crewGroupBox);
        editorFlowPanel.Controls.Add(vendorGroupBox);
        rootLayout.Controls.Add(editorHeaderPanel, 0, 0);
        rootLayout.Controls.Add(editorFlowPanel, 0, 1);
        rootLayout.Controls.Add(actionPanel, 0, 2);

        errorProvider.BlinkStyle = ErrorBlinkStyle.NeverBlink;
        errorProvider.ContainerControl = this;

        AcceptButton = saveButton;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        CancelButton = cancelButton;
        ClientSize = new Size(650, 700);
        Controls.Add(rootLayout);
        Font = new Font("Segoe UI", 9F);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        Name = "PersonEditorForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Add Person";

        ResumeLayout(false);
    }

    private static void ConfigureGroup(GroupBox groupBox, string text, int width, int height)
    {
        groupBox.Text = text;
        groupBox.Width = width;
        groupBox.Height = height;
        groupBox.Margin = new Padding(0, 0, 0, 10);
        groupBox.Padding = new Padding(14);
        groupBox.BackColor = Color.White;
        groupBox.ForeColor = FestivalTheme.Ink;
        groupBox.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
    }

    private static void ConfigureTable(TableLayoutPanel table, int rows)
    {
        table.ColumnCount = 2;
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 155F));
        table.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        table.Dock = DockStyle.Fill;
        table.Font = new Font("Segoe UI", 9.5F);
        table.ForeColor = FestivalTheme.Ink;
        table.RowCount = rows;
        for (var row = 0; row < rows; row++)
        {
            table.RowStyles.Add(new RowStyle(SizeType.Absolute, 39F));
        }
    }

    private static void AddLabelAndControl(TableLayoutPanel table, int row, string labelText, Control control)
    {
        var label = new Label
        {
            AutoSize = true,
            Anchor = AnchorStyles.Left,
            ForeColor = FestivalTheme.Muted,
            Text = labelText
        };

        // Styling stays in the View; validation and save decisions remain in the controller.
        control.BackColor = Color.White;
        control.ForeColor = FestivalTheme.Ink;
        control.Font = new Font("Segoe UI", 9.5F);
        if (control is TextBox textBox) textBox.BorderStyle = BorderStyle.FixedSingle;
        if (control is NumericUpDown numeric) numeric.BorderStyle = BorderStyle.FixedSingle;
        if (control is ComboBox comboBox) comboBox.FlatStyle = FlatStyle.Flat;
        if (control is CheckedListBox checkedListBox) checkedListBox.BorderStyle = BorderStyle.FixedSingle;
        control.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        control.Margin = new Padding(3, 5, 3, 5);
        table.Controls.Add(label, 0, row);
        table.Controls.Add(control, 1, row);
    }
}
