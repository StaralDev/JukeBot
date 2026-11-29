using System.Diagnostics;
using JukeBot.Engine;

namespace JukeBot;

static class Program
{
  [STAThread]
  static void Main()
  {
    ApplicationConfiguration.Initialize();
    Application.Run(new MenuFrame());
    Manager.User.Save();
  }
}