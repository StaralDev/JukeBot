using System.Xml.Serialization;
using JukeBot.Engine.Global;

namespace JukeBot.Data;

public class LinkInfo
{ 
  public LinkInfo() {}
  public LinkInfo(string l, bool sh, BackgroundKind b, RunSplit sp)
  {
    Link = l;
    Shuffle = sh;
    Background = b;
    Definition = sp;
  }


  [XmlAttribute("link")]
  public string Link;
  [XmlAttribute("shuffle")]
  public bool Shuffle;
  [XmlAttribute("background")]
  public BackgroundKind Background;
  [XmlAttribute("definition")]
  public RunSplit Definition;
}