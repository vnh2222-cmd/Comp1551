using System.Runtime.CompilerServices;

namespace FestivalManagement.WinForms.Styling;

/// <summary>
/// Applies the two palettes to the application’s forms and shared controls.
/// </summary>
internal static class FestivalTheme
{
    public static readonly Color Blue = Color.FromArgb(163, 189, 249);   // #A3BDF9
    public static readonly Color Sky = Color.FromArgb(195, 227, 252);    // #C3E3FC
    public static readonly Color Mint = Color.FromArgb(231, 254, 220);   // #E7FEDC
    public static readonly Color Pink = Color.FromArgb(236, 202, 223);   // #ECCADF
    public static readonly Color Ink = Color.FromArgb(35, 47, 64);
    public static readonly Color Muted = Color.FromArgb(91, 103, 120);
    public static readonly Color Canvas = Color.FromArgb(247, 249, 252);
    public static readonly Color Line = Color.FromArgb(223, 229, 238);
    public static readonly Color SoftSelection = Color.FromArgb(226, 240, 255);

    private static readonly Color DarkCanvas = Color.FromArgb(17, 24, 39);
    private static readonly Color DarkSurface = Color.FromArgb(29, 42, 60);
    private static readonly Color DarkLine = Color.FromArgb(58, 74, 98);
    private static readonly Color DarkSelection = Color.FromArgb(53, 79, 124);
    private static readonly Color DarkInk = Color.FromArgb(237, 243, 252);
    private static readonly Color DarkMuted = Color.FromArgb(171, 188, 209);

    // Keep the original designer colours so the Light palette always restores exactly.
    private static readonly ConditionalWeakTable<Control, ControlColors> OriginalColors = new();

    internal static ThemeMode Current { get; private set; }

    internal static Color DisabledFill => Current == ThemeMode.Dark ? DarkCanvas : Canvas;
    internal static Color DisabledText => Current == ThemeMode.Dark ? DarkMuted : Muted;

    internal static void SetMode(ThemeMode mode)
    {
        Current = mode;
        // Native Windows controls can follow the app theme on supported versions of Windows.
        System.Windows.Forms.Application.SetColorMode(mode == ThemeMode.Dark ? SystemColorMode.Dark : SystemColorMode.Classic);
    }

    /// <summary>Refreshes the existing controls without recreating the form or losing input.</summary>
    internal static void Apply(Form form)
    {
        var controls = EnumerateControls(form).Select(control => (Control: control, Original:
            OriginalColors.GetValue(control, static item => new ControlColors(item.BackColor, item.ForeColor)))).ToArray();

        form.SuspendLayout();
        try
        {
            var dark = Current == ThemeMode.Dark;
            foreach (var (control, original) in controls)
            {
                if (control is DataGridView grid)
                {
                    ApplyGridPalette(grid, dark);
                    continue;
                }

                control.BackColor = dark ? DarkBackground(control, original.Background) : original.Background;
                control.ForeColor = dark ? (original.Foreground == Muted ? DarkMuted : DarkInk) : original.Foreground;

                if (control is Button button)
                {
                    button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(button.BackColor, 0.2F);
                    button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(button.BackColor, 0.05F);
                }
                if (control is ComboBox { DrawMode: DrawMode.Normal } comboBox)
                {
                    // The native dropdown can leave its selected text area white after a live switch.
                    comboBox.DrawMode = DrawMode.OwnerDrawFixed;
                    comboBox.DrawItem += DrawComboBoxItem;
                }
            }
        }
        finally
        {
            form.ResumeLayout(performLayout: true);
            form.Invalidate(invalidateChildren: true);
        }
    }

    private static IEnumerable<Control> EnumerateControls(Control root)
    {
        yield return root;
        foreach (Control child in root.Controls)
        {
            foreach (var descendant in EnumerateControls(child))
            {
                yield return descendant;
            }
        }
    }

