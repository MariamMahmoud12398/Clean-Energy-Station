using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// الأرض: جبال بعيدة، أرض بتل (عليه التوربينات)، شجر بيتمايل مع الرياح،
/// والبحيرة اللي في الأمام.
/// </summary>
public static class Terrain
{
    public const float Shore = 90f;   // مستوى سطح البحيرة

    // ارتفاع الأرض عند أي x: تل على الشمال (للتوربينات) ومرتفع على اليمين (للسد)
    public static float Height(float x)
    {
        float hill = 75f * MathF.Exp(-MathF.Pow((x - 170f) / 90f, 2f));
        float t = Math.Clamp((x - 720f) / 40f, 0f, 1f);
        float plateau = 55f * t * t * (3f - 2f * t);
        return 150f + hill + plateau;
    }

    // جبال بعيدة (Triangles) ولونها بيتأثر بلون السما
    public static void DrawMountains(SceneState s, Vector3 skyBottom)
    {
        Vector3 baseCol = Gfx.Mix(Gfx.V(0.36f, 0.42f, 0.56f), skyBottom, 0.35f) * s.Light;
        Vector3 tip = Gfx.Mix(baseCol, Gfx.V(0.9f, 0.92f, 1f) * s.Light, 0.45f);
        Vector3 snow = Gfx.V(0.95f, 0.97f, 1f) * (0.45f + 0.55f * s.Light);

        Gfx.Tri(250, 140, 560, 140, 400, 310, baseCol, baseCol, tip);
        Gfx.Tri(480, 140, 820, 140, 680, 285, baseCol, baseCol, tip);
        Gfx.Tri(-60, 140, 260, 140, 110, 262, baseCol, baseCol, tip);

        // قمم تلجية
        Gfx.Tri(366, 268, 434, 268, 400, 310, snow, snow, snow, 0.9f);
        Gfx.Tri(634, 250, 712, 250, 680, 285, snow, snow, snow, 0.9f);
        Gfx.Tri(66, 230, 148, 230, 110, 262, snow, snow, snow, 0.9f);
    }

    // الأرض: QuadStrip بتدرج من غامق لفاتح
    public static void DrawLand(SceneState s)
    {
        Vector3 dark = Gfx.V(0.10f, 0.36f, 0.14f) * s.Light;
        Vector3 light = Gfx.V(0.26f, 0.62f, 0.26f) * s.Light;

        GL.Begin(PrimitiveType.QuadStrip);
        for (float x = 0; x <= 800f; x += 8f)
        {
            Gfx.Color(dark); GL.Vertex2(x, Shore);
            Gfx.Color(light); GL.Vertex2(x, Height(x));
        }
        GL.End();

        // خط عشب فاتح على حافة الأرض
        GL.LineWidth(2f);
        GL.Begin(PrimitiveType.LineStrip);
        for (float x = 0; x <= 800f; x += 8f)
        {
            Gfx.Color(Gfx.V(0.45f, 0.80f, 0.35f) * s.Light, 0.8f);
            GL.Vertex2(x, Height(x));
        }
        GL.End();
    }

    private static readonly float[] treeX = { 24f, 128f, 300f, 612f, 625f };

    // شجر: التاج بيتمايل بـ Shearing حسب سرعة الرياح
    public static void DrawTrees(SceneState s)
    {
        for (int i = 0; i < treeX.Length; i++)
        {
            float x = treeX[i];
            float y0 = Height(x);
            float size = (i % 2 == 0) ? 1f : 0.8f;
            float sway = 0.03f * MathF.Sin(s.Anim * 2.5f + x) * (0.3f + s.Wind * 0.25f);

            Gfx.Box(x - 2f * size, y0 - 1f, 4f * size, 14f * size, Gfx.V(0.40f, 0.26f, 0.14f) * s.Light);

            GL.PushMatrix();
            GL.Translate(x, y0 + 10f * size, 0f);
            GL.Scale(size, size, 1f);
            Gfx.Shear(sway, 0f);
            Vector3 gd = Gfx.V(0.08f, 0.40f, 0.14f) * s.Light;
            Vector3 gl = Gfx.V(0.20f, 0.62f, 0.25f) * s.Light;
            Gfx.Tri(-12, 0, 12, 0, 0, 30, gd, gd, gl);
            Gfx.Tri(-9, 14, 9, 14, 0, 40, gd, gd, gl);
            GL.PopMatrix();
        }
    }

    // البحيرة: تدرج لوني + خط الشاطئ
    public static void DrawWater(SceneState s)
    {
        Vector3 top = Gfx.Mix(Gfx.V(0.20f, 0.55f, 0.80f), Gfx.V(0.03f, 0.08f, 0.20f), s.Night) * (1f - 0.3f * s.CloudCover);
        Vector3 bottom = top * 0.55f;
        Gfx.Rect(0, 0, 800, Shore, bottom, top);

        // خط شاطئ أبيض بيتحرك
        GL.LineWidth(2f);
        GL.Begin(PrimitiveType.LineStrip);
        for (float x = 0; x <= 800f; x += 8f)
        {
            Gfx.Color(Gfx.V(0.9f, 0.97f, 1f), 0.55f);
            GL.Vertex2(x, Shore - 1.5f + MathF.Sin(x * 0.05f + s.Anim * 2f) * 1.2f);
        }
        GL.End();
    }

    // لمعان على سطح المية: خطوط بتتحرك بسرعات مختلفة (Translation)
    public static void DrawShimmer(SceneState s)
    {
        float a = 0.15f + 0.35f * s.SunElevation + 0.2f * s.Night;
        GL.LineWidth(1.5f);
        GL.Begin(PrimitiveType.Lines);
        for (int i = 0; i < 18; i++)
        {
            float speed = 5f + (i % 4) * 4f;
            float x = ((i * 53.7f + s.Anim * speed) % 840f) - 20f;
            float y = 8f + (i * 37f) % 70f;
            float len = 14f + (i % 3) * 8f;
            Gfx.Color(Gfx.V(1f, 1f, 1f), a);
            GL.Vertex2(x, y);
            Gfx.Color(Gfx.V(1f, 1f, 1f), a);
            GL.Vertex2(x + len, y);
        }
        GL.End();
    }
}
