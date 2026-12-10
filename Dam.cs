using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// السد: خزان مية على منحدر صخري، وجدار خرسانة، والمية بتعدي فوق الحافة
/// وبتنزل شلال على البحيرة. قوة الشلال بتزيد مع الطاقة المائية (والمطر).
/// </summary>
public class Dam
{
    // مسار المية: من الخزان ← فوق حافة السد ← شلال للبحيرة
    private const int N = 70;
    private readonly float[] px = new float[N + 1];
    private readonly float[] py = new float[N + 1];
    private readonly float[] pw = new float[N + 1];
    private readonly float[] nx = new float[N + 1];
    private readonly float[] ny = new float[N + 1];

    private const float CrestY = 224f;        // مستوى المية فوق الحافة
    private const float CrestStartX = 742f;   // بداية المسار (من الخزان)
    private const float LipX = 702f;          // مكان ما المية بتسيب السد
    private const float Drift = 16f;          // بُعد الشلال عن الجدار
    private const float EndY = 93f;           // مكان الوقوع على البحيرة
    private const float CrestFrac = 0.14f;

    public void Draw(SceneState s, float hydro)
    {
        float L = s.Light;
        float flow = Gfx.Clamp01(hydro / EnergySystem.MaxHydro);

        // صخر تحت الخزان (بيوصل لسطح البحيرة)
        Gfx.Rect(734, 90, 66, 116, Gfx.V(0.22f, 0.22f, 0.23f) * L, Gfx.V(0.42f, 0.40f, 0.38f) * L);
        Gfx.Tri(740, 120, 790, 120, 765, 170, Gfx.V(0.5f, 0.48f, 0.45f) * L, Gfx.V(0.5f, 0.48f, 0.45f) * L, Gfx.V(0.38f, 0.36f, 0.34f) * L, 0.5f);

        // الخزان
        Gfx.Rect(734, 205, 66, 21, Gfx.V(0.06f, 0.30f, 0.52f) * L, Gfx.V(0.20f, 0.58f, 0.82f) * L, 0.97f);
        GL.LineWidth(2f);
        GL.Begin(PrimitiveType.LineStrip);
        for (float x = 734f; x <= 800f; x += 4f)
        {
            Gfx.Color(Gfx.V(0.80f, 0.95f, 1f) * L, 0.85f);
            GL.Vertex2(x, 226f + MathF.Sin(x * 0.25f + s.Anim * 3f) * 1.2f);
        }
        GL.End();

        // جدار السد (Quads بتدرج لوني)
        GL.Begin(PrimitiveType.Quads);
        Gfx.Color(Gfx.V(0.52f, 0.54f, 0.54f) * L); GL.Vertex2(688f, 90f); GL.Vertex2(746f, 90f);
        Gfx.Color(Gfx.V(0.74f, 0.75f, 0.72f) * L); GL.Vertex2(734.2f, 220f); GL.Vertex2(701.8f, 220f);
        GL.End();

        // ضل على الجنب اليمين
        GL.Begin(PrimitiveType.Quads);
        Gfx.Color(Gfx.V(0.34f, 0.37f, 0.37f) * L);
        GL.Vertex2(738f, 90f); GL.Vertex2(746f, 90f); GL.Vertex2(734.2f, 220f); GL.Vertex2(728.2f, 220f);
        GL.End();

        // فواصل الخرسانة
        GL.LineWidth(1.2f);
        GL.Begin(PrimitiveType.Lines);
        for (int y = 120; y < 220; y += 30)
        {
            float lx = 688f + 14f * (y - 90f) / 132f;
            float rx = 746f - 12f * (y - 90f) / 132f;
            Gfx.Color(Gfx.V(0.42f, 0.44f, 0.43f) * L);
            GL.Vertex2(lx, y); GL.Vertex2(rx, y);
        }
        GL.End();

        // أثر البلل على وش السد تحت الشلال
        GL.Begin(PrimitiveType.TriangleStrip);
        for (int j = 0; j <= 12; j++)
        {
            float y = 220f - j * (125f / 12f);
            float fx = 688f + 14f * (y - 90f) / 132f;
            float a = 0.32f * (1f - j / 12f);
            Gfx.Color(Gfx.V(0.04f, 0.20f, 0.30f), a); GL.Vertex2(fx, y);
            Gfx.Color(Gfx.V(0.04f, 0.20f, 0.30f), a); GL.Vertex2(fx + 11f, y);
        }
        GL.End();

        // قمة السد
        GL.Begin(PrimitiveType.Quads);
        Gfx.Color(Gfx.V(0.30f, 0.33f, 0.34f) * L);
        GL.Vertex2(697f, 218f); GL.Vertex2(739f, 218f); GL.Vertex2(740f, 222f); GL.Vertex2(696f, 222f);
        GL.End();

        // المية والشلال
        BuildPath(s.Anim, flow);
        DrawWater(s, flow);
        DrawFoam(s, flow);
    }

