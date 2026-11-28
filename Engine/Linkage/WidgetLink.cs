using System.Diagnostics;
using JukeBot.Engine.Music;

namespace JukeBot.Engine.Linkage;

public class WidgetLink
{
  private readonly TaskCompletionSource ready = new(TaskCreationOptions.RunContinuationsAsynchronously);

  public Task Ready => ready.Task;
  public void MarkReady() => ready.TrySetResult();

  public Action<SongPresentationInfo> UpdateSongPresentation { get; set; }
}