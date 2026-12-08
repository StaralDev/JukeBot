using System.Xml.Serialization;

namespace JukeBot.Data;

public class DataGroup
{
  [XmlElement("global")]
  public GlobalData Global = new();

  [XmlElement("current")]
  public int Current = -1;

  [XmlElement("selection")]
  public List<Instance> Selection = [];
}