using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// أعمدة وأسلاك كهرباء بين مصادر الطاقة والمدينة. نقط ضوء بتجري في السلك
/// وسرعتها بتزيد مع كمية الطاقة المنتجة.
/// </summary>
public class PowerLine
{
    private readonly float[] poles = { 280f, 420f, 600f, 655f };

    public void Draw(SceneState s, EnergySystem e)
    {
        float L = s.Light;
        Vector3 wood = Gfx.V(0.32f, 0.22f, 0.13f) * L;

        foreach (float p in poles)
        {
            float y0 = Terrain.Height(p) - 1f;
            float y1 = y0 + 62f;
            Gfx.Line(p, y0, p, y1, wood, 3f);
            Gfx.Line(p - 9f, y1 - 8f, p + 9f, y1 - 8f, wood, 2f);
        }

        float speed = 0.15f + e.Total / 200f;
        DrawSpan(280f, 420f, s, e.Total, speed);     // من التوربينات والألواح للمدينة
        DrawSpan(655f, 600f, s, e.Total, speed);     // من السد للمدينة
    }

    private void DrawSpan(float xa, float xb, SceneState s, float total, float speed)
    {
        float ya = Terrain.Height(xa) + 54f, yb = Terrain.Height(xb) + 54f;
        const int N = 16;

        GL.LineWidth(1.5f);
        GL.Begin(PrimitiveType.LineStrip);
        for (int i = 0; i <= N; i++)
        {
            float u = i / (float)N;
            Gfx.Color(Gfx.V(0.08f, 0.08f, 0.10f) * (0.4f + 0.6f * s.Light));
            GL.Vertex2(Gfx.Lerp(xa, xb, u), Gfx.Lerp(ya, yb, u) - 12f * 4f * u * (1f - u));
        }
        GL.End();

        // نقط الطاقة الجارية
        if (total < 3f) return;
        for (int k = 0; k < 5; k++)
        {
            float u = (s.Anim * speed + k / 5f) % 1f;
            float x = Gfx.Lerp(xa, xb, u);
            float y = Gfx.Lerp(ya, yb, u) - 12f * 4f * u * (1f - u);
            Gfx.Circle(x, y, 3.5f, Gfx.V(1f, 0.95f, 0.5f), Gfx.V(1f, 0.7f, 0.1f), 1f, 0f, 14);
        }
    }
}
