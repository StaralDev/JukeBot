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
    Print($"Workspace: Log file initialized at '{LogFile}'");
  }

  #nullable enable
  public static void Print(object? what)
  #nullable disable
  {
    try
    {
      string when = DateTime.Now.ToString("HH:mm:ss.fff");
      string n = what?.ToString() ?? "NULL";
      File.AppendAllText(LogFile, $"[{when}] \t{n}\n");
    }
    catch (Exception ex)
    {
      Debug.WriteLine($"Workspace: PRINT FAILED: {ex.Message}");
    }

    Debug.WriteLine(what);
  }
}