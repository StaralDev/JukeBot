namespace JukeBot.Data;

/// <summary>
/// Associates an arbitrary object (content) with a moment in time (description).
/// </summary>
/// <typeparam name="T"></typeparam>
/// <param name="when">Description of time to associate</param>
/// <param name="what">Arbitrary content</param>
class Timestamp<T>(DateTimeOffset when, T what)
{
  public DateTimeOffset Description = when;
  public T Content = what;
}