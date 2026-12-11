using System.Xml.Serialization;
using JukeBot.Engine.Global;

namespace JukeBot.Data;

public class Instance
{
  [XmlAttribute("name")]
  public string Name { get; set; } = "Default";

  [XmlAttribute("fade_time")]
  public double FadeTime { get; set; } = 4;
  [XmlAttribute("volume")]
  public double Volume { get; set; } = 0.2;

  [XmlAttribute("exclude_capture")]
  public bool ExcludeFromCapture { get; set; } = false;
  [XmlAttribute("animated_backgrounds")]
  public bool AnimatedBackgrounds { get; set; } = true;

  [XmlAttribute("auto_deafen_enabled")]
  public bool AutoDeafenEnabled { get; set; } = false;
  [XmlAttribute("auto_deafen_where")]
  public RunSplit AutoDeafenWhere { get; set; } = RunSplit.Start;

  [XmlIgnore]
  public SortedList<RunSplit, LinkInfo> Splits { get; set; } = [];
  [XmlElement("splits")]
  public List<LinkInfo> SplitsList
  {
    get => [.. Splits.Values];
    set => Splits = new (value.ToDictionary(v => v.Definition));
  }
}