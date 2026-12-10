using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// لوحة المعلومات (الميزة التانية من ابتكارنا): شرايط الطاقة (شمس/رياح/مية/إجمالي)
/// مقابل استهلاك المدينة، وساعة، وأيقونة الطقس. الأرقام مرسومة بـ 7-segment
/// من مستطيلات OpenGL، من غير أي مكتبات خارجية.
/// </summary>
public class Dashboard
{
    private static readonly string[] Seg =
    {
        "abcdef", "bc", "abdeg", "abcdg", "bcfg", "acdfg", "acdefg", "abc", "abcdefg", "abcdfg"
    };

    private readonly Vector3 ink = new Vector3(0.90f, 1f, 0.95f);

    public void Draw(SceneState s, EnergySystem e, Weather w)
    {
        DrawEnergyPanel(s, e);
        DrawClockPanel(s, w);
    }

    // ---------------- لوحة الطاقة ----------------
    private void DrawEnergyPanel(SceneState s, EnergySystem e)
    {
        Gfx.Box(8, 436, 238, 156, Gfx.V(0.04f, 0.06f, 0.10f), 0.65f);
        Border(8, 436, 238, 156);

        // شمس
        DrawSunIcon(28, 568, s.Anim, 6f);
        Bar(50, 561, 120, 14, e.Solar / EnergySystem.MaxSolar, Gfx.V(1f, 0.80f, 0.10f), Gfx.V(1f, 0.45f, 0.05f));
        DrawNumber((int)e.Solar, 182, 559, 3);

        // رياح
        DrawWindIcon(28, 538, s.Anim * 200f);
        Bar(50, 531, 120, 14, e.Wind / EnergySystem.MaxWind, Gfx.V(0.5f, 0.9f, 1f), Gfx.V(0.2f, 0.6f, 0.95f));
        DrawNumber((int)e.Wind, 182, 529, 3);

        // مية
        DrawDropIcon(28, 508);
        Bar(50, 501, 120, 14, e.Hydro / EnergySystem.MaxHydro, Gfx.V(0.3f, 0.7f, 1f), Gfx.V(0.1f, 0.3f, 0.9f));
        DrawNumber((int)e.Hydro, 182, 499, 3);

        // الإجمالي مقابل الاستهلاك
        float maxTotal = EnergySystem.MaxSolar + EnergySystem.MaxWind + EnergySystem.MaxHydro;
        GL.LineWidth(3f);
        GL.Begin(PrimitiveType.LineStrip);
        Gfx.Color(Gfx.V(1f, 0.9f, 0.2f)); GL.Vertex2(32, 474);
        Gfx.Color(Gfx.V(1f, 0.9f, 0.2f)); GL.Vertex2(24, 466);
        Gfx.Color(Gfx.V(1f, 0.9f, 0.2f)); GL.Vertex2(31, 466);
        Gfx.Color(Gfx.V(1f, 0.9f, 0.2f)); GL.Vertex2(23, 456);
        GL.End();

        Vector3 good = Gfx.Mix(Gfx.V(0.95f, 0.25f, 0.2f), Gfx.V(0.2f, 0.9f, 0.4f), e.Ratio);
        Bar(50, 461, 120, 14, e.Total / maxTotal, good * 0.7f, good);
        float mx = 50f + 120f * Math.Clamp(e.Demand / maxTotal, 0f, 1f);
        Gfx.Line(mx, 457, mx, 479, Gfx.V(1f, 1f, 1f), 2f);        // علامة الاستهلاك
        DrawNumber((int)e.Total, 182, 459, 3);
    }

    // ---------------- الساعة والطقس ----------------
    private void DrawClockPanel(SceneState s, Weather w)
    {
        Gfx.Box(630, 546, 160, 46, Gfx.V(0.04f, 0.06f, 0.10f), 0.65f);
        Border(630, 546, 160, 46);

        DrawWeatherIcon(658, 569, w.Type, s.Anim);

        float hf = s.Time * 24f;
        int hour = (int)hf % 24;
        int min = (int)((hf - (int)hf) * 60f) % 60;

        DrawDigit(hour / 10, 688, 560, 11, 18, ink);
        DrawDigit(hour % 10, 702, 560, 11, 18, ink);
        if (MathF.Sin(s.Anim * 3f) > -0.3f)       // النقطتين بيرمشوا
        {
            Gfx.Box(717, 565, 3, 3, ink);
            Gfx.Box(717, 573, 3, 3, ink);
        }
        DrawDigit(min / 10, 726, 560, 11, 18, ink);
        DrawDigit(min % 10, 740, 560, 11, 18, ink);
    }

    // ---------------- عناصر مشتركة ----------------
    private void Bar(float x, float y, float w, float h, float frac, Vector3 left, Vector3 right)
    {
        Gfx.Box(x, y, w, h, Gfx.V(0.10f, 0.12f, 0.16f), 0.9f);
        float fw = w * Math.Clamp(frac, 0f, 1f);
        if (fw > 0.5f) Gfx.RectH(x, y, fw, h, left, right);
        Border(x, y, w, h);
    }

    private void Border(float x, float y, float w, float h)
    {
        GL.LineWidth(1.5f);
        GL.Begin(PrimitiveType.LineLoop);
        Gfx.Color(Gfx.V(1f, 1f, 1f), 0.45f); GL.Vertex2(x, y);
        Gfx.Color(Gfx.V(1f, 1f, 1f), 0.45f); GL.Vertex2(x + w, y);
        Gfx.Color(Gfx.V(1f, 1f, 1f), 0.45f); GL.Vertex2(x + w, y + h);
        Gfx.Color(Gfx.V(1f, 1f, 1f), 0.45f); GL.Vertex2(x, y + h);
        GL.End();
    }

