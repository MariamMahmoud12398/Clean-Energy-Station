using OpenTK.Graphics.OpenGL;

/// <summary>
/// الكاميرا: زووم وتحريك للمشهد (Bonus: Camera Movement & Zoom).
/// المشهد بإحداثيات 800x600.
/// </summary>
public class Camera
{
    public float Zoom = 1f;
    public float CenterX = 400f, CenterY = 300f;
    public int PxW = 800, PxH = 600;

    public float Width => 800f / Zoom;
    public float Height => 600f / Zoom;
    public float Left => CenterX - Width / 2f;
    public float Bottom => CenterY - Height / 2f;

    public void Reset() { Zoom = 1f; CenterX = 400f; CenterY = 300f; }

    public void Clamp()
    {
        Zoom = Math.Clamp(Zoom, 1f, 4f);
        CenterX = Math.Clamp(CenterX, Width / 2f, 800f - Width / 2f);
        CenterY = Math.Clamp(CenterY, Height / 2f, 600f - Height / 2f);
    }

    // زووم ناحية مكان الماوس
    public void ZoomAt(int mx, int my, float factor)
    {
        float fx = mx / (float)PxW, fy = (PxH - my) / (float)PxH;
        float wx = Left + fx * Width, wy = Bottom + fy * Height;
        Zoom = Math.Clamp(Zoom * factor, 1f, 4f);
        CenterX = wx - (fx - 0.5f) * Width;
        CenterY = wy - (fy - 0.5f) * Height;
        Clamp();
    }

    public void Pan(int dxPx, int dyPx)
    {
        CenterX -= dxPx * Width / PxW;
        CenterY += dyPx * Height / PxH;
        Clamp();
    }

    // بيظبط Projection حسب الزووم
    public void Apply()
    {
        GL.MatrixMode(MatrixMode.Projection);
        GL.LoadIdentity();
        GL.Ortho(Left, Left + Width, Bottom, Bottom + Height, -1, 1);
        GL.MatrixMode(MatrixMode.Modelview);
        GL.LoadIdentity();
    }
}
