using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// توربين رياح: برج + ريش بتدور (Rotation) بسرعة حسب الرياح، وبأحجام مختلفة (Scaling).
/// بالليل فيه ضوء أحمر بيرمش فوقه.
/// </summary>
public class Turbine
{
    private readonly float x, y, scale;
    private float angle;

    public Turbine(float x, float scale)
    {
        this.x = x;
        this.scale = scale;
        y = Terrain.Height(x) - 2f;
        angle = x * 3f;
    }

    public void Update(float dt, float wind)
    {
        angle = (angle + wind * 25f * dt) % 360f;
    }

    public void Draw(SceneState s)
    {
        float L = s.Light;

        GL.PushMatrix();
        GL.Translate(x, y, 0f);          // Translation
        GL.Scale(scale, scale, 1f);      // Scaling

        // البرج (Quads بتدرج لوني)
        GL.Begin(PrimitiveType.Quads);
        Gfx.Color(Gfx.V(0.70f, 0.72f, 0.76f) * L); GL.Vertex2(-4f, 0f); GL.Vertex2(4f, 0f);
        Gfx.Color(Gfx.V(0.95f, 0.96f, 0.98f) * L); GL.Vertex2(1.5f, 72f); GL.Vertex2(-1.5f, 72f);
        GL.End();

        // الريش (Triangles) بتلف حوالين المحور
        GL.PushMatrix();
        GL.Translate(0f, 72f, 0f);
        for (int i = 0; i < 3; i++)
        {
            GL.PushMatrix();
            GL.Rotate(angle + i * 120f, 0f, 0f, 1f);   // Rotation
            Gfx.Tri(-2.6f, 3f, 2.6f, 3f, 0f, 54f,
                    Gfx.V(0.88f, 0.89f, 0.92f) * L, Gfx.V(0.88f, 0.89f, 0.92f) * L, Gfx.V(1f, 1f, 1f) * L);
            GL.PopMatrix();
        }
        Gfx.Circle(0, 0, 4.5f, Gfx.V(0.55f, 0.58f, 0.64f) * L, Gfx.V(0.30f, 0.33f, 0.40f) * L, 1f, 1f, 20);

        // ضوء تحذير أحمر بالليل
        float blink = s.Night * (0.5f + 0.5f * MathF.Sin(s.Anim * 4f + x));
        if (blink > 0.05f)
        {
            Gfx.Circle(0, 7f, 6f, Gfx.V(1f, 0.2f, 0.2f), Gfx.V(1f, 0.1f, 0.1f), 0.5f * blink, 0f, 16);
            Gfx.Circle(0, 7f, 2f, Gfx.V(1f, 0.3f, 0.3f), Gfx.V(1f, 0.1f, 0.1f), blink, blink, 12);
        }
        GL.PopMatrix();

        GL.PopMatrix();
    }
}
