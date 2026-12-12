using System.Diagnostics;
using JukeBot.Engine;
using JukeBot.Engine.Game;

namespace JukeBot;

static class Program
{
  public static User User { get; private set; }

  [STAThread]
  static void Main()
  {
    ApplicationConfiguration.Initialize();
    Application.Run(new MenuFrame());
  }
}