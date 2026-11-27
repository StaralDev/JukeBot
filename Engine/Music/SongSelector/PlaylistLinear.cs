using JukeBot.Engine.Music.SongSelector;
using YoutubeExplode.Playlists;
using YoutubeExplode.Videos;

namespace JukeBot.Engine.Music.SongSelector;

public class PlaylistLinear(): ISongSelector
{
  public async Task FillAsync(string playlistId)
  {
    await foreach (var batch in Manager.Fetcher.Playlists.GetVideoBatchesAsync(playlistId))
    {
      foreach (var video in batch.Items)
      {
        Videos.Add(video);
      }
    }
  }

  public List<PlaylistVideo> Videos = [];
  private int Position = 0;

  public IVideo Extract()
  {
    if (Videos.Count == 0)
    {
      System.Diagnostics.Debug.WriteLine("Cannot extract a song from an empty playlist.");
      return null;
    }

    IVideo v = Videos[Position%Videos.Count];
    Position++;
    return v;
  }
}