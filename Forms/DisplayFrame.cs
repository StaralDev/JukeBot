using System.ComponentModel;
using System.Diagnostics;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using JukeBot.Data;
using JukeBot.Engine;
using JukeBot.Engine.Linkage;
using JukeBot.Interface;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace JukeBot;

public partial class DisplayFrame : Form
{
  private const int HT_CAPTION = 0x2;
  private const int WM_NCHITTEST = 0x0084;
  private const int WM_EXITSIZEMOVE = 0x0232;
  private const int WM_NCMOUSEMOVE = 0x00A0;
  private const int WM_NCMOUSELEAVE = 0x02A2;
  private const uint TME_LEAVE = 0x00000002;
  private const uint TME_NONCLIENT = 0x00000010;

  private const int BoundsRadiusHover = 21;
  private const int BoundsRadiusFloat = 23;

  private const int HoverInflation = 5;
  private const int HoverStrokeWidth = 3;

  private bool Hover = false;
  private bool trackingMouse = false;
  private int BoundsRadius => Hover ? BoundsRadiusHover : BoundsRadiusFloat;

  [StructLayout(LayoutKind.Sequential)]
  private struct TrackMouseEventData
  {
    public uint Size;
    public uint Flags;
    public IntPtr TrackWindow;
    public uint HoverTime;
  }

  [DllImport("user32.dll", SetLastError = true)]
  [return: MarshalAs(UnmanagedType.Bool)]
  private static extern bool TrackMouseEvent(ref TrackMouseEventData eventTrack);



  public DisplayFrame()
  {
    InitializeComponent();

    // This program is a VIRUS
    // you can't CLOSE THE WINDOW >:]
    FormClosing += (o, e) => e.Cancel = true;

    var services = new ServiceCollection();
    services.AddWindowsFormsBlazorWebView();
    services.AddBlazorWebViewDeveloperTools();
    services.AddSingleton<WidgetLink>();

    var serviceProvider = services.BuildServiceProvider();

    EmbedView webView = new()
    {
      Dock = DockStyle.Fill,
      HostPage = @"wwwroot\Widget\index.html",
      Services = serviceProvider
    };

    webView.BlazorWebViewInitialized += (_, e) =>
    {
      e.WebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
        "appassets.local",
        AppContext.BaseDirectory,
        Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
      e.WebView.DefaultBackgroundColor = Color.Transparent;
      _ = Manager.StartWidget(serviceProvider.GetRequiredService<WidgetLink>());
    };

    Controls.Add(webView);
    webView.RootComponents.Add<WidgetControl>("#app");

    webView.Enabled = false;
    webView.TabStop = false;
  }

  private void MakeBounds()
  {
    using GraphicsPath path = new();
    int diameter = BoundsRadius * 2;

    // Staral, why does it need to be offset by 1 in the horizontal direction?
    // I don't know. I don't know.
    int inflateW = Hover ? -(HoverInflation-HoverStrokeWidth)+1 : -HoverInflation;
    int inflateH = Hover ? -(HoverInflation-HoverStrokeWidth) : -HoverInflation;

    Rectangle bounds = ClientRectangle;
    bounds.Inflate(inflateW, inflateH);
    path.AddArc(bounds.Left, bounds.Top, diameter, diameter, 180, 90);
    path.AddArc(bounds.Right - diameter, bounds.Top, diameter, diameter, 270, 90);
    path.AddArc(bounds.Right - diameter, bounds.Bottom - diameter, diameter, diameter, 0, 90);
    path.AddArc(bounds.Left, bounds.Bottom - diameter, diameter, diameter, 90, 90);
    path.CloseFigure();
    ApplyBounds(path);
  }

  private void ApplyBounds(GraphicsPath path)
  {
    Region lastReg = Region;
    Region = new Region(path);
    lastReg?.Dispose();

    foreach (Control c in Controls)
    {
      Region l = c.Region;
      c.Region = new Region(path);
      l?.Dispose();
    }
    Invalidate();
  }

  protected override void OnResize(EventArgs e)
  {
    base.OnResize(e);
    MakeBounds();
  }

  protected override void WndProc(ref Message message)
  {
    Screen monitor = Screen.FromControl(this);
    Rectangle space = monitor.WorkingArea;

    Point max = new(space.Right-Width, space.Bottom-Height);

    switch (message.Msg)
    {
      // Makes sure you don't move the window off of your screen;
      // updates when we exit a size/move message since
      // 1. It's probably less expensive
      // 2. You may want to drag the app onto a seperate monitor
      case WM_EXITSIZEMOVE:
        Location = new(
          Math.Max(space.Left, Math.Min(Left, max.X)),
          Math.Max(space.Top, Math.Min(Top, max.Y))
        );
        break;

      case WM_NCMOUSEMOVE:
        if (!Hover)
        {
          Hover = true;
          MakeBounds();
        }

        if (trackingMouse) break;
        TrackMouseEventData eventTrack = new()
        {
          Size = (uint)Marshal.SizeOf<TrackMouseEventData>(),
          Flags = TME_LEAVE | TME_NONCLIENT,
          TrackWindow = Handle,
          HoverTime = 0
        };

        if (!TrackMouseEvent(ref eventTrack)) 
          throw new Win32Exception(Marshal.GetLastWin32Error());

        trackingMouse = true;
        break;

      case WM_NCMOUSELEAVE:
        trackingMouse = false;
        Hover = false;
        MakeBounds();
        break;
        
      // Manually telling the OS we hit the window when trying to interact
      case WM_NCHITTEST:
        message.Result = HT_CAPTION;
        return;
    }

    base.WndProc(ref message);
  }
}
