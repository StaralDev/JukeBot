using System.Diagnostics;
using JukeBot.Data;

namespace JukeBot.Engine.Linkage;
 
public class MenuLink
{
  private readonly TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

  public Task Ready => ready.Task;
  public void MarkReady() => ready.TrySetResult();

  public Action<List<Instance>, int> SetInstance { get; set; }
  public void SendInstance(List<Instance> selection, int current)
  {
    Manager.Config.Selection = selection;
    Manager.Config.Current = selection[current];
    Manager.Player.Reload();

    Manager.User.Save();
  }

  public void SetPlaying(bool playing)
  {
    Manager.Radio.SetPlaying(playing);
  }

  public void Skip()
  {
    Manager.Player.Skip();
  }
  
  public Action<Status> SetStatus { get; set; }

  public void DisplayInternalError(string msg = "UNDEFINED")
  {
    SetStatus(new($"Internal Error: '{msg}'. Please report this to https://github.com/StaralDev/JukeBot/issues.", "#ff00aa"));
  }
}