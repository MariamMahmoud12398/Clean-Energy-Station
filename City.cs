using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// المدينة (الميزة الثانية من ابتكارنا): شبابيك بتنور حسب الطاقة المتاحة.
/// لو الإنتاج قل، الشبابيك بتطفي واحدة واحدة.
/// </summary>
public class City
{
    private struct Win { public float X, Y, Thr; }

    private readonly List<Win> wins = new List<Win>();

    // x ، العرض ، الارتفاع
    private readonly float[,] bld =
    {
        { 440, 24, 70 }, { 466, 20, 105 }, { 488, 26, 82 },
        { 516, 22, 130 }, { 540, 26, 92 }, { 568, 20, 64 }
    };
    private readonly Vector3[] tones =
    {
        new Vector3(0.52f, 0.55f, 0.65f), new Vector3(0.62f, 0.60f, 0.70f), new Vector3(0.48f, 0.52f, 0.60f),
        new Vector3(0.58f, 0.62f, 0.72f), new Vector3(0.50f, 0.50f, 0.62f), new Vector3(0.60f, 0.58f, 0.66f)
    };

    private const float BaseY = 148f;

    public City()
    {
        var rnd = new Random(11);
        for (int b = 0; b < bld.GetLength(0); b++)
        {
            int cols = (int)((bld[b, 1] - 4f) / 8f);
            int rows = (int)((bld[b, 2] - 8f) / 14f);
            for (int r = 0; r < rows; r++)
                for (int c = 0; c < cols; c++)
                    wins.Add(new Win
                    {
                        X = bld[b, 0] + 4f + c * 8f,
                        Y = BaseY + 8f + r * 14f,
                        Thr = (float)rnd.NextDouble()
                    });
        }
    }

    public void Draw(SceneState s)
    {
        float L = s.Light;

        for (int b = 0; b < bld.GetLength(0); b++)
        {
            float x = bld[b, 0], w = bld[b, 1], h = bld[b, 2];
            Gfx.Rect(x, BaseY, w, h, tones[b] * 0.70f * L, tones[b] * L);
            Gfx.Box(x - 1f, BaseY + h, w + 2f, 3f, tones[b] * 0.45f * L);   // سطح المبنى
        }

        // الشبابيك: منورة لو ترتيبها أقل من نسبة الطاقة
        Vector3 warm = Gfx.V(1f, 0.88f, 0.45f);
        Vector3 off = Gfx.V(0.20f, 0.26f, 0.38f) * L;
        foreach (var w in wins)
        {
            if (w.Thr < s.LitRatio)
            {
                if (s.Night > 0.15f)
                    Gfx.Box(w.X - 1.5f, w.Y - 1.5f, 8f, 11f, warm, 0.25f * s.Night);   // توهج
                Gfx.Box(w.X, w.Y, 5f, 8f, warm * (0.8f + 0.2f * L));
            }
            else
            {
                Gfx.Box(w.X, w.Y, 5f, 8f, off);
            }
        }

        // هوائي بضوء أحمر بيرمش
        float ax = 527f, ay = BaseY + 130f + 3f;
        Gfx.Line(ax, ay, ax, ay + 18f, Gfx.V(0.3f, 0.3f, 0.35f) * L, 2f);
        float blink = 0.5f + 0.5f * MathF.Sin(s.Anim * 4f);
        Gfx.Circle(ax, ay + 19f, 3f, Gfx.V(1f, 0.3f, 0.3f), Gfx.V(1f, 0.1f, 0.1f), blink, blink, 12);
    }
}
