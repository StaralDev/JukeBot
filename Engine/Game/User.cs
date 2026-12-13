using System.Diagnostics;
using System.Xml;
using System.Xml.Serialization;
using JukeBot.Data;

namespace JukeBot.Engine.Game;

public class User: IDisposable
{
  private string DataPath => Path.Combine(Manager.Config.GetDirectory("Data"), "User.xml");
  private readonly XmlSerializer Serializer = new(typeof(DataGroup));

  private System.Threading.Timer SavePoller;
  private readonly XmlWriterSettings Settings = new()
  {
    Indent = true,
  };

  private void StartSaveCycle()
  {
    SavePoller = new((e) => AutoSave(), null, TimeSpan.FromMinutes(5), TimeSpan.FromMinutes(5));
  }

  public void Initialize(DataGroup from)
  {
    MenuFrame.Active.ExcludeFromDisplay = from.Global.ExcludeFromDisplay;
    Manager.Config.Selection = from.Selection;
    if (from.Current != -1) Manager.Config.Current = Manager.Config.Selection[from.Current];

    Manager.MenuLink.SetInstance(Manager.Config.Selection, from.Current);
    StartSaveCycle();
  }

  public DataGroup Load()
  {
    if (!File.Exists(DataPath)) return default;
    StringReader reader = new(File.ReadAllText(DataPath));
    return (DataGroup)Serializer.Deserialize(reader);
  }

  public void Save()
  {
    Workspace.Print("User: Saving configuration");
    SaveRaw();
  }

  private void AutoSave()
  {
    Workspace.Print("User: Auto-saving");
    SaveRaw();
  }

  private void SaveRaw()
  {
    int c = Manager.Config.Selection.IndexOf(Manager.Config.Current);

    DataGroup data = new() {
      Selection = Manager.Config.Selection,
      Current = c,
      Global = new()
      {
        ExcludeFromDisplay = MenuFrame.Active.ExcludeFromDisplay,
      }
    };

    StringWriter writer = new();
    XmlWriter xml = XmlWriter.Create(writer, Settings);

    Serializer.Serialize(xml, data);

    Directory.CreateDirectory(Manager.Config.GetDirectory("Data"));
    File.WriteAllText(DataPath, writer.ToString());
  }

  public void Dispose()
  {
    SavePoller.Dispose();
  }
}