using System.Xml.Serialization;

namespace JukeBot.Data;

public class GlobalData
{
  [XmlElement("exclude-from-display")]
  public bool ExcludeFromDisplay = false;
}