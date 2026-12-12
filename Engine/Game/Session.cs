using System.Diagnostics;
using JukeBot.Data;
using JukeBot.Engine.Global;

namespace JukeBot.Engine.Game;

public enum State: uint
{
  Waiting,
  World,
  Title,
  Preview,
  Generating,
}

public enum Qualifier: uint
{
  Free,
  Screen,
  Paused,
  None,
}

public class Session
{
  public Progress Timeline = new();
  public Progress Tracker = new();

  public Queue<Stream> PlaylistNext { get; set; } = new();

  public State StateInfo = State.Waiting;
  public Qualifier StateQualifier = Qualifier.None;
  public int StatePercent = 0;
  public string World;

  private bool Running = true;
  private int RunCount = 0;

  public void Update(Progress nextTimeline, Progress nextTracker)
  {
    if (StateInfo != State.World)
    {
      Manager.Player.Stop();

      // In rare cases, Running can get set to false before the Song has loaded
      // meaning it doesn't stop until the song is loaded. 

      // For safety, I just always Stop since there's no harm and give up
      // preloading if something strange happens.
      if (Running)
      {  
        Workspace.Print("Session: Stopped Running");
        Manager.Player.PreloadStart();
        
        Running = false;
        RunCount++;
        
        Instance current = Manager.Config.Current;
        if (
          // For stopping Auto Deafen from firing instantly
          RunCount > 1 
          
          && current is not null 
          && current.AutoDeafenEnabled 
          && current.AutoUndeafenEnabled 
          && Tracker.In(current.AutoDeafenWhere)
        )
        {
          current.AutoDeafenKey.Fire();
        }
      }

      Timeline = new();
      Tracker = new();
    }
    else
    {
      Running = true;
      nextTimeline.Add(RunSplit.Start);
      nextTracker.Add(RunSplit.Start);

      Instance current = Manager.Config.Current;
      if (current is not null && !Tracker.In(current.AutoDeafenWhere) && nextTracker.In(current.AutoDeafenWhere))
      {
        current.AutoDeafenKey.Fire();
      }
      
      if (Timeline.Now() is null || nextTimeline.Now() > Timeline.Now())
      {
        ProgressChanged();
        Timeline = nextTimeline;
        Manager.Player.PlayFromSplit((RunSplit)Timeline.Now());
      }
      
      Tracker = nextTracker;
    }
  }

  public void ProgressChanged()
  {
    RunSplit? split = Timeline.Now();
    Workspace.Print($"/!\\ Session: Player is now at split '{(split is not null ? split : "STARTED")}'; updating!");
  }
}