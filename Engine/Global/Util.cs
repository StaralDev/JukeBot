using System.Diagnostics.CodeAnalysis;

namespace JukeBot.Engine.Global;

class Util
{   
  #nullable enable
  public static T Or<T>(T? a, T backup) => (a is not null) ? a : backup;
  #nullable disable

  public static bool EnumGetNext<T>(T prev, [MaybeNullWhen(false)] out T found) where T: struct, Enum
  {
    T[] vals = Enum.GetValues<T>();
  
    int b = vals.IndexOf(prev);

    if (b == vals.Length) {
      found = default;
      return false;
    }

    found = vals[b+1];
    return true;
  }

  public static double SmoothStep(double a, double b, double t)
  {
    double x = Math.Clamp((t-a)/(b-a), 0, 1);
    return x*x*(3-2*x);
  }

  public static float SmoothStep(float a, float b, float t)
  {
    float x = Math.Clamp((t-a)/(b-a), 0, 1);
    return x*x*(3-2*x);
  }
}