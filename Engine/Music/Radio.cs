using JukeBot.Data;
using NAudio.Dsp;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;

namespace JukeBot.Engine.Music;

public class Radio
{
  public const int SampleTransformLength = 1024;
  public static int SampleM { get; private set; } = (int)Math.Log(SampleTransformLength, 2.0f);

  private const int AnalysisBufferLength = SampleTransformLength * 8;
  private static readonly float[] HannWindow = CreateHannWindow();

  private readonly float[] AnalysisBuffer = new float[AnalysisBufferLength];
  private readonly AutoResetEvent AnalysisSignal = new(false);
  private readonly Thread AnalysisThread;
  private long AnalysisWritePosition;
  private long AnalysisReadPosition;

  private int WriterPosition = 0;
  private Complex[] VolumeTotal = new Complex[SampleTransformLength];

  private float[] Magnitudes = new float[SampleTransformLength];
  public float[] LatestMagnitudes { get; private set; } = new float[SampleTransformLength];

  public bool Paused { get; private set; } = false;

  private List<Song> Source = new();
  private WaveOut Audio = new();

  private MixingSampleProvider Mixer = new(WaveFormat.CreateIeeeFloatWaveFormat(44100, 2));
  public WaveFormat WaveFormat => Mixer.WaveFormat;

  public Radio()
  {
    Mixer.ReadFully = true;

    AnalysisThread = new Thread(ProcessAnalysisQueue)
    {
      IsBackground = true,
      Priority = ThreadPriority.BelowNormal,
      Name = "JukeBot audio analysis"
    };

    Audio.Init(new SampleTapProvider(Mixer, CaptureSamples));
    AnalysisThread.Start();
    Audio.Play();
  }

  public event EventHandler OnWaveUpdate;

  public static float ToDecibalScale(float p) => 20.0f * (float)Math.Log10(Math.Max(p, 1e-6f));

  public void Add(Song a)
  {
    Mixer.AddMixerInput(a.MixSample);
    Source.Add(a);

    Workspace.Print($"Radio: Initialized song '{a.Source.Title}'. Reader Format: {a.Reader.WaveFormat}, VolumeSampleProvider Format {a.MixSample.WaveFormat}. (Radio/MixingSampleProvider Format: {WaveFormat})");
  }

  public void Remove(Song a)
  {
    Mixer.RemoveMixerInput(a.MixSample);
    Source.Remove(a);
  }

  public void Clear()
  {
    Mixer.RemoveAllMixerInputs();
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

  private void CaptureSamples(ReadOnlySpan<float> samples)
  {
    long wp = AnalysisWritePosition;
    long read = Volatile.Read(ref AnalysisReadPosition);

    for (int i = 0; i + 1 < samples.Length; i += 2)
    {
      if (wp - read >= AnalysisBufferLength)
      {
        read = Volatile.Read(ref AnalysisReadPosition);
        if (wp - read >= AnalysisBufferLength) continue;
      }

      AnalysisBuffer[(int)(wp & (AnalysisBufferLength - 1))] = (samples[i] + samples[i + 1]) * 0.5f;
      wp++;
    }

    if (wp != AnalysisWritePosition)
    {
      Volatile.Write(ref AnalysisWritePosition, wp);
      AnalysisSignal.Set();
    }
  }

  private void ProcessAnalysisQueue()
  {
    long read = 0;
    while (true)
    {
      AnalysisSignal.WaitOne();
      long wp = Volatile.Read(ref AnalysisWritePosition);

      while (read < wp)
      {
        float sample = AnalysisBuffer[(int)(read & (AnalysisBufferLength - 1))];
        VolumeTotal[WriterPosition].X = sample * HannWindow[WriterPosition];
        VolumeTotal[WriterPosition].Y = 0;

        WriterPosition++;
        read++;

        if (WriterPosition >= SampleTransformLength)
        {
          WriterPosition = 0;
          UpdateWave();
        }
      }

      Volatile.Write(ref AnalysisReadPosition, read);
    }
  }

  private void UpdateWave()
  {
    FastFourierTransform.FFT(true, SampleM, VolumeTotal);

    for (int i = 0; i < SampleTransformLength/2; i++)
    {
      float x = VolumeTotal[i].X;
      float y = VolumeTotal[i].Y;

      Magnitudes[i] = (float)Math.Sqrt(x*x + y*y);
    }

    lock (LatestMagnitudes) Magnitudes.CopyTo(LatestMagnitudes);
    OnWaveUpdate?.Invoke(this, default);
  }

  private static float[] CreateHannWindow()
  {
    float[] win = new float[SampleTransformLength];
    for (int i = 0; i < win.Length; i++)
    {
      win[i] = (float)FastFourierTransform.HannWindow(i, SampleTransformLength);
    }

    return win;
  }

  public List<float> GetGroupWaveMagnitudes(int groups, float bottom = -60, float top = -6, int frequencyUsage = 1024/2)
  {
    List<float> final = [];
    int start = 1;

    for (int group = 0; group < groups; group++)
    {
      int end = frequencyUsage;
      if (group < groups - 1)
      {
        int logarithmicEnd = (int)Math.Round(Math.Pow(frequencyUsage, (group + 1d) / groups));
        int minimumEnd = start + 1;
        int maximumEnd = frequencyUsage - (groups - group - 1);
        end = Math.Clamp(logarithmicEnd, minimumEnd, maximumEnd);
      }

      float peak = 0;
      for (int bin = start; bin < end; bin++)
      {
        peak = Math.Max(peak, LatestMagnitudes[bin]);
      }

      start = end;

      float magnitude = peak*4;
      float loud = ToDecibalScale(magnitude);
      float phase = Math.Clamp((loud - bottom) / (top - bottom), 0, 1);
      final.Add(Audio.Volume <= 0 ? 0 : phase);
    }

    return final;
  }

  public void Unpause()
  {
    Paused = false;
    Audio.Play();
  }
}