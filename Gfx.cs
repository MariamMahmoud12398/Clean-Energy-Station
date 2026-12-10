using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;

/// <summary>
/// دوال مساعدة للرسم (مستطيل، دايرة، بيضاوي، خط، مثلث) + Shearing.
/// كل الألوان بتعدي من هنا عشان نتحكم في الشفافية (بنستخدمها في الانعكاس).
/// </summary>
public static class Gfx
{
    public static float Alpha = 1f;   // شفافية عامة

    public static Vector3 V(float r, float g, float b) => new Vector3(r, g, b);
    public static void Color(Vector3 c, float a = 1f) => GL.Color4(c.X, c.Y, c.Z, a * Alpha);
    public static Vector3 Mix(Vector3 a, Vector3 b, float t) => Vector3.Lerp(a, b, Math.Clamp(t, 0f, 1f));
    public static float Clamp01(float v) => Math.Clamp(v, 0f, 1f);
    public static float Lerp(float a, float b, float t) => a + (b - a) * t;

    // مستطيل بتدرج لوني رأسي (Vertex Colors): لون تحت ولون فوق
    public static void Rect(float x, float y, float w, float h, Vector3 bottom, Vector3 top, float a = 1f)
    {
        GL.Begin(PrimitiveType.Quads);
        Color(bottom, a); GL.Vertex2(x, y);
        Color(bottom, a); GL.Vertex2(x + w, y);
        Color(top, a); GL.Vertex2(x + w, y + h);
        Color(top, a); GL.Vertex2(x, y + h);
        GL.End();
    }

    // مستطيل بتدرج أفقي: لون شمال ولون يمين
    public static void RectH(float x, float y, float w, float h, Vector3 left, Vector3 right, float a = 1f)
    {
        GL.Begin(PrimitiveType.Quads);
        Color(left, a); GL.Vertex2(x, y);
        Color(right, a); GL.Vertex2(x + w, y);
        Color(right, a); GL.Vertex2(x + w, y + h);
        Color(left, a); GL.Vertex2(x, y + h);
        GL.End();
    }

    // مستطيل بلون واحد
    public static void Box(float x, float y, float w, float h, Vector3 c, float a = 1f) => Rect(x, y, w, h, c, c, a);

    // مثلث بثلاث ألوان
    public static void Tri(float x1, float y1, float x2, float y2, float x3, float y3,
                           Vector3 c1, Vector3 c2, Vector3 c3, float a = 1f)
    {
        GL.Begin(PrimitiveType.Triangles);
        Color(c1, a); GL.Vertex2(x1, y1);
        Color(c2, a); GL.Vertex2(x2, y2);
        Color(c3, a); GL.Vertex2(x3, y3);
        GL.End();
    }

    // دايرة (TriangleFan): لون المركز مختلف عن الحافة
    public static void Circle(float cx, float cy, float r, Vector3 center, Vector3 edge,
                              float aCenter = 1f, float aEdge = 1f, int seg = 36)
        => Ellipse(cx, cy, r, r, center, edge, aCenter, aEdge, seg);

    // شكل بيضاوي (نفس فكرة الدايرة بنصفين قطر مختلفين)
    public static void Ellipse(float cx, float cy, float rx, float ry, Vector3 center, Vector3 edge,
                               float aCenter = 1f, float aEdge = 1f, int seg = 36)
    {
        GL.Begin(PrimitiveType.TriangleFan);
        Color(center, aCenter); GL.Vertex2(cx, cy);
        Color(edge, aEdge);
        for (int i = 0; i <= seg; i++)
        {
            float a = i / (float)seg * MathF.Tau;
            GL.Vertex2(cx + MathF.Cos(a) * rx, cy + MathF.Sin(a) * ry);
        }
        GL.End();
    }

    // خط
    public static void Line(float x1, float y1, float x2, float y2, Vector3 c, float width = 1f, float a = 1f)
    {
        GL.LineWidth(width);
        GL.Begin(PrimitiveType.Lines);
        Color(c, a);
        GL.Vertex2(x1, y1);
        GL.Vertex2(x2, y2);
        GL.End();
    }

    // Shearing: إمالة بمصفوفة يدوية (x' = x + shx * y ، y' = y + shy * x)
    public static void Shear(float shx, float shy)
    {
        float[] m =
        {
            1f,  shy, 0f, 0f,
            shx, 1f,  0f, 0f,
            0f,  0f,  1f, 0f,
            0f,  0f,  0f, 1f
        };
        GL.MultMatrix(m);
    }
}