    // مسار أفقي فوق الحافة وبعدين قوس وينزل (ناحية الشمال)
    private void BuildPath(float t, float flow)
    {
        float k = 0.65f + 0.35f * flow;       // كل ما التدفق يزيد المية تتخن
        float height = CrestY - EndY;

        for (int i = 0; i <= N; i++)
        {
            float s = i / (float)N;
            if (s < CrestFrac)
            {
                float u = s / CrestFrac;
                px[i] = CrestStartX + (LipX - CrestStartX) * u;
                py[i] = CrestY + MathF.Sin(u * MathF.PI);
                pw[i] = (2.8f + 0.6f * u) * k;
            }
            else
            {
                float q = (s - CrestFrac) / (1f - CrestFrac);
                px[i] = LipX - Drift * MathF.Sqrt(q) + MathF.Sin(q * 6f - t * 2.5f) * 0.8f * q;
                py[i] = CrestY - q * height;
                pw[i] = (3.4f + 4.4f * q) * k;
            }
        }

        for (int i = 0; i <= N; i++)
        {
            int a = Math.Max(i - 1, 0), b = Math.Min(i + 1, N);
            float tx = px[b] - px[a], ty = py[b] - py[a];
            float len = MathF.Sqrt(tx * tx + ty * ty);
            if (len < 0.0001f) len = 1f;
            nx[i] = -ty / len;
            ny[i] = tx / len;
        }
    }

    private static float Mix(float a, float b, float t) => a + (b - a) * Math.Clamp(t, 0f, 1f);

