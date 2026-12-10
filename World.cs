using OpenTK.Graphics.OpenGL;
using OpenTK.Mathematics;
using System.Windows.Forms;
using static OpenTK.Audio.OpenAL.ALC;

/// <summary>
/// العالم: بيجمع كل عناصر المشهد، وبيحدّثها كل فريم، وبيرسمها.
/// المية في الأمام بتعكس المشهد (Reflection) مع تموّج (Shearing).
/// </summary>
public class World
{
    public readonly SceneState S = new SceneState();
    public readonly Weather Wx = new Weather();
    public readonly EnergySystem Energy = new EnergySystem();

    public float TimeOfDay = 0.30f;
    public float TimeSpeed = 0.04f;     // اليوم الكامل حوالي 25 ثانية
    public bool Paused = false;

    private readonly Sky sky = new Sky();
    private readonly List<Turbine> turbines = new List<Turbine>();
    private readonly List<SolarPanel> panels = new List<SolarPanel>();
    private readonly List<Cloud> clouds = new List<Cloud>();
    private readonly List<Bird> birds = new List<Bird>();
    private readonly Dam dam = new Dam();
    private readonly City city = new City();
    private readonly PowerLine powerLine = new PowerLine();
    private readonly Rain rain = new Rain();
    private readonly Dashboard dashboard = new Dashboard();

    private float anim;

    public World()
    {
        turbines.Add(new Turbine(90f, 0.75f));
        turbines.Add(new Turbine(170f, 1.00f));
        turbines.Add(new Turbine(250f, 0.80f));

        panels.Add(new SolarPanel(320f));
        panels.Add(new SolarPanel(362f));
        panels.Add(new SolarPanel(404f));

        var rnd = new Random(3);
        for (int i = 0; i < 7; i++) clouds.Add(new Cloud(rnd));

        birds.Add(new Bird(60f, 400f, 38f, 0.0f, 1.0f));
        birds.Add(new Bird(300f, 450f, 55f, 1.5f, 0.8f));
        birds.Add(new Bird(520f, 420f, 72f, 3.0f, 1.1f));
        birds.Add(new Bird(700f, 480f, 90f, 4.5f, 0.7f));
    }

    // تحديث كل حاجة حسب الزمن
    public void Update(float dt)
    {
        anim += dt;
        if (!Paused)
        {
            TimeOfDay += TimeSpeed * dt;
            if (TimeOfDay >= 1f) TimeOfDay -= 1f;
        }
        Wx.Update(dt);

        float angle = (TimeOfDay - 0.25f) * MathF.Tau;
        S.Time = TimeOfDay;
        S.Night = Gfx.Clamp01((MathF.Abs(TimeOfDay - 0.5f) - 0.25f) / 0.1f);
        S.SunElevation = Math.Max(0f, MathF.Sin(angle));
        S.SunX = 400f - MathF.Cos(angle) * 360f;
        S.SunY = 120f + MathF.Sin(angle) * 400f;
        S.MoonX = 400f + MathF.Cos(angle) * 360f;
        S.MoonY = 120f - MathF.Sin(angle) * 400f;
        S.Wind = Wx.EffectiveWind;
        S.CloudCover = Wx.CloudCover;
        S.Rain = Wx.Rain;
        S.Light = (1f - 0.65f * S.Night) * (1f - 0.25f * S.CloudCover);
        S.Anim = anim;

        Energy.Update(S, dt);
        S.LitRatio = Energy.Ratio;

        foreach (var t in turbines) t.Update(dt, S.Wind);
        foreach (var p in panels) p.Update(dt, S);
        foreach (var c in clouds) c.Update(dt, S);
        foreach (var b in birds) b.Update(dt);
        rain.Update(dt, S);
    }

    // الرسم الكامل
    public void Render(Camera cam)
    {
        sky.DrawBackground(S);
        DrawScene();
        Terrain.DrawWater(S);

        // انعكاس المشهد على البحيرة: Reflection (Scale بـ -1) + Shearing متموّج
        float waterTopPx = (Terrain.Shore - cam.Bottom) / cam.Height * cam.PxH;
        if (waterTopPx > 1f)
        {
            GL.Enable(EnableCap.ScissorTest);
            GL.Scissor(0, 0, cam.PxW, (int)Math.Min(waterTopPx, cam.PxH));

            GL.PushMatrix();
            GL.Translate(0f, Terrain.Shore, 0f);
            Gfx.Shear(0.025f * MathF.Sin(S.Anim * 1.7f), 0f);   // Shearing
            GL.Scale(1f, -1f, 1f);                              // Reflection
            GL.Translate(0f, -Terrain.Shore, 0f);
            Gfx.Alpha = 0.35f;
            DrawScene();
            Gfx.Alpha = 1f;
            GL.PopMatrix();

            GL.Disable(EnableCap.ScissorTest);
        }

        Terrain.DrawShimmer(S);
        rain.Draw(S);

        // لوحة المعلومات بإحداثيات الشاشة (مش بتتأثر بالزووم)
        GL.MatrixMode(MatrixMode.Projection);
        GL.PushMatrix();
        GL.LoadIdentity();
        GL.Ortho(0, 800, 0, 600, -1, 1);
        GL.MatrixMode(MatrixMode.Modelview);
        GL.PushMatrix();
        GL.LoadIdentity();
        dashboard.Draw(S, Energy, Wx);
        GL.PopMatrix();
        GL.MatrixMode(MatrixMode.Projection);
        GL.PopMatrix();
        GL.MatrixMode(MatrixMode.Modelview);
    }

    // كل اللي فوق سطح المية (بيترسم مرتين: عادي ومنعكس)
    private void DrawScene()
    {
        sky.DrawCelestial(S);
        Terrain.DrawMountains(S, sky.Bottom(S));
        foreach (var c in clouds) c.Draw(S);
        foreach (var b in birds) b.Draw(S);
        Terrain.DrawLand(S);
        Terrain.DrawTrees(S);
        foreach (var t in turbines) t.Draw(S);
        foreach (var p in panels) p.Draw(S);
        powerLine.Draw(S, Energy);
        dam.Draw(S, Energy.Hydro);
        city.Draw(S);
    }
}
