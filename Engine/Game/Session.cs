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
      if (!Running) return;
      Running = false;

      Manager.Player.Stop();
      Progress = new();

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
    Debug.WriteLine($"/!\\ Session: Player is now at split '{(split is not null ? split : "STARTED")}'; updating!");
  }
}