    private static Color DarkBackground(Control control, Color light)
    {
        // The narrow stripes can use vivid colours because they carry no text.
        var stripe = control is Panel { Dock: DockStyle.Left };
        if (light == Blue) return stripe ? Color.FromArgb(129, 169, 255) : Color.FromArgb(54, 81, 131);
        if (light == Sky) return stripe ? Color.FromArgb(112, 189, 230) : Color.FromArgb(36, 72, 92);
        if (light == Mint) return stripe ? Color.FromArgb(118, 211, 174) : Color.FromArgb(38, 79, 71);
        if (light == Pink) return stripe ? Color.FromArgb(229, 151, 187) : Color.FromArgb(96, 57, 79);
        if (light == Canvas || control is Form) return DarkCanvas;
        return light == Color.Transparent ? Color.Transparent : DarkSurface;
    }

    private sealed record ControlColors(Color Background, Color Foreground);

    private static void DrawComboBoxItem(object? sender, DrawItemEventArgs e)
    {
        var comboBox = (ComboBox)sender!;
        var editing = e.State.HasFlag(DrawItemState.ComboBoxEdit);
        var selected = e.State.HasFlag(DrawItemState.Selected) && !editing;
        var background = selected
            ? Current == ThemeMode.Dark ? DarkSelection : SoftSelection
            : comboBox.BackColor;
        using var brush = new SolidBrush(background);
        e.Graphics.FillRectangle(brush, e.Bounds);

        if (e.Index >= 0 && e.Index < comboBox.Items.Count)
        {
            var text = comboBox.GetItemText(comboBox.Items[e.Index]);
            var bounds = Rectangle.Inflate(e.Bounds, -3, 0);
            TextRenderer.DrawText(e.Graphics, text, comboBox.Font, bounds,
                comboBox.Enabled ? comboBox.ForeColor : DisabledText,
                TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
        e.DrawFocusRectangle();
    }


    /// <summary>Gives every command the same height, type scale and pointer feedback.</summary>
    public static void StyleButton(Button button, Color background, int width)
    {
        button.AutoSize = false;
        button.Width = width;
        button.Height = 36;
        button.BackColor = background;
        button.ForeColor = Ink;
        button.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.FlatAppearance.MouseOverBackColor = ControlPaint.Light(background, 0.25F);
        button.FlatAppearance.MouseDownBackColor = ControlPaint.Dark(background, 0.05F);
        button.UseVisualStyleBackColor = false;
        button.Cursor = Cursors.Hand;
        button.Margin = new Padding(0, 0, 10, 0);
    }

    /// <summary>Applies one clear table treatment to every participant row.</summary>
    public static void StylePeopleGrid(DataGridView grid)
    {
        grid.BorderStyle = BorderStyle.None;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.EnableHeadersVisualStyles = false;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeight = 40;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.RowTemplate.Height = 40;
        grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        grid.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
        grid.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
        ApplyGridPalette(grid, Current == ThemeMode.Dark);
    }

    private static void ApplyGridPalette(DataGridView grid, bool dark)
    {
        var surface = dark ? DarkSurface : Color.White;
        var canvas = dark ? DarkCanvas : Canvas;
        var ink = dark ? DarkInk : Ink;
        var selection = dark ? DarkSelection : SoftSelection;
        grid.BackgroundColor = surface;
        grid.GridColor = dark ? DarkLine : Line;
        ApplyCellColors(grid.ColumnHeadersDefaultCellStyle, canvas, ink, canvas);
        ApplyCellColors(grid.DefaultCellStyle, surface, ink, selection);
        ApplyCellColors(grid.AlternatingRowsDefaultCellStyle, canvas, ink, selection);
    }

    private static void ApplyCellColors(DataGridViewCellStyle style, Color background, Color text, Color selection)
    {
        style.BackColor = background;
        style.ForeColor = text;
        style.SelectionBackColor = selection;
        style.SelectionForeColor = text;
    }
}
