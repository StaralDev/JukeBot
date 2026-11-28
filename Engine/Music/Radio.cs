using System.Diagnostics;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace JukeBot.Engine.Music;

public class Radio
{
  public bool Paused { get; private set; } = false;

  private List<Song> Source = new();
  private WaveOut Audio = new();

  private MixingSampleProvider Sample = new(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
  public WaveFormat WaveFormat => Sample.WaveFormat;

  public Radio()
  {
    Sample.ReadFully = true;

    Audio.Init(Sample);
    Audio.Play();
  }

  public void Add(Song a)
  {
    Sample.AddMixerInput(a.MixSample);
    Source.Add(a);

    Debug.WriteLine($"Radio: Initialized song '{a.Source.Title}'. Reader Format: {a.Reader.WaveFormat}, VolumeSampleProvider Format {a.MixSample.WaveFormat}. (Radio/MixingSampleProvider Format: {Sample.WaveFormat})");
  }

  public void Remove(Song a)
  {
    Sample.RemoveMixerInput(a.MixSample);
    Source.Remove(a);
  }

  public void Clear()
  {
    Sample.RemoveAllMixerInputs();
    Source.Clear();
  }

  public void SetPlaying(bool playing)
  {
    Paused = !playing;
    if (playing) Unpause(); else Pause();
  }

  public void Pause()
  {
    Paused = true;
    Audio.Pause();
  }

  public void Unpause()
  {
    Paused = false;
    Audio.Play();
  }
}