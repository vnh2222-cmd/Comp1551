using FestivalManagement.Application.DTOs;
using FestivalManagement.WinForms.Styling;

namespace FestivalManagement.WinForms;

/// <summary>Displays separate read-only tables for performer and crew costs.</summary>
internal sealed class CostReportForm : Form
{
    public CostReportForm(CostReportDto report)
    {
        SuspendLayout();
        Text = "Operational Cost Report";
        StartPosition = FormStartPosition.CenterParent;
        AutoScaleDimensions = new SizeF(96, 96);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(850, 500);
        MinimumSize = new Size(650, 360);
        ShowInTaskbar = false;
        MinimizeBox = false;
        BackColor = FestivalTheme.Canvas;
        ForeColor = FestivalTheme.Ink;
        Font = new Font("Segoe UI", 9.5F);

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill, Padding = new Padding(16), ColumnCount = 1, RowCount = 3
        };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));

        var summary = ReportLabel($"Combined estimate: {report.TotalCost:C2}\r\n" +
            "Performer fees plus one week of crew costs.", FestivalTheme.Sky);
        summary.Margin = new Padding(0, 0, 0, 8);
        layout.Controls.Add(summary, 0, 0);

        var tabs = new TabControl { Dock = DockStyle.Fill, Margin = new Padding(0) };
        tabs.TabPages.Add(CreateRoleTab($"Performers ({report.Performers.Count})", report.Performers,
            $"Total performer fees: {report.PerformerCost:C2}", FestivalTheme.Blue,
            Column(nameof(PerformerCostRow.PersonId), "ID", 45),
            Column(nameof(PerformerCostRow.Name), "Name", 235),
            Column(nameof(PerformerCostRow.Fee), "Fee", 115, "C2")));
        tabs.TabPages.Add(CreateRoleTab($"Crew ({report.Crew.Count})", report.Crew,
            $"Total weekly crew cost: {report.CrewCost:C2}", FestivalTheme.Mint,
            Column(nameof(CrewCostRow.PersonId), "ID", 45),
            Column(nameof(CrewCostRow.Name), "Name", 175),
            Column(nameof(CrewCostRow.HourlyRate), "Hourly rate", 95, "C2"),
            Column(nameof(CrewCostRow.WeeklyHours), "Hours per week", 105, "N0"),
            Column(nameof(CrewCostRow.WeeklyCost), "Weekly cost", 100, "C2")));
        layout.Controls.Add(tabs, 0, 1);

        var buttons = new FlowLayoutPanel
        {
            Dock = DockStyle.Fill, FlowDirection = FlowDirection.RightToLeft, Padding = new Padding(0, 8, 0, 0)
        };
        var close = new RoundedButton { Text = "Close", DialogResult = DialogResult.Cancel };
        FestivalTheme.StyleButton(close, FestivalTheme.Sky, 94);
        close.Margin = new Padding(0);
        buttons.Controls.Add(close);
        layout.Controls.Add(buttons, 0, 2);
        Controls.Add(layout);
        CancelButton = close;
        FestivalTheme.Apply(this);
        ResumeLayout(performLayout: true);
    }

    private static TabPage CreateRoleTab<TRow>(string title, IReadOnlyList<TRow> rows,
        string subtotal, Color accent, params DataGridViewColumn[] columns)
    {
        var tab = new TabPage(title) { BackColor = Color.White };
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 2 };
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
        var grid = new DataGridView
        {
            Dock = DockStyle.Fill, Margin = new Padding(0), AccessibleName = title,
            ReadOnly = true, AutoGenerateColumns = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            AllowUserToAddRows = false, AllowUserToDeleteRows = false, RowHeadersVisible = false
        };
        FestivalTheme.StylePeopleGrid(grid);
        grid.Columns.AddRange(columns);
        grid.DataSource = rows.ToList();
        layout.Controls.Add(grid, 0, 0);
        layout.Controls.Add(ReportLabel(subtotal, accent), 0, 1);
        tab.Controls.Add(layout);
        return tab;
    }

    private static Label ReportLabel(string text, Color color) => new()
    {
        Text = text, Dock = DockStyle.Fill, Margin = new Padding(0), Padding = new Padding(12, 0, 12, 0),
        TextAlign = ContentAlignment.MiddleLeft, BackColor = color, ForeColor = FestivalTheme.Ink
    };

    private static DataGridViewTextBoxColumn Column(string property, string heading, int width, string? format = null)
    {
        var column = new DataGridViewTextBoxColumn
        {
            DataPropertyName = property, HeaderText = heading, FillWeight = width,
            MinimumWidth = width == 45 ? 42 : 92, SortMode = DataGridViewColumnSortMode.NotSortable
        };
        if (format is not null)
        {
            column.DefaultCellStyle.Format = format;
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
        return column;
    }
}
