using System.Xml.Serialization;
using JukeBot.Engine.Global;

namespace JukeBot.Data;

public class LinkInfo
{ 
  public LinkInfo() {}
  public LinkInfo(RunSplit where)
  {
    Definition = where;
  }

  [XmlAttribute("link")]
  public string Link = "";

  [XmlAttribute("shuffle")]
  public bool Shuffle = true;

  [XmlAttribute("loop")]
  public bool Loop = true;
  
  [XmlAttribute("stop")]
  public bool Stop = false;

  [XmlAttribute("background")]
  public BackgroundKind Background = BackgroundKind.Split;
  
  [XmlAttribute("definition")]
  public RunSplit Definition;
}