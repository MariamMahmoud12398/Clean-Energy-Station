using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// سحابة: أشكال بيضاوية (Ellipses) بتتحرك بسرعة مختلفة لكل سحابة.
/// عدد السحاب الظاهر وغمقانه بيتحكم فيه الطقس.
/// </summary>
public class Cloud
{
    private float x, y;
    private readonly float speed, scale, threshold;

    public Cloud(Random r)
    {
        x = r.Next(-100, 900);
        y = r.Next(370, 570);
        speed = 6f + (float)r.NextDouble() * 18f;
        scale = 0.7f + (float)r.NextDouble() * 0.8f;
        threshold = (float)r.NextDouble();
    }

    public void Update(float dt, SceneState s)
    {
        x += speed * (0.6f + s.Wind * 0.25f) * dt;   // الرياح بتسرّع السحاب
        if (x > 950f) x = -150f;
    }

    public void Draw(SceneState s)
    {
        float vis = Gfx.Clamp01((s.CloudCover + 0.3f - threshold) * 4f);
        if (vis < 0.02f) return;

        float dark = Math.Max(s.CloudCover, s.Rain);
        float light = 1f - 0.7f * s.Night;
        Vector3 col = Gfx.Mix(Gfx.V(1f, 1f, 1f), Gfx.V(0.45f, 0.47f, 0.52f), dark * 0.85f) * light;
        Vector3 edge = col * 0.85f;

        GL.PushMatrix();
        GL.Translate(x, y, 0f);
        GL.Scale(scale, scale, 1f);                 // Scaling
        Gfx.Ellipse(0, 0, 46, 18, col, edge, 0.95f * vis, 0.60f * vis);
        Gfx.Ellipse(-34, -4, 30, 13, col, edge, 0.95f * vis, 0.60f * vis);
        Gfx.Ellipse(36, -3, 32, 14, col, edge, 0.95f * vis, 0.60f * vis);
        Gfx.Ellipse(6, 11, 28, 16, col, edge, 0.95f * vis, 0.60f * vis);
        GL.PopMatrix();
    }
}
