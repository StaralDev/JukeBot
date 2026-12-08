using System.Xml.Serialization;

public class GlobalData
{
  [XmlElement("exclude-from-display")]
  public bool ExcludeFromDisplay = false;
}