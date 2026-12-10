using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// السما: تدرج لوني (Vertex Colors) بيتغير مع الوقت والطقس، نجوم، شمس وقمر بيتحركوا.
/// </summary>
public class Sky
{
    // ألوان أعلى وأسفل السما عند: ليل، شروق، ضهر، غروب، ليل
    private readonly float[] keyTimes = { 0f, 0.25f, 0.5f, 0.75f, 1f };
    private readonly Vector3[] topColors =
    {
        new Vector3(0.02f, 0.02f, 0.10f), new Vector3(0.30f, 0.35f, 0.65f), new Vector3(0.25f, 0.55f, 0.95f),
        new Vector3(0.30f, 0.25f, 0.55f), new Vector3(0.02f, 0.02f, 0.10f)
    };
    private readonly Vector3[] bottomColors =
    {
        new Vector3(0.05f, 0.05f, 0.20f), new Vector3(1.00f, 0.65f, 0.35f), new Vector3(0.65f, 0.85f, 1.00f),
        new Vector3(1.00f, 0.45f, 0.25f), new Vector3(0.05f, 0.05f, 0.20f)
    };

    private readonly Vector2[] stars = new Vector2[90];
    private readonly float[] starPhase = new float[90];

    public Sky()
    {
        var rnd = new Random(7);
        for (int i = 0; i < stars.Length; i++)
        {
            stars[i] = new Vector2(rnd.Next(0, 800), rnd.Next(230, 600));
            starPhase[i] = (float)rnd.NextDouble() * 6.28f;
        }
    }

    public Vector3 Top(SceneState s) => Grey(Evaluate(topColors, s.Time), s);
    public Vector3 Bottom(SceneState s) => Grey(Evaluate(bottomColors, s.Time), s);

    // الغيم والمطر بيخلوا السما رمادية
    private Vector3 Grey(Vector3 c, SceneState s)
    {
        float dark = Math.Max(s.CloudCover * 0.6f, s.Rain * 0.8f);
        Vector3 grey = new Vector3(0.52f, 0.55f, 0.60f) * (1f - 0.8f * s.Night);
        return Gfx.Mix(c, grey, dark);
    }

    public void DrawBackground(SceneState s)
    {
        Gfx.Rect(0, 0, 800, 600, Bottom(s), Top(s));
    }

    // نجوم + شمس + قمر
    public void DrawCelestial(SceneState s)
    {
        // النجوم (GL_POINTS) بتظهر بالليل وبتلمع
        float starA = s.Night * (1f - s.CloudCover);
        if (starA > 0.02f)
        {
            GL.PointSize(2f);
            GL.Begin(PrimitiveType.Points);
            for (int i = 0; i < stars.Length; i++)
            {
                float tw = 0.6f + 0.4f * MathF.Sin(s.Anim * 2f + starPhase[i]);
                Gfx.Color(Gfx.V(1f, 1f, 1f), starA * tw);
                GL.Vertex2(stars[i].X, stars[i].Y);
            }
            GL.End();
        }

        // الشمس: هالة + قرص، ولونها بيحمر عند الأفق
        float sunA = 1f - 0.55f * s.CloudCover;
        float horizon = 1f - Gfx.Clamp01(s.SunElevation * 3f);
        Vector3 sunEdge = Gfx.Mix(Gfx.V(1f, 0.75f, 0.15f), Gfx.V(1f, 0.35f, 0.08f), horizon);
        Gfx.Circle(s.SunX, s.SunY, 95f, Gfx.V(1f, 0.9f, 0.5f), sunEdge, 0.40f * sunA, 0f);
        Gfx.Circle(s.SunX, s.SunY, 38f, Gfx.V(1f, 1f, 0.8f), sunEdge, sunA, sunA);

        // القمر: هالة + قرص + فوهات
        float moonA = (0.25f + 0.75f * s.Night) * (1f - 0.6f * s.CloudCover);
        Gfx.Circle(s.MoonX, s.MoonY, 70f, Gfx.V(0.85f, 0.9f, 1f), Gfx.V(0.85f, 0.9f, 1f), 0.25f * moonA, 0f);
        Gfx.Circle(s.MoonX, s.MoonY, 26f, Gfx.V(1f, 1f, 0.95f), Gfx.V(0.78f, 0.80f, 0.88f), moonA, moonA);
        Vector3 crater = Gfx.V(0.70f, 0.72f, 0.80f);
        Gfx.Circle(s.MoonX - 8f, s.MoonY + 6f, 5f, crater, crater, 0.5f * moonA, 0.5f * moonA, 16);
        Gfx.Circle(s.MoonX + 9f, s.MoonY - 5f, 4f, crater, crater, 0.5f * moonA, 0.5f * moonA, 16);
    }

    // بيختار اللون بين أقرب وقتين (Interpolation)
    private Vector3 Evaluate(Vector3[] colors, float t)
    {
        for (int i = 0; i < keyTimes.Length - 1; i++)
        {
            if (t >= keyTimes[i] && t <= keyTimes[i + 1])
            {
                float f = (t - keyTimes[i]) / (keyTimes[i + 1] - keyTimes[i]);
                return Vector3.Lerp(colors[i], colors[i + 1], f);
            }
        }
        return colors[0];
    }
}
