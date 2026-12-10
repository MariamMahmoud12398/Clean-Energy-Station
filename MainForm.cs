using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;

using OpenTK.GLControl;
using OpenTK.Graphics.OpenGL;
using OpenTK.Windowing.Common;

/// <summary>
/// Main Form - Clean Energy Station
/// OpenGL rendering, animation and user controls.
/// </summary>
public class MainForm : Form
{
    private readonly GLControl glControl;
    private readonly World world = new World();
    private readonly Camera cam = new Camera();

    private readonly System.Windows.Forms.Timer timer =
        new System.Windows.Forms.Timer();

    private readonly Stopwatch clock = new Stopwatch();

    private bool loaded = false;
    private double lastTime = 0;
    private Point lastMouse;
    private string lastTitle = "";

    public MainForm()
    {
        Text = "Clean Energy Station";

        ClientSize = new Size(800, 600);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        StartPosition = FormStartPosition.CenterScreen;

        // OpenGL Compatibility Profile
        // Required for GL.Begin(), GL.End(), GL.MatrixMode(), etc.
        glControl = new GLControl(new GLControlSettings
        {
            API = ContextAPI.OpenGL,
            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Compatability
        })
        {
            Dock = DockStyle.Fill
        };

        glControl.Paint += (s, e) => Render();

        glControl.MouseWheel += OnMouseWheel;
        glControl.MouseDown += (s, e) =>
        {
            lastMouse = e.Location;
        };

        glControl.MouseMove += OnMouseMove;

        Controls.Add(glControl);

        Load += OnFormLoad;

        timer.Interval = 16;
        timer.Tick += OnTick;
    }

    // Initialize OpenGL
    private void OnFormLoad(object sender, EventArgs e)
    {
        glControl.MakeCurrent();

        GL.ClearColor(0f, 0f, 0f, 1f);

        GL.Enable(EnableCap.Blend);

        GL.BlendFunc(
            BlendingFactor.SrcAlpha,
            BlendingFactor.OneMinusSrcAlpha
        );

        loaded = true;

        clock.Start();

        timer.Start();

        glControl.Focus();

        glControl.Invalidate();
    }

    // Update animation and scene
    private void OnTick(object sender, EventArgs e)
    {
        if (!loaded)
            return;

        double now = clock.Elapsed.TotalSeconds;

        float dt = Math.Min(
            (float)(now - lastTime),
            0.1f
        );

        lastTime = now;

        world.Update(dt);

        string title =
            $"Clean Energy Station | Weather: {world.Wx.Name} " +
            $"| Wind x{world.Wx.WindBoost:0.0} " +
            $"| Time x{world.TimeSpeed / 0.04f:0.0} " +
            $"| Zoom {cam.Zoom:0.0}";

        if (title != lastTitle)
        {
            Text = title;
            lastTitle = title;
        }

        glControl.Invalidate();
    }

    // Render the scene
    private void Render()
    {
        if (!loaded)
            return;

        int w = glControl.ClientSize.Width;
        int h = glControl.ClientSize.Height;

        if (w <= 0 || h <= 0)
            return;

        glControl.MakeCurrent();

        cam.PxW = w;
        cam.PxH = h;

        GL.Viewport(0, 0, w, h);

        cam.Apply();

        GL.Clear(ClearBufferMask.ColorBufferBit);

        world.Render(cam);

        glControl.SwapBuffers();
    }

    // Mouse wheel - Zoom
    private void OnMouseWheel(object sender, MouseEventArgs e)
    {
        cam.ZoomAt(
            e.X,
            e.Y,
            e.Delta > 0 ? 1.15f : 1f / 1.15f
        );

        glControl.Invalidate();
    }

    // Mouse drag - Move camera
    private void OnMouseMove(object sender, MouseEventArgs e)
    {
        if (e.Button == MouseButtons.Left)
        {
            cam.Pan(
                e.X - lastMouse.X,
                e.Y - lastMouse.Y
            );

            lastMouse = e.Location;

            glControl.Invalidate();
        }
    }
    // Keyboard controls
    protected override bool ProcessCmdKey(
        ref Message msg,
        Keys keyData)
    {
        switch (keyData)
        {
            case Keys.Space:
                world.Paused = !world.Paused;
                return true;

            case Keys.Up:
                world.TimeSpeed = Math.Min(
                    world.TimeSpeed * 1.25f,
                    0.5f
                );
                return true;

            case Keys.Down:
                world.TimeSpeed = Math.Max(
                    world.TimeSpeed / 1.25f,
                    0.005f
                );
                return true;

            case Keys.Right:
                world.Wx.WindBoost = Math.Min(
                    world.Wx.WindBoost * 1.15f,
                    2.5f
                );
                return true;

            case Keys.Left:
                world.Wx.WindBoost = Math.Max(
                    world.Wx.WindBoost / 1.15f,
                    0.2f
                );
                return true;

            case Keys.W:
                world.Wx.Next();
                return true;

            case Keys.R:
                cam.Reset();
                glControl.Invalidate();
                return true;

            case Keys.Escape:
                Close();
                return true;
        }

        return base.ProcessCmdKey(ref msg, keyData);
    }

    // Stop timer when closing
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        timer.Stop();
        base.OnFormClosing(e);
    }
}