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
  private const int DWMWA_CAPTION_COLOR = 35;
  private const int DWMWA_TEXT_COLOR = 36;

  [DllImport("dwmapi.dll", PreserveSig = true)]
  private static extern int DwmSetWindowAttribute(IntPtr hwnd, int attr, ref int attrValue, int attrSize);

  private void SetStyle(Color backgroundColor, Color textColor)
  {
    int bgColorBgr = (backgroundColor.B << 16) | (backgroundColor.G << 8) | backgroundColor.R;
    int textColorBgr = (textColor.B << 16) | (textColor.G << 8) | textColor.R;

    _ = DwmSetWindowAttribute(Handle, DWMWA_CAPTION_COLOR, ref bgColorBgr, Marshal.SizeOf(bgColorBgr));
    _ = DwmSetWindowAttribute(Handle, DWMWA_TEXT_COLOR, ref textColorBgr, Marshal.SizeOf(textColorBgr));
  }

  public MenuFrame()
  {
    InitializeComponent();
    SetStyle(Color.FromArgb(14, 12, 21), Color.White);

    new DisplayFrame().Show();

    var services = new ServiceCollection();
    services.AddWindowsFormsBlazorWebView();
    services.AddBlazorWebViewDeveloperTools();
    services.AddSingleton<MenuLink>();

    var serviceProvider = services.BuildServiceProvider();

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
      _ = Manager.StartMenu(serviceProvider.GetRequiredService<MenuLink>());
    };

    Controls.Add(webView);
    webView.RootComponents.Add<MenuControl>("#app");
  }
}