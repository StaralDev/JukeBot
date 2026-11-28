using JukeBot.Engine.Global;

namespace JukeBot.Data;

public class Instance
{
  public string Name { get; set; } = "Default";

  public double FadeTime { get; set; } = 4;
  public double Volume { get; set; } = 0.2;

  public bool ExcludeFromCapture { get; set; } = false;
  public bool AnimatedBackgrounds { get; set; } = true;

  public SortedList<RunSplit, LinkInfo> Splits { get; set; }= [];
}