using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// لوح شمسي: بيميل ناحية الشمس (Rotation) وبالليل بيرجع أفقي. لونه بيفتح كل ما الشمس تعلى.
/// </summary>
public class SolarPanel
{
    private readonly float x, y;
    private float tilt;

    public SolarPanel(float x)
    {
        this.x = x;
        y = Terrain.Height(x) - 1f;
    }

    public void Update(float dt, SceneState s)
    {
        float target = 0f;
        if (s.SunElevation > 0.02f)
        {
            float ang = MathF.Atan2(s.SunY - (y + 22f), s.SunX - x) * 180f / MathF.PI;
            target = Math.Clamp(ang - 90f, -65f, 65f);
        }
        tilt += (target - tilt) * Math.Min(1f, 2f * dt);
    }

    public void Draw(SceneState s)
    {
        float L = s.Light;
        Vector3 steel = Gfx.V(0.45f, 0.47f, 0.52f) * L;

        GL.PushMatrix();
        GL.Translate(x, y, 0f);
        Gfx.Line(0, 0, 0, 22, steel, 3f);     // العمود
        Gfx.Line(-9, 0, 9, 0, steel, 3f);     // القاعدة

        GL.Translate(0f, 22f, 0f);
        GL.Rotate(tilt, 0f, 0f, 1f);          // Rotation: اللوح بيتابع الشمس

        Vector3 c = Gfx.Mix(Gfx.V(0.05f, 0.15f, 0.40f), Gfx.V(0.15f, 0.45f, 0.85f), s.SunElevation) * L;
        Gfx.Rect(-24, -4, 48, 8, c * 0.7f, c);

        for (int i = -2; i <= 2; i++)         // خطوط الخلايا
            Gfx.Line(i * 9.6f, -4, i * 9.6f, 4, Gfx.V(0.8f, 0.9f, 1f) * L, 1f, 0.7f);
        Gfx.Line(-24, 4, 24, 4, Gfx.V(0.85f, 0.95f, 1f) * L, 1.5f);   // لمعة

        GL.PopMatrix();
    }
}
