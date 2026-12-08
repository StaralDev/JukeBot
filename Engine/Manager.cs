using System.Diagnostics;
using JukeBot.Data;
using JukeBot.Engine.Game;
using JukeBot.Engine.Global;
using JukeBot.Engine.Linkage;
using JukeBot.Engine.Music;
using YoutubeExplode;

namespace JukeBot.Engine;

class Manager
{
  public static YoutubeClient Fetcher { get; private set; }

  public static Config Config { get; private set; }
  public static Logger Logger { get; private set; }

  public static Session Session { get; private set; }
  public static Player Player { get; private set; }
  public static Radio Radio { get; private set; }

  public static WidgetLink WidgetLink { get; private set; }
  public static MenuLink MenuLink { get; private set; }

  public static FileCache AudioCache { get; private set; }
  public static User User { get; private set; }

  public static async Task StartMenu(MenuLink menuLink)
  {
    Player = new();
    User = new();
    Fetcher = new();
    Config = new();
    Logger = new();
    Session = new();
    AudioCache = new(Config.GetDirectory("Audio"));

    Workspace.Refresh();
    User.Load();

    MenuLink = menuLink;
    await menuLink.Ready;

    menuLink.SetInstance(Config.Selection, Config.Selection.IndexOf(Config.Current));

    Logger.Watch();
    Radio = new();
  }

  public static async Task StartWidget(WidgetLink widgetLink)
  {
    WidgetLink = widgetLink;
    await widgetLink.Ready;
  }
}