using JukeBot.Engine.Game;
using JukeBot.Engine.Global;

namespace JukeBot.Engine.Music;

public class Background
{
  private static int SimpleHash(string to)
  {
    int n = 27391;
    foreach (char c in to) { n += c; }
    return n;
  }

  public static string HashBackground(RunSplit kind, string name)
  {
    #nullable enable
    List<string>? selection = kind switch
    {
      RunSplit.Barter => ["route", "shiny"],
      RunSplit.Bastion => ["approach", "far"],
      RunSplit.Crying => ["hunt", "held"],
      RunSplit.Dragon => ["egg", "kill", "lights"],
      RunSplit.End => ["distance", "faith", "observation"],
      RunSplit.Fortress => ["assault", "front"],
      RunSplit.Iron => ["golem", "source"],
      RunSplit.Lava => ["portal", "well"],
      RunSplit.Nether => ["crimson", "enderman", "hills"],
      RunSplit.Obsidian => ["down", "mistake"],
      RunSplit.Pickaxe => ["dust", "house"],
      RunSplit.Rod => ["drop"],
      RunSplit.Searching => ["aquapolis", "famillear", "measure"],
      RunSplit.Start => ["grass", "hole", "life", "ship"],
      _ => null,
    };
    #nullable disable

    if (selection is null) return "";
    int i = SimpleHash(name) % selection.Count;

    return $"https://appassets.local/Resources/Backgrounds/{kind}/{selection[i]}.png";
  }
}