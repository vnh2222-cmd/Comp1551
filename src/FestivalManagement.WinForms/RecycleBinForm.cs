using FestivalManagement.Application.DTOs;
using FestivalManagement.WinForms.Styling;

namespace FestivalManagement.WinForms;

/// <summary>Displays deleted records and returns the selected ID to the caller.</summary>
internal sealed class RecycleBinForm : Form
{
    private readonly DataGridView _grid;
    private readonly Button _restoreButton;

    public RecycleBinForm(IReadOnlyList<DeletedPersonDto> people)
    {
        SuspendLayout();
        Text = "Recycle Bin";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(810, 430);
        MinimumSize = new Size(700, 340);
        ShowInTaskbar = false;
        MinimizeBox = false;
        BackColor = FestivalTheme.Canvas;
        ForeColor = FestivalTheme.Ink;
        Font = new Font("Segoe UI", 9.5F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            Padding = new Padding(16),
            ColumnCount = 1,
            RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        var status = new Label
        {
            Dock = DockStyle.Fill,
            Text = people.Count == 0 ? "The Recycle Bin is empty." : $"Deleted records: {people.Count}",
            TextAlign = ContentAlignment.MiddleLeft
        };
        layout.Controls.Add(status, 0, 0);

        _grid = new DataGridView
        {
            Dock = DockStyle.Fill,
            AutoGenerateColumns = false,
            AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            ReadOnly = true,
            AllowUserToAddRows = false,
            AllowUserToDeleteRows = false,
            MultiSelect = false,
            RowHeadersVisible = false,
            SelectionMode = DataGridViewSelectionMode.FullRowSelect
        };
        FestivalTheme.StylePeopleGrid(_grid);
        _grid.Columns.AddRange(
        [
            Column(nameof(DeletedPersonDto.PersonId), "ID", 50),
            Column(nameof(DeletedPersonDto.Name), "Name", 160),
            Column(nameof(DeletedPersonDto.Role), "Role", 105),
            Column(nameof(DeletedPersonDto.Email), "Email", 200),
            new DataGridViewTextBoxColumn
            {
                DataPropertyName = nameof(DeletedPersonDto.DeletedAtUtc), HeaderText = "Deleted (UTC)",
                FillWeight = 150, MinimumWidth = 150,
                DefaultCellStyle = new DataGridViewCellStyle { Format = "yyyy-MM-dd HH:mm" }
            }
        ]);
        _grid.DataSource = people.ToList();
        layout.Controls.Add(_grid, 0, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill,
            FlowDirection = FlowDirection.RightToLeft,
            WrapContents = false,
            Padding = new Padding(0, 8, 0, 0)
        };
        var closeButton = new RoundedButton { Text = "Close", DialogResult = DialogResult.Cancel };
        FestivalTheme.StyleButton(closeButton, FestivalTheme.Sky, 94);
        _restoreButton = new RoundedButton { Text = "Restore", Enabled = false };
        FestivalTheme.StyleButton(_restoreButton, FestivalTheme.Mint, 104);
        _restoreButton.Click += (_, _) =>
        {
            if (_grid.SelectedRows.Count == 1 && _grid.SelectedRows[0].DataBoundItem is DeletedPersonDto record)
            {
                SelectedPersonId = record.PersonId;
                DialogResult = DialogResult.OK;
            }
        };
        buttons.Controls.AddRange([closeButton, _restoreButton]);
        layout.Controls.Add(buttons, 0, 2);
        Controls.Add(layout);
        CancelButton = closeButton;

        // Opening the dialog never selects a record on the user's behalf.
        Shown += (_, _) =>
        {
            _grid.CurrentCell = null;
            _grid.ClearSelection();
            _restoreButton.Enabled = false;
        };
        _grid.SelectionChanged += (_, _) => _restoreButton.Enabled = _grid.SelectedRows.Count == 1;
        FestivalTheme.Apply(this);
        ResumeLayout(performLayout: true);
    }

    public int? SelectedPersonId { get; private set; }

    private static DataGridViewTextBoxColumn Column(string property, string heading, int weight) => new()
    {
        DataPropertyName = property,
        HeaderText = heading,
        FillWeight = weight
    };
}
