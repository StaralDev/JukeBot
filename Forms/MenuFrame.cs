using JukeBot.Data;
using JukeBot.Engine;
using JukeBot.Engine.Linkage;
using JukeBot.Interface;
using Microsoft.AspNetCore.Components.WebView.WindowsForms;
using Microsoft.Extensions.DependencyInjection;

namespace JukeBot;

public partial class MenuFrame : Form
{
  public MenuFrame()
  {
    InitializeComponent();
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