using System.Xml.Serialization;
using JukeBot.Engine.Global;

namespace JukeBot.Data;

public class LinkInfo: IComparable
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

  public int CompareTo(object obj)
  {
    if (obj is LinkInfo b)
    {
      int n = Link.CompareTo(b.Link);
      return (n != 0) ? n : Definition.CompareTo(b.Definition);
    }
    return 0;
  }
}