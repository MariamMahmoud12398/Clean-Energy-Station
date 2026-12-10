using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// نظام جسيمات للمطر (Particle System): قطرات بتنزل بسرعات مختلفة وبتميل مع الرياح.
/// عددها بيتحكم فيه شدة المطر.
/// </summary>
public class Rain
{
    private const int Max = 450;
    private readonly float[] x = new float[Max];
    private readonly float[] y = new float[Max];
    private readonly float[] v = new float[Max];
    private readonly Random rnd = new Random(5);

    public Rain()
    {
        for (int i = 0; i < Max; i++) Respawn(i, true);
    }

    private void Respawn(int i, bool anywhere)
    {
        x[i] = rnd.Next(-30, 830);
        y[i] = anywhere ? rnd.Next(100, 620) : 600 + rnd.Next(0, 80);
        v[i] = 420f + rnd.Next(0, 200);
    }

    public void Update(float dt, SceneState s)
    {
        int n = (int)(Max * s.Rain);
        for (int i = 0; i < n; i++)
        {
            y[i] -= v[i] * dt;
            x[i] -= s.Wind * 14f * dt;
            if (x[i] < -30f) x[i] += 860f;
            if (y[i] < Terrain.Height(Math.Clamp(x[i], 0f, 800f))) Respawn(i, false);
        }
    }

    public void Draw(SceneState s)
    {
        int n = (int)(Max * s.Rain);
        if (n <= 0) return;

        GL.LineWidth(1.2f);
        GL.Begin(PrimitiveType.Lines);
        for (int i = 0; i < n; i++)
        {
            float slant = s.Wind * 14f / v[i] * 12f;
            Gfx.Color(Gfx.V(0.70f, 0.80f, 1f), 0.50f);
            GL.Vertex2(x[i], y[i]);
            Gfx.Color(Gfx.V(0.70f, 0.80f, 1f), 0.50f);
            GL.Vertex2(x[i] + slant, y[i] + 12f);
        }
        GL.End();
    }
}
