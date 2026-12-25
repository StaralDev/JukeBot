using System.ComponentModel;
using System.Runtime.InteropServices;
using JukeBot.Data;
using JukeBot.Engine;
using JukeBot.Engine.Linkage;
using JukeBot.Interface;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace JukeBot;

public partial class MenuFrame : Form
{
  public static MenuFrame Active;
  public EmbedView Embed;

  private const uint WDA_NONE = 0x00000000;
  private const uint WDA_EXCLUDEFROMDISPLAY = 0x00000011;

  private const int DWMWA_CAPTION_COLOR = 35;
  private const int DWMWA_TEXT_COLOR = 36;

  private bool _ExcludeFromDisplay = false;

  [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
  [Browsable(false)]
  public bool ExcludeFromDisplay
  {
    get => _ExcludeFromDisplay;
    set
    {
      _ExcludeFromDisplay = value;
      SetExclude(_ExcludeFromDisplay);
    }
  }

  [DllImport("dwmapi.dll", PreserveSig = true)]
  private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

  [DllImport("user32.dll", SetLastError = true)]
  private static extern bool SetWindowDisplayAffinity(IntPtr hWnd, uint dwAffinity);

  private void SetStyle(Color backgroundColor, Color textColor)
  {
    int bgColorBgr = (backgroundColor.B << 16) | (backgroundColor.G << 8) | backgroundColor.R;
    int textColorBgr = (textColor.B << 16) | (textColor.G << 8) | textColor.R;

    _ = DwmSetWindowAttribute(Handle, DWMWA_CAPTION_COLOR, ref bgColorBgr, Marshal.SizeOf(bgColorBgr));
    _ = DwmSetWindowAttribute(Handle, DWMWA_TEXT_COLOR, ref textColorBgr, Marshal.SizeOf(textColorBgr));
  }

  public void SetExclude(bool vis)
  {
    uint affinity = vis ? WDA_EXCLUDEFROMDISPLAY : WDA_NONE;
    SetWindowDisplayAffinity(Handle, affinity);
  }

  public MenuFrame()
  {
    Active = this;
    KeyPreview = true;

    InitializeComponent();
    SetStyle(Color.FromArgb(14, 12, 21), Color.White);

    new DisplayFrame().Show();

    var services = new ServiceCollection();
    services.AddWindowsFormsBlazorWebView();
    services.AddBlazorWebViewDeveloperTools();
    services.AddSingleton<MenuLink>();

    var serviceProvider = services.BuildServiceProvider();
    MenuLink menuLink = serviceProvider.GetRequiredService<MenuLink>();
    _ = Manager.StartMenu(menuLink);

    EmbedView webView = new()
    {
      Dock = DockStyle.Fill,
      HostPage = @"wwwroot\Menu\index.html",
      Services = serviceProvider
    };

    webView.BlazorWebViewInitialized += (_, e) =>
    {
      e.WebView.CoreWebView2.SetVirtualHostNameToFolderMapping(
        "appassets.local",
        AppContext.BaseDirectory,
        Microsoft.Web.WebView2.Core.CoreWebView2HostResourceAccessKind.Allow);
      e.WebView.DefaultBackgroundColor = Color.Transparent;
    };

    Controls.Add(webView);
    Embed = webView;
    webView.RootComponents.Add<MenuControl>("#app");
  }
}