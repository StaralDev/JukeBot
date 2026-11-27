using System.Diagnostics.CodeAnalysis;

namespace JukeBot.Data;

/// <summary>
/// Generic cache with an associated time limit.
/// </summary>
/// <typeparam name="KEY"></typeparam>
/// <typeparam name="VALUE"></typeparam>
/// <param name="duration">Max lifetime of an element (seconds)</param>
public class TimedCache<KEY, VALUE>(double duration)
{
  public double Duration { get; private set; } = duration;

  private readonly Dictionary<KEY, Timestamp<VALUE>> Body = [];

  public bool Try(KEY r, [MaybeNullWhen(false)] out VALUE v)
  {
    if (!Body.TryGetValue(r, out Timestamp<VALUE> found))
    {
      v = default;
      return false;
    }

    if (found.Description < DateTimeOffset.Now)
    {
      Body.Remove(r);
      v = default;
      return false;
    }

    v = found.Content;
    return true;
  }

  public bool Add(KEY r, VALUE v, double dur = -1)
  {
    if (Body.ContainsKey(r)) return false;

    dur = (dur < 0) ? Duration : dur;
    Body.Add(r, new(DateTimeOffset.Now.AddSeconds(dur), v));

    return true;
  }
}