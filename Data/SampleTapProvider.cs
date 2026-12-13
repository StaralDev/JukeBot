using NAudio.Wave;

namespace JukeBot.Data;

public delegate void SampleTapHandler(ReadOnlySpan<float> samples);

public class SampleTapProvider(ISampleProvider source, SampleTapHandler tap): ISampleProvider
{
  private readonly ISampleProvider Source = source;
  private readonly SampleTapHandler Tap = tap;

  public WaveFormat WaveFormat => Source.WaveFormat;

  public int Read(float[] buffer, int offset, int count)
  {
    int samplesRead = Source.Read(buffer.AsSpan(offset, count));
    Tap(buffer.AsSpan(offset, samplesRead));
    return samplesRead;
  }

  public int Read(Span<float> buffer)
  {
    int samplesRead = Source.Read(buffer);
    Tap(buffer[..samplesRead]);
    return samplesRead;
  }
}