    private void DrawNumber(int value, float x, float y, int digits)
    {
        value = Math.Clamp(value, 0, (int)MathF.Pow(10, digits) - 1);
        string str = value.ToString().PadLeft(digits);
        for (int i = 0; i < digits; i++)
            if (str[i] != ' ') DrawDigit(str[i] - '0', x + i * 14f, y, 10f, 16f, ink);
    }

    // رقم واحد بـ 7 مستطيلات
    private void DrawDigit(int d, float x, float y, float w, float h, Vector3 col)
    {
        float t = 2.2f;
        string seg = Seg[d];
        if (seg.Contains('a')) Gfx.Box(x + t, y + h - t, w - 2 * t, t, col);
        if (seg.Contains('d')) Gfx.Box(x + t, y, w - 2 * t, t, col);
        if (seg.Contains('g')) Gfx.Box(x + t, y + h / 2 - t / 2, w - 2 * t, t, col);
        if (seg.Contains('f')) Gfx.Box(x, y + h / 2, t, h / 2, col);
        if (seg.Contains('b')) Gfx.Box(x + w - t, y + h / 2, t, h / 2, col);
        if (seg.Contains('e')) Gfx.Box(x, y, t, h / 2, col);
        if (seg.Contains('c')) Gfx.Box(x + w - t, y, t, h / 2, col);
    }

    // ---------------- أيقونات ----------------
    private void DrawSunIcon(float cx, float cy, float anim, float r)
    {
        for (int i = 0; i < 8; i++)
        {
            float a = anim * 0.6f + i * MathF.PI / 4f;
            Gfx.Line(cx + MathF.Cos(a) * (r + 2f), cy + MathF.Sin(a) * (r + 2f),
                     cx + MathF.Cos(a) * (r + 5f), cy + MathF.Sin(a) * (r + 5f), Gfx.V(1f, 0.85f, 0.2f), 2f);
        }
        Gfx.Circle(cx, cy, r, Gfx.V(1f, 0.95f, 0.5f), Gfx.V(1f, 0.6f, 0.1f), 1f, 1f, 20);
    }

    private void DrawWindIcon(float cx, float cy, float angle)
    {
        GL.PushMatrix();
        GL.Translate(cx, cy, 0f);
        GL.Rotate(angle, 0f, 0f, 1f);
        for (int i = 0; i < 3; i++)
        {
            GL.PushMatrix();
            GL.Rotate(i * 120f, 0f, 0f, 1f);
            Gfx.Line(0, 0, 0, 9, Gfx.V(0.8f, 0.95f, 1f), 2.5f);
            GL.PopMatrix();
        }
        Gfx.Circle(0, 0, 2.2f, Gfx.V(1f, 1f, 1f), Gfx.V(0.6f, 0.7f, 0.8f), 1f, 1f, 10);
        GL.PopMatrix();
    }

    private void DrawDropIcon(float cx, float cy)
    {
        Vector3 c = Gfx.V(0.3f, 0.7f, 1f);
        Gfx.Tri(cx - 5f, cy - 2f, cx + 5f, cy - 2f, cx, cy + 9f, c, c, Gfx.V(0.6f, 0.9f, 1f));
        Gfx.Circle(cx, cy - 3f, 5.2f, Gfx.V(0.6f, 0.9f, 1f), c, 1f, 1f, 16);
    }

    private void DrawWeatherIcon(float cx, float cy, WeatherType type, float anim)
    {
        Vector3 cloud = Gfx.V(0.85f, 0.88f, 0.95f);
        switch (type)
        {
            case WeatherType.Clear:
                DrawSunIcon(cx, cy, anim, 8f);
                break;
            case WeatherType.Cloudy:
                Gfx.Ellipse(cx - 5, cy - 2, 11, 7, cloud, cloud * 0.8f, 1f, 1f, 18);
                Gfx.Ellipse(cx + 6, cy + 2, 9, 7, cloud, cloud * 0.8f, 1f, 1f, 18);
                break;
            case WeatherType.Windy:
                for (int i = 0; i < 3; i++)
                {
                    float y = cy + 8f - i * 8f;
                    float off = MathF.Sin(anim * 3f + i) * 3f;
                    Gfx.Line(cx - 12f + off, y, cx + 10f + off - i * 3f, y, Gfx.V(0.85f, 0.95f, 1f), 2f);
                }
                break;
            case WeatherType.Rainy:
                Gfx.Ellipse(cx - 5, cy + 4, 11, 6, cloud * 0.75f, cloud * 0.6f, 1f, 1f, 18);
                Gfx.Ellipse(cx + 6, cy + 7, 9, 6, cloud * 0.75f, cloud * 0.6f, 1f, 1f, 18);
                for (int i = 0; i < 3; i++)
                {
                    float f = (anim * 1.5f + i * 0.33f) % 1f;
                    float x = cx - 8f + i * 8f;
                    Gfx.Line(x, cy - 2f - f * 8f, x - 1.5f, cy - 7f - f * 8f, Gfx.V(0.5f, 0.75f, 1f), 2f, 1f - f);
                }
                break;
        }
    }
}