    private void DrawWater(SceneState s, float flow)
    {
        float L = 0.55f + 0.45f * s.Light;

        // جسم المية: أفتح فوق، أزرق عميق في النص، أبيض عند الرغوة
        GL.Begin(PrimitiveType.TriangleStrip);
        for (int i = 0; i <= N; i++)
        {
            float t = i / (float)N;
            float deep = Math.Clamp(t / 0.45f, 0f, 1f);
            float foam = Math.Clamp((t - 0.82f) / 0.18f, 0f, 1f);
            float r = Mix(Mix(0.35f, 0.07f, deep), 0.65f, foam) * L;
            float g = Mix(Mix(0.76f, 0.50f, deep), 0.88f, foam) * L;
            float b = Mix(Mix(0.89f, 0.72f, deep), 0.96f, foam) * L;

            Gfx.Color(Gfx.V(r * 0.78f, g * 0.82f, b * 0.90f), 0.94f);
            GL.Vertex2(px[i] + nx[i] * pw[i], py[i] + ny[i] * pw[i]);
            Gfx.Color(Gfx.V(MathF.Min(r * 1.12f, 1f), MathF.Min(g * 1.10f, 1f), MathF.Min(b * 1.05f, 1f)), 0.94f);
            GL.Vertex2(px[i] - nx[i] * pw[i], py[i] - ny[i] * pw[i]);
        }
        GL.End();

        // لمعة رفيعة
        GL.Begin(PrimitiveType.TriangleStrip);
        for (int i = 0; i <= N; i++)
        {
            float t = i / (float)N;
            float fade = Math.Clamp((t - 0.08f) / 0.10f, 0f, 1f);
            float c = -pw[i] * 0.25f, w = pw[i] * 0.28f;
            Gfx.Color(Gfx.V(0.85f, 0.97f, 1f), 0.70f * fade);
            GL.Vertex2(px[i] + nx[i] * (c - w), py[i] + ny[i] * (c - w));
            Gfx.Color(Gfx.V(0.85f, 0.97f, 1f), 0.70f * fade);
            GL.Vertex2(px[i] + nx[i] * (c + w), py[i] + ny[i] * (c + w));
        }
        GL.End();

        // خطوط بيضا بتجري على المسار بسرعات مختلفة
        GL.LineWidth(1.5f);
        GL.Begin(PrimitiveType.Lines);
        for (int i = 0; i < 10; i++)
        {
            float speed = (0.5f + (i % 3) * 0.17f) * (0.6f + 0.6f * flow);
            float s0 = CrestFrac + ((s.Anim * speed + i * 0.137f) % 1f) * (1f - CrestFrac - 0.10f);
            int k = Math.Clamp((int)(s0 * N), 0, N - 4);
            int k2 = k + 3;
            float off = ((i % 5) - 2) * 0.30f;
            Gfx.Color(Gfx.V(1f, 1f, 1f), 0.80f * (1f - 0.4f * s0));
            GL.Vertex2(px[k] + nx[k] * off * pw[k], py[k] + ny[k] * off * pw[k]);
            Gfx.Color(Gfx.V(1f, 1f, 1f), 0.80f * (1f - 0.4f * s0));
            GL.Vertex2(px[k2] + nx[k2] * off * pw[k2], py[k2] + ny[k2] * off * pw[k2]);
        }
        GL.End();

        // خط أبيض رفيع على الحافتين
        GL.LineWidth(1.2f);
        for (int side = -1; side <= 1; side += 2)
        {
            GL.Begin(PrimitiveType.LineStrip);
            for (int i = 0; i <= N; i++)
            {
                Gfx.Color(Gfx.V(1f, 1f, 1f), 0.40f);
                GL.Vertex2(px[i] + side * nx[i] * pw[i], py[i] + side * ny[i] * pw[i]);
            }
            GL.End();
        }
    }

    // رغوة وضباب وموجات عند وقوع الشلال
    private void DrawFoam(SceneState s, float flow)
    {
        float bx = px[N];
        float by = EndY + 1f;
        float k = 0.5f + 0.5f * flow;

        for (int i = 0; i < 9; i++)
        {
            float ph = s.Anim * 3f + i * 1.3f;
            float x = bx + (i - 4) * 3.6f + MathF.Sin(ph) * 1.5f;
            float y = by + MathF.Abs(MathF.Sin(ph * 0.9f)) * 3.5f;
            float r = 3f + (i % 3) * 0.9f + 1.2f * MathF.Sin(ph);
            SoftDisc(x, y, r, r * 0.75f, 0.9f * k);
        }
        for (int i = 0; i < 6; i++)
        {
            float u = (s.Anim * 0.3f + i / 6f) % 1f;
            float mx = bx + MathF.Sin(i * 2.1f + s.Anim * 0.8f) * 10f;
            float my = by + 3f + u * 30f;
            SoftDisc(mx, my, 6f + u * 9f, 5f + u * 6f, 0.30f * (1f - u) * k);
        }

        GL.LineWidth(1.2f);
        for (int i = 0; i < 3; i++)
        {
            float u = (s.Anim * 0.45f + i / 3f) % 1f;
            float rx = 10f + u * 42f;
            GL.Begin(PrimitiveType.LineLoop);
            for (int j = 0; j < 28; j++)
            {
                float a = j / 28f * MathF.Tau;
                Gfx.Color(Gfx.V(1f, 1f, 1f), 0.6f * (1f - u) * k);
                GL.Vertex2(bx + MathF.Cos(a) * rx, Terrain.Shore - 4f + MathF.Sin(a) * rx * 0.2f);
            }
            GL.End();
        }
    }

    private void SoftDisc(float cx, float cy, float rx, float ry, float alpha)
        => Gfx.Ellipse(cx, cy, rx, ry, Gfx.V(1f, 1f, 1f), Gfx.V(0.85f, 0.96f, 1f), alpha, 0f, 20);
}
