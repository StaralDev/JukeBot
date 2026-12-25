using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using JukeBot.Engine.Global;

namespace JukeBot.Engine.Game;

class Logger: IDisposable
{
  private System.Threading.Timer LogPoller;
  private bool Reading = false;

  private static bool UpdateState()
  {
    if (Manager.Config.Root is null || Manager.Config.Root == "") return false;
    string statepath = Path.Combine(Manager.Config.Root, "wpstateout.txt");
    if (!File.Exists(statepath)) return false;

    using FileStream stateCont = new(statepath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    using StreamReader stateRead = new(stateCont);
    string c = stateRead.ReadToEnd();

    switch (c)
    {
      case "":
        return false;

      case "waiting":
        Manager.Session.StateInfo = State.Waiting;
        break;

      case "title":
        Manager.Session.StateInfo = State.Title;
        break;

      default:
        Match binary = Regex.Match(c, @"(.*),(.*)");
        string p = binary.Groups[1].Value;
        if (p == "inworld")
        {
          Manager.Session.StateInfo = State.World;
          Manager.Session.StateQualifier = binary.Groups[2].Value switch
          {
            "paused" => Qualifier.Paused,
            "unpaused" => Qualifier.Free,
            "gamescreenopen" => Qualifier.Screen,
            _ => Qualifier.None,
          };
        }
        else if (p == "generating")
        {
          Manager.Session.StateInfo = State.Generating;
          Manager.Session.StatePercent = int.Parse(binary.Groups[2].Value);
        }
        else if (p == "previewing")
        {
          Manager.Session.StateInfo = State.Preview;
          Manager.Session.StatePercent = int.Parse(binary.Groups[2].Value);
        }
        else
        {
          return false;
        }
        
        break;
    }

    return true;
  }

  private static bool UpdateLatest()
  {
    #nullable enable

    try
    {
      string usr = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
      string latest = Path.Combine(usr, "speedrunigt", "latest_world.json");

      using FileStream latestCont = new(latest, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
      using StreamReader latestRead = new(latestCont);
      
      string r = latestRead.ReadToEnd();
      JsonNode? n = JsonNode.Parse(r);
      
      #nullable disable

      string w = null;
      w ??= n?["world_path"]?.GetValue<string>();

      if (w is not null)
      {
        if (w != Manager.Session.World) Manager.Session.Timeline.Clear();
        Manager.Session.World = w;
        Manager.Config.Root = Regex.Match(w, @"(.*)\/saves\/(.*)").Groups[1].Value;
      }
    }
    catch (JsonException ex)
    {
      Workspace.Print($"JsonException: {ex.Message}");
      return false;
    }
    catch (Exception ex)
    {
      Manager.MenuLink.DisplayInternalError(ex.Message);
    }

    return true;
  }

  private void UpdateLog()
  {
    if (Manager.Config.Current is null) return;
    string lp = Path.Combine(Manager.Session.World, "speedrunigt", "events.log");
    
    if (!Path.Exists(lp)) return;

    using FileStream cont = new(lp, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
    using StreamReader read = new(cont);

    string ln;
    Progress nextProgress = new(Manager.Session.Timeline);
    Progress nextTracker = new(Manager.Session.Tracker);

    while ((ln = read.ReadLine()) is not null)
    {
      // I'm ignoring exact time because we don't need it
      Match m = Regex.Match(ln, @"(.*?) (.*?) (.*?)");
      string handle = m.Groups[1].Value;
      
      foreach(KeyValuePair<RunSplit, SplitDisplay> splitTest in Config.SplitInfo)
      {
        if (handle == splitTest.Value.Id)
        {
          if (Manager.Config.Current.Splits.ContainsKey(splitTest.Key)) nextProgress.Add(splitTest.Key);
          nextTracker.Add(splitTest.Key);
        } 
      }
    }

    Manager.Session.Update(nextProgress, nextTracker);
  }

  private void Read()
  {
    if (Reading) return;
    Reading = true;
    if (!UpdateLatest()) { Reading = false; return; }
    if (UpdateState()) UpdateLog();
    Reading = false;
  }

  public void Watch()
  {
    Workspace.Print("Logger: Started watching");
    LogPoller = new((e) => Read(), null, TimeSpan.FromMilliseconds(0), TimeSpan.FromMilliseconds(100));
  }

  public void Dispose()
  {
    LogPoller.Dispose();
  }
}