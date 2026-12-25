using JukeBot.Engine.Music.SongSelector;
using YoutubeExplode.Videos;
using JukeBot.Data;
using YoutubeExplode.Channels;
using JukeBot.Engine.Global;
using YoutubeExplode.Exceptions;

namespace JukeBot.Engine.Music;

public struct SongPresentationInfo
{
  public string Title { get; set; }
  public string Artist { get; set; }
  public string Cover { get; set; }
  public string Background { get; set; }
}

class Player
{
  private Dictionary<LinkInfo, ISongSelector> SelectorCache = [];
  private HashSet<LinkInfo> SelectorAttempts = [];

  private Dictionary<LinkInfo, Queue<Song>> SongCache = [];
  private HashSet<LinkInfo> SongCacheDelay = [];

  public const int MANIFEST_CACHE_DUR = 3600;
  public const int CHANNEL_CACHE_DUR = 3600*4;

  private bool SkipStarted = false;

  private TimedCache<string, Channel> ChannelCache = new(CHANNEL_CACHE_DUR);

  private Song Active;
  private LinkInfo Source;
  private RunSplit Current;

  private async Task RequestPlaylist(LinkInfo form)
  {
    if (SelectorAttempts.Contains(form)) return;
    SelectorAttempts.Add(form);

    ISongSelector a;
    if (form.Shuffle) a = new PlaylistShuffled();
    else a = new PlaylistLinear();
    await a.FillAsync(form.Link);
    SelectorCache.Add(form, a);

    // This is where we add cached songs that had to wait until a selector loaded
    if (SongCacheDelay.Remove(form)) 
    {
      Workspace.Print($"Player: (Background) '{form.Link}' has audio to preload...");
      _ = PreloadAudio(form);
    }
  }

  private async Task LoadWidgetInfo(IVideo v)
  {
    try
    {  
      if (!ChannelCache.Try(v.Url, out Channel chan))
      {
        Manager.WidgetLink.UpdateSongPresentation(new()
        {
          Title = v.Title,
          Artist = v.Author.ChannelTitle,
          Background = Source.Background switch
          {
            BackgroundKind.Split => Background.HashBackground(Current, v.Url),
            BackgroundKind.Thumbnail => v.Thumbnails[0]?.Url,
            _ => null,
          },
        });

        Workspace.Print($"Player: Waiting for channel image URL");
        chan = await Manager.Fetcher.Channels.GetAsync(v.Author.ChannelId);
        Workspace.Print($"Player: Recieved channel image URL");
      }
      else
      {
        Workspace.Print($"Player: Used cached channel image URL");
      }
      
      Manager.WidgetLink.UpdateSongPresentation(new()
      {
        Title = v.Title,
        Artist = v.Author.ChannelTitle,
        Cover = chan.Thumbnails[0]?.Url,
        Background = Source.Background switch
        {
          BackgroundKind.Split => Background.HashBackground(Current, v.Url),
          BackgroundKind.Thumbnail => v.Thumbnails[0]?.Url,
          BackgroundKind.Artist => chan.Thumbnails[0]?.Url,
          _ => null,
        },
      });
    }
    catch (Exception ex)
    {
      SetContextStatusError(ex);
    }
  }

  private async Task LoadSong(IVideo v, bool fade = true)
  {
    try
    { 
      Song next;
      if (SongCache.TryGetValue(Source, out Queue<Song> ls) && ls.Count > 0)
      {
        next = ls.Dequeue();
        v = next.Source;

        _ = LoadWidgetInfo(next.Source);
        Workspace.Print($"Player: Using preloaded song \"{v.Title}\"");
      }
      else
      {
        _ = LoadWidgetInfo(v);
        
        Workspace.Print($"Player: Attempting load song \"{v.Title}\"");
        next = await Song.Async(v);
      }

      Active?.OnFinished -= NextSong;
      Active?.Stop(fade);

      Active = next;
      Active.OnFinished += NextSong;
      Active.Start(fade);

      SkipStarted = false;
    }
    catch (Exception ex)
    {
      SetContextStatusError(ex);
    }
  }

  private async Task LoadPlaylist(LinkInfo form)
  {
    try
    {
      Workspace.Print($"Player: Waiting for requested playlist '{form.Link}'");
      await RequestPlaylist(form);
      Workspace.Print($"Player: Recieved requested playlist '{form.Link}'");

      _ = LoadSong(SelectorCache[form].Extract());
    }
    catch (Exception ex)
    {
      SetContextStatusError(ex);
    }
  }

  public void SetRadio(LinkInfo form)
  {
    Source = form;

    Workspace.Print($"Player: Radio input from '{form.Link}' playlist form; Shuffle: {form.Shuffle}.");
    if (SelectorCache.TryGetValue(form, out ISongSelector next))
      _ = LoadSong(next.Extract());
    else
      _ = LoadPlaylist(form);
  }

  public async Task PreloadRadio(LinkInfo form)
  {
    if (SelectorCache.ContainsKey(form))
    {
      Workspace.Print($"Player: (Background) Using cached preload for playlist '{form.Link}'");
      return;
    }
    else if (SelectorAttempts.Contains(form))
    {
      Workspace.Print($"Player: (Background) Already waiting for playlist '{form.Link}'; will not preload");
      return;
    }
    Workspace.Print($"Player: (Background) Waiting for preloaded playlist '{form.Link}'");
    await RequestPlaylist(form);
    Workspace.Print($"Player: (Background) Recieved preloaded playlist '{form.Link}'");
  }

  public async Task PreloadAudio(LinkInfo form)
  {
    try
    {
        
      if (SongCacheDelay.Contains(form)) return;
      Workspace.Print($"Player: (Background) Preloading song belonging to '{form.Link}'");
      
      // If the Selector has already been loaded, we're good and can add the new song
      // to the cache. If it isn't, that means we'll have to wait for it to be loaded
      // in order to add.

      // Basically just pass the job to somebody else.
      if (SelectorCache.TryGetValue(form, out ISongSelector s))
      {
        IVideo v = s.Extract();
        Workspace.Print($"Player: (Background) selector exists; preloading \"{v.Title}\" under queue '{form.Link}'");
        Song next = await Song.Async(v);
        if (!SongCache.TryGetValue(form, out Queue<Song> ls))
        {
          ls = new();
          SongCache.Add(form, ls);
        }
        ls.Enqueue(next);
      }
      else if (SelectorAttempts.Contains(form))
      {
        Workspace.Print("Player: (Background) selector does not exist yet; waiting to preload");
        SongCacheDelay.Add(form);
      }
    }
    catch (Exception ex)
    {
      SetContextStatusError(ex);
    }
  }

  public void Stop()
  {
    if (Active is not null)
    {
      Console.WriteLine($"Player: Stopping radio");
      Active.Stop();
      Active.OnFinished -= NextSong;
      Active = null;
    
      Manager.WidgetLink.UpdateSongPresentation(new());
    }
  }

  public void Reload()
  {
    ClearCache();
    Stop();
    if (Manager.Session.StateInfo == Game.State.World)
    {
      PlayFromSplit(Current);
    }
    else
    {
      PreloadStart();
    }
  }

  private async Task RunPreload(LinkInfo next)
  {
    await PreloadRadio(next);
    _ = PreloadAudio(next);
  }

  public void PreloadStart()
  {
    if (Manager.Config.Current.Splits.TryGetValue(RunSplit.Start, out LinkInfo val))
    {
      _ = RunPreload(val);
    }
  }

  private static bool GetNextSplit(int j, out LinkInfo next)
  {
    SortedList<RunSplit, LinkInfo> splits = Manager.Config.Current.Splits;
    for (int i = j+1; i < splits.Count; i++)
    {
      LinkInfo tr = splits.GetValueAtIndex(i);
      if (tr.Stop) continue;

      next = tr;
      return true;
    }

    next = default;
    return false;
  }

  public void PlayFromSplit(RunSplit s)
  {
    try
    {
      Current = s;
      SortedList<RunSplit, LinkInfo> splits = Manager.Config.Current.Splits;
      Console.WriteLine($"Player: Attempting set radio");
      if (splits.TryGetValue(s, out LinkInfo val))
      {
        if (val.Stop) Stop();
        else SetRadio(val);

        int nexti = splits.IndexOfKey(s);
        if (GetNextSplit(nexti, out LinkInfo next))
        {
          _ = RunPreload(next);
        }
      }
      else
      {
        Console.WriteLine($"Player: Split '{s}' is not included");
      }
    }
    catch (Exception ex)
    {
      SetContextStatusError(ex);
    }
  }

  private void SetContextStatusError(Exception ex)
  {
    if (ex is HttpRequestException a)
    {
      if (a.StatusCode == System.Net.HttpStatusCode.Forbidden)
      {
        Manager.MenuLink.SetStatus(new("403 Error: You are being throttled by YouTube. Please wait and refresh or restart the app.", "#ff9d00"));
      }
      else
      {
        Manager.MenuLink.SetStatus(new($"Failed to load song from: {a.Message}", "#ff0000"));
      }
    }
    else if (ex is VideoUnplayableException s)
    {
      Manager.MenuLink.SetStatus(new($"Warning: A video could not be played: {s.Message} [Try checking whether it is private or age restricted]", "#ffff00")); 
    }
    else
    {
      Manager.MenuLink.DisplayInternalError(ex.Message);
    }

    Workspace.Print($"Player: Exeption Reached: {ex.Message}");
  }

  private void NextSong(object s, EventArgs e)
  {
    Workspace.Print("Player: Finished! Going to next song...");
    NextSongRaw();
  }

  private void NextSongRaw()
  {
    if (Source is null || !Source.Loop) return;
    _ = LoadSong(SelectorCache[Source].Extract(), false);
  }

  public void Skip()
  {
    if (Active is null || SkipStarted) return;
    Workspace.Print("Player: Skipping");
    SkipStarted = true;
    Stop();
    NextSongRaw();
  }

  public void ClearCache()
  {
    SelectorCache.Clear();
    SelectorAttempts.Clear();
  }
}