using System.Diagnostics;
using JukeBot.Engine;

public class Workspace
{
  static string LogDirectory;
  static string LogFile;

  public static void Refresh()
  {
    LogDirectory = Manager.Config.GetDirectory("Logs");
    Directory.CreateDirectory(LogDirectory);
    LogFile = Path.Combine(LogDirectory, "latest.log");

    if (File.Exists(LogFile)) File.Delete(LogFile);
  }

  #nullable enable
  public static void Print(object? what)
  #nullable disable
  {
    // TODO:
    // string n = what?.ToString() ?? "NULL";
    // File.AppendAllText(LogFile, n+Environment.NewLine);

    Debug.WriteLine(what);
  }
}