using System.Drawing.Drawing2D;

namespace FestivalManagement.WinForms.Styling;

/// <summary>
/// A small presentation-only button: rounded corners and gentle hover feedback.
/// It keeps the normal Button events and keyboard behaviour used by the Forms.
/// </summary>
public sealed class RoundedButton : Button
{
    private bool _isHovered;

    public RoundedButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                 ControlStyles.OptimizedDoubleBuffer, true);
        TabStop = true;
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _isHovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _isHovered = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Parent?.BackColor ?? Color.White);

        var bounds = new Rectangle(0, 0, Width - 1, Height - 1);
        using var outline = CreateRoundedPath(bounds, 9);
        var fill = !Enabled
            ? FestivalTheme.DisabledFill
            : _isHovered ? ControlPaint.Light(BackColor, 0.2F) : BackColor;
        using var brush = new SolidBrush(fill);
        e.Graphics.FillPath(brush, outline);

        if (Focused && ShowFocusCues)
        {
            using var pen = new Pen(ForeColor, 1.2F);
            e.Graphics.DrawPath(pen, outline);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            ClientRectangle,
            Enabled ? ForeColor : FestivalTheme.DisabledText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
    }

    private static GraphicsPath CreateRoundedPath(Rectangle bounds, int radius)
    {
        var diameter = radius * 2;
        var path = new GraphicsPath();
        path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
        path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
        path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
        path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
        path.CloseFigure();
        return path;
    }
}
