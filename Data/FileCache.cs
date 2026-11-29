using System.Collections;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using YoutubeExplode.Videos;

namespace JukeBot.Data;

/// <summary>
/// Stores files and deletes old ones when the cache fills up; session safe.
/// </summary>
public class FileCache
{
  public string Origin { get; private set; }
  public string Saved { get; private set; }
  public string Full { get; private set; }

  private List<string> Recency;

  public long Size { get; private set; }
  public long Max { get; private set; }

  public FileCache(string origin, string saved = "Saved", long maxs = 100_000_000)
  {
    Origin = origin;
    Saved = saved;
    Max = maxs;
    Size = 0;

    Full = Path.Combine(origin, saved);

    UpdateRecency();
  }

  public string PathFromId(string id)
  {
    return Path.Combine(Full, Path.ChangeExtension(id, "mp4"));
  }

  public bool Try(string id)
  {
    return File.Exists(PathFromId(id));
  }

  public bool Add(string id, string oldp)
  {
    string p = PathFromId(id);
    FileInfo oldf = new(oldp);

    Workspace.Print($"FileCache: {Size:N0}+{oldf.Length:N0} = {Size+oldf.Length:N0} > {Max:N0}: {Size + oldf.Length > Max}");
    if (Size + oldf.Length > Max)
    {
      // Older DateTimes are earlier in the list
      foreach (var a in Recency)
      {
        if (a == p) return false;
        if (!File.Exists(a))
        {
          // This only really happens when something has been
          // deleted inappropriately

          // But just to be safe (if the user deletes their JukeBot
          // folder or something), we'll try it again after updating
          // the state of the program.
          UpdateRecency();
          return Add(id, oldp);
        }

        Size -= new FileInfo(a).Length;
        File.Delete(a);

        if (Size + oldf.Length <= Max) break;
        // Eagle-eyed code-readers may spot that I let you create a
        // file even if this never actually resolves to true.

        // It just becomes a one-element cache :,)
      }
    } 

    Workspace.Print($"FileCache: Moved '{oldp}' to '{p}'");
    File.Move(oldp, p);

    UpdateRecency();
    return true;
  }

  public void UpdateRecency()
  {
    Directory.CreateDirectory(Full);
    string[] all = Directory.GetFiles(Full);

    Size = 0;
    Recency = [];

    foreach (string f in all)
    {
      FileInfo inf = new(f);

      Recency.Add(f);
      Size += inf.Length;
    }

    Recency.Sort((a, b) =>
    {
      int r = new FileInfo(a).LastAccessTime.CompareTo(new FileInfo(b).LastAccessTime);
      if (r != 0) return r;
      return string.Compare(a, b, comparisonType: StringComparison.OrdinalIgnoreCase); 
    });
  }
}