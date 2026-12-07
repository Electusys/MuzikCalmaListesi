using System.Drawing.Drawing2D;

namespace MuzikCalmaListesi;

internal sealed class CustomSlider : Control
{
    private double maximum = 100, value;
    private bool hovered;
    private int thumbAlpha;
    private readonly System.Windows.Forms.Timer fade = new() { Interval = 16 };
    private bool Highlight => Enabled && (hovered || Capture || Focused && ShowFocusCues);
    internal event EventHandler? Edited;
    internal double Value => value;

    internal CustomSlider()
    {
        DoubleBuffered = ResizeRedraw = TabStop = true;
        SetStyle(ControlStyles.Selectable, true);
        Cursor = Cursors.Hand;
        AccessibleRole = AccessibleRole.Slider;
        fade.Tick += (_, _) =>
        {
            int target = Highlight ? 255 : 0;
            thumbAlpha += Math.Clamp(target - thumbAlpha, -40, 40);
            Invalidate();
            if (thumbAlpha == target) fade.Stop();
        };
    }

    internal void Display(double position, double limit)
    {
        var bounded = Math.Clamp(position, 0, limit);
        if (maximum == limit && value == bounded) return;
        maximum = limit;
        value = bounded;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) fade.Dispose();
        base.Dispose(disposing);
    }

    private float Inset => LogicalToDeviceUnits(8);

    private void Edit(double position)
    {
        Display(position, maximum);
        Edited?.Invoke(this, EventArgs.Empty);
    }

    private void EditAt(int x) => Edit(maximum * (x - Inset) / Math.Max(1, Width - 2 * Inset));

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (e.Button != MouseButtons.Left) return;
        Focus();
        Capture = true;
        EditAt(e.X);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (Capture && e.Button == MouseButtons.Left) EditAt(e.X);
    }

    protected override void OnMouseUp(MouseEventArgs e)
    {
        if (Capture && e.Button == MouseButtons.Left) EditAt(e.X);
        base.OnMouseUp(e);
        Capture = false;
        Invalidate();
    }

    protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); hovered = true; fade.Start(); }
    protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); hovered = false; fade.Start(); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); fade.Start(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); fade.Start(); }

    protected override bool IsInputKey(Keys keyData) =>
        (keyData & Keys.KeyCode) is Keys.Left or Keys.Right or Keys.Home or Keys.End || base.IsInputKey(keyData);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        switch (e.KeyCode)
        {
            case Keys.Left: Edit(value - 1); break;
            case Keys.Right: Edit(value + 1); break;
            case Keys.Home: Edit(0); break;
            case Keys.End: Edit(maximum); break;
            default: return;
        }
        e.Handled = true;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        RoundedDrawing.Prepare(g);
        float y = Height / 2f, left = Inset, right = Width - Inset;
        if (right <= left) return;
        float x = left + (right - left) * (float)(maximum > 0 ? value / maximum : 0);
        using var rail = new Pen(Color.FromArgb(77, 77, 77), LogicalToDeviceUnits(4))
            { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.DrawLine(rail, left, y, right, y);
        bool highlight = Highlight;
        rail.Color = highlight ? Color.FromArgb(30, 215, 96) : Color.FromArgb(29, 185, 84);
        if (x > left) g.DrawLine(rail, left, y, x, y);
        if (Enabled && thumbAlpha > 0)
        {
            float radius = LogicalToDeviceUnits(6);
            using var thumb = new SolidBrush(Color.FromArgb(thumbAlpha, Color.White));
            g.FillEllipse(thumb, x - radius, y - radius, radius * 2, radius * 2);
        }
    }
}

internal sealed class PlayerSymbol : Control
{
    private readonly bool wave;
    internal PlayerSymbol(bool wave)
    {
        this.wave = wave;
        DoubleBuffered = true;
        TabStop = false;
        Size = new Size(28, 28);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var g = e.Graphics;
        RoundedDrawing.Prepare(g);
        float scale = Math.Min(Width, Height) / 28f;
        g.TranslateTransform((Width - 28 * scale) / 2, (Height - 28 * scale) / 2);
        g.ScaleTransform(scale, scale);
        using var path = new GraphicsPath();
        if (wave)
        {
            using var stroke = new Pen(Color.FromArgb(29,185,84), 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            int[] heights = { 7, 15, 23, 12, 6 };
            for (int i = 0; i < heights.Length; i++)
            {
                path.StartFigure();
                path.AddLine(4 + 5 * i, 14 - heights[i] / 2f, 4 + 5 * i, 14 + heights[i] / 2f);
            }
            g.DrawPath(stroke, path);
        }
        else
        {
            path.AddPolygon(new Point[] { new(3,11), new(8,11), new(15,5), new(15,23), new(8,17), new(3,17) });
            using var fill = new SolidBrush(ForeColor);
            g.FillPath(fill, path);
            using var stroke = new Pen(ForeColor, 2);
            g.DrawArc(stroke, 12, 8, 9, 12, -55, 110);
            g.DrawArc(stroke, 10, 4, 16, 20, -50, 100);
        }
    }
}

