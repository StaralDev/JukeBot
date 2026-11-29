using System.Diagnostics;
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
  public Progress Progress = new();

  public Queue<Stream> PlaylistNext { get; set; } = new();

  public State StateInfo = State.Waiting;
  public Qualifier StateQualifier = Qualifier.None;
  public int StatePercent = 0;
  public string World;

  private bool Running = true;

  public void Update(Progress next)
  {
    if (StateInfo != State.World)
    {
      Manager.Player.Stop();
      Progress = new();

      // In rare cases, Running can get set to false before the Song has loaded
      // meaning it doesn't stop until the song is loaded. 

      // For safety, I just always Stop since there's no harm and give up
      // preloading if something strange happens.
      if (!Running) return;
      Running = false;
      Manager.Player.PreloadStart();
    }
    else
    {
      Running = true;
      next.Add(RunSplit.Start);
      
      if (Progress.Now() is null || next.Now() > Progress.Now())
      {
        ProgressChanged();
        Progress = next;
        Manager.Player.PlayFromSplit((RunSplit)Progress.Now());
      }
    }
  }

  public void ProgressChanged()
  {
    RunSplit? split = Progress.Now();
    Workspace.Print($"/!\\ Session: Player is now at split '{(split is not null ? split : "STARTED")}'; updating!");
  }
}