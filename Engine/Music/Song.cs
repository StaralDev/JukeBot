using System.Diagnostics;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using YoutubeExplode.Videos;
using YoutubeExplode.Converter;
using JukeBot.Engine.Global;

namespace JukeBot.Engine.Music;

public class Song: IDisposable
{
  public bool Playing { get; private set; } = false;
  public IVideo Source { get; private set; }

  public MediaFoundationReader Reader;
  private string Location;

  public VolumeSampleProvider MixSample { get; private set; }
  private ISampleProvider BaseSample;
  private ISampleProvider RestructuredSample;

  private readonly Stopwatch InwardsTracker = new();
  private readonly Stopwatch OutwardsTracker = new();

  private long LastRead = 0;
  private uint LastReadCount = 0;
  private static readonly uint LastReadMax = 50;
  private bool Finished = false;

  private bool UseFadeIn = true;
  private bool UseFadeOut = true;
  private bool Ending = false;

  private System.Threading.Timer UpdatePoller;

  public double InwardsAlpha => GetInwardsAlpha();
  public double OutwardsAlpha => GetOutwardsAlpha();

  private double GetInwardsAlpha() {
    if (!UseFadeIn) return 1;
    return Math.Clamp(InwardsTracker.Elapsed.TotalSeconds/Manager.Config.Current.FadeTime, 0, 1);
  }

  private double GetOutwardsAlpha() 
  { 
    if (!UseFadeOut) return 0;
    return Math.Clamp(1-(OutwardsTracker.Elapsed.TotalSeconds/Manager.Config.Current.FadeTime), 0, 1);
  }

  public Song() {}
  public Song(IVideo source)
  {
    _ = Init(source);
  }

  public static async Task<Song> Async(IVideo source)
  {
    Song b = new();
    await b.Init(source);
    return b;
  }

  private async Task Init(IVideo source)
  {
    Source = source;

    if (Manager.AudioCache.Try(source.Id))
    {
      Workspace.Print($"Song (\"{Source.Title}\"): Using cached audio download");
    }
    else
    {
      string temploc = Path.ChangeExtension(Path.GetTempFileName(), "mp4");

      Workspace.Print($"Song (\"{Source.Title}\"): Waiting for audio download");
      await Manager.Fetcher.Videos.DownloadAsync(source.Id, temploc, o => o.SetContainer("mp3").SetPreset(ConversionPreset.UltraFast));
      Workspace.Print($"Song (\"{Source.Title}\"): Recieved audio download");
      
      Manager.AudioCache.Add(source.Id, temploc);
    }
    
    Location = Manager.AudioCache.PathFromId(source.Id);

    Reader = new MediaFoundationReader(Location);
    BaseSample = Reader.ToSampleProvider();

    WaveFormat targetFormat = Manager.Radio.WaveFormat;
    bool mustReformat = targetFormat.SampleRate != BaseSample.WaveFormat.SampleRate 
      || targetFormat.Channels != BaseSample.WaveFormat.Channels;
    RestructuredSample = mustReformat ? new WdlResamplingSampleProvider(BaseSample, targetFormat.SampleRate) : BaseSample;

    MixSample = new(RestructuredSample);

    InwardsTracker.Reset();
    OutwardsTracker.Reset();

    InwardsTracker.Start();
    OutwardsTracker.Stop();

    UpdatePoller = new((e) => Update(), null, TimeSpan.FromMilliseconds(0), TimeSpan.FromMilliseconds(16));
  }

  private void FadeIn()
  {
    InwardsTracker.Reset();
    InwardsTracker.Start();
  }

  private void FadeOut()
  {
    OutwardsTracker.Reset();
    OutwardsTracker.Start();
  }

  const float VOLUME_MODIFIER = 0.3f;
  private double GetVolume()
  {
    return VOLUME_MODIFIER * Manager.Config.Current.Volume * InwardsAlpha * OutwardsAlpha;
  }

  private void Update()
  {
    MixSample.Volume = (float)GetVolume();
    if (OutwardsAlpha <= 0 && Ending) End();
    else if (Reader.CurrentTime >= Reader.TotalTime) Finish();

    if (Reader.Position == LastRead && LastRead != 0 && !Finished && !Manager.Radio.Paused)
    {
      LastReadCount++;
      if (LastReadCount >= LastReadMax) Finish();
    }
    else
    {
      LastReadCount = 0;
      LastRead = Reader.Position;
    }
  }

  public event EventHandler OnFinished;
  private void Finish()
  {
    if (Finished) return;
    Finished = true;

    Workspace.Print($"Song ('{Source.Title}'): Finishing");
    OnFinished?.Invoke(this, default);
  }

  public void Start(bool fadeIn = true)
  {
    UseFadeIn = fadeIn;
    Playing = true;

    Workspace.Print($"Song ('{Source.Title}'): Started track");
    OutwardsTracker.Reset();
    OutwardsTracker.Stop();
 
    FadeIn();
    Manager.Radio.Add(this);
  }

  public void Stop(bool fadeOut = true)
  {
    Workspace.Print($"Song ('{Source.Title}'): Stopped track");
    UseFadeOut = fadeOut;
    Ending = true;
    FadeOut();
  }

  public void End()
  {
    Manager.Radio.Remove(this);
    Dispose();
  }

  public void Dispose()
  {
    Reader.Dispose();
    UpdatePoller.Dispose();
  }
}