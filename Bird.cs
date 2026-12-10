using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// طائر: جسم بيضاوي + جناحين بيرفرفوا. الجناح التاني انعكاس (Reflection) للأول.
/// </summary>
public class Bird
{
    private float x;
    private readonly float baseY, speed, phase, size;

    public Bird(float x, float y, float speed, float phase, float size)
    {
        this.x = x; baseY = y; this.speed = speed; this.phase = phase; this.size = size;
    }

    public void Update(float dt)
    {
        x += speed * dt;
        if (x > 850f) x = -40f;
    }

    public void Draw(SceneState s)
    {
        float a = (1f - s.Night) * (1f - s.Rain);      // الطيور بتختفي بالليل والمطر
        if (a < 0.05f) return;

        float yy = baseY + MathF.Sin(s.Anim * 1.5f + phase) * 10f;
        float flap = MathF.Sin(s.Anim * 9f + phase) * 28f;
        Vector3 dark = Gfx.V(0.12f, 0.12f, 0.18f);

        GL.PushMatrix();
        GL.Translate(x, yy, 0f);
        GL.Scale(size, size, 1f);
        Gfx.Ellipse(0, 0, 6, 2.5f, dark, dark, a, a, 16);

        for (int side = 0; side < 2; side++)
        {
            GL.PushMatrix();
            if (side == 1) GL.Scale(-1f, 1f, 1f);   // Reflection: الجناح التاني
            GL.Rotate(flap, 0f, 0f, 1f);            // Rotation: الرفرفة
            Gfx.Tri(0, 1, 16, 0, 3, -2, dark, dark, dark, a);
            GL.PopMatrix();
        }
        GL.PopMatrix();
    }
}
