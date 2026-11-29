using JukeBot.Data;
using JukeBot.Engine.Game;
using JukeBot.Engine.Global;
using JukeBot.Engine.Linkage;
using JukeBot.Engine.Music;
using YoutubeExplode;

namespace JukeBot.Engine;

class Manager
{
  public static YoutubeClient Fetcher { get; private set; } = new();

  public static Config Config { get; private set; } = new();
  public static Logger Logger { get; private set; } = new();

  public static Session Session { get; private set; } = new();
  public static Player Player { get; private set; } = new();
  public static Radio Radio { get; private set; } = new();

  public static WidgetLink WidgetLink { get; private set; }
  public static MenuLink MenuLink { get; private set; }

  public static FileCache AudioCache { get; private set; } = new(Config.GetDirectory("Audio"));
  public static User User { get; private set; } = new();

  public static async Task StartMenu(MenuLink menuLink)
  {
    Workspace.Refresh();
    User.Load();

    MenuLink = menuLink;
    await menuLink.Ready;

    menuLink.SetInstance(Config.Selection, Config.Selection.IndexOf(Config.Current));

    Logger.Watch();
  }

  public static async Task StartWidget(WidgetLink widgetLink)
  {
    WidgetLink = widgetLink;
    await widgetLink.Ready;
  }
}