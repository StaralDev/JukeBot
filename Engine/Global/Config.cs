using JukeBot.Data;
using JukeBot.Engine.Game;
using JukeBot.Engine.Music;

namespace JukeBot.Engine.Global;

public enum RunSplit: uint
{
  Start,
  Iron,
  Pickaxe,
  Lava,
  Nether,
  Barter,
  Bastion,
  Loot,
  Obsidian,
  Crying,
  Fortress,
  Rod,
  Searching,
  Stronghold,
  End,
  Dragon,
  Credits,

  Seed,
  Cheats,
}

public enum BackgroundKind: uint
{
  Split,
  Thumbnail,
  Artist,
}

public class SplitDisplay(string n, string id)
{
  public string Name = n;
  public string Id = id;
}

public class LinkInfo(string l, bool sh, BackgroundKind b)
{
  public string Link = l;
  public bool Shuffle = sh;
  public BackgroundKind Background = b;
}

public class Config
{
  public string Root = "";

  public string DirectoryBase { get; private set; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "JukeBot");
  public string GetDirectory(string n) => Path.Combine(DirectoryBase, n);

  public Dictionary<RunSplit, SplitDisplay> SplitInfo { get; private set; } = new()
  {
    [RunSplit.Start] = new("Start", "automatic"),
    [RunSplit.Iron] = new("Obtain Iron Ingot", "rsg.obtain_iron_ingot"),
    [RunSplit.Pickaxe] = new("Obtain Iron Pickaxe", "rsg.obtain_iron_pickaxe"),
    [RunSplit.Lava] = new("Obtain Lava Bucket", "rsg.obtain_lava_bucket"),
    [RunSplit.Nether] = new("Enter Nether", "rsg.enter_nether"),
    [RunSplit.Barter] = new("Distract Piglin", "rsg.distract_piglin"),
    [RunSplit.Bastion] = new("Enter Bastion", "rsg.enter_bastion"),
    [RunSplit.Loot] = new("Loot Bastion", "rsg.loot_bastion"),
    [RunSplit.Obsidian] = new("Obtain Obsidian", "rsg.obtain_obsidian"),
    [RunSplit.Crying] = new("Obtain Crying Obsidian", "rsg.obtain_crying_obsidian"),
    [RunSplit.Fortress] = new("Enter Fortress", "rsg.enter_fortress"),
    [RunSplit.Rod] = new("Obtain Blaze Rod", "rsg.obtain_blaze_rod"),
    [RunSplit.Searching] = new("Searching", "rsg.first_portal"),
    [RunSplit.Stronghold] = new("Enter Stronghold", "rsg.enter_stronghold"),
    [RunSplit.End] = new("Enter End", "rsg.enter_end"),
    [RunSplit.Dragon] = new("Kill Dragon", "rsg.kill_dragon"),
    [RunSplit.Credits] = new("Credits", "rsg.credits"),

    [RunSplit.Seed] = new("View Seed", "common.view_seed"),
    [RunSplit.Cheats] = new("Enable Cheats", "common.enable_cheats"),
  };

  private const string TEST_PLAYLIST = "https://youtube.com/playlist?list=PLNHlsqvHbaoGweLQDycbD_7mwyw_v87Yi&si=eJIdgw-bNxrtJ_3f";
  private const string TEST_BEATLES = "https://www.youtube.com/watch?v=7uQuX1sOYk4&list=PLYq_mcte9NvDA2Xi5Qjl1DrH5LuDKDlAI";
  private const string TEST_SHORT = "https://www.youtube.com/watch?v=OIqyfozr1IU&list=PLd9KQ5PtN3Vg";
  
  public Instance Current { get; set; } = new()
  {
    FadeTime = 4,
    Volume = 0.2,
    ExcludeFromCapture = false,
    AnimatedBackgrounds = true,
    Splits = new() {
      [RunSplit.Start] = new(TEST_PLAYLIST, true, BackgroundKind.Split),
      [RunSplit.Nether] = new(TEST_BEATLES, true, BackgroundKind.Split),
      [RunSplit.Bastion] = new(TEST_BEATLES, true, BackgroundKind.Split),
      [RunSplit.Fortress] = new(TEST_BEATLES, true, BackgroundKind.Split),
      [RunSplit.Searching] = new(TEST_PLAYLIST, true, BackgroundKind.Split),
      [RunSplit.Stronghold] = new(TEST_PLAYLIST, true, BackgroundKind.Split),
      [RunSplit.End] = new(TEST_PLAYLIST, true, BackgroundKind.Split),
    },
  };
}
