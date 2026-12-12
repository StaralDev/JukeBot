using System.Xml.Serialization;
using JukeBot.Engine;
using WindowsInput.Native;

namespace JukeBot.Data;

public class KeyInfo
{
  [XmlAttribute("key")]
  public Keys Key = Keys.None;

  [XmlAttribute("shift")]
  public bool Shift = false;
  [XmlAttribute("alt")]
  public bool Alt = false;
  [XmlAttribute("control")]
  public bool Control = false;

  public KeyInfo() {}
  public KeyInfo(KeyEventArgs e)
  {
    Key = e.KeyCode;
    Shift = e.Shift;
    Alt = e.Alt;
    Control = e.Control;
  }

  public KeyInfo(Keys key, bool shift, bool alt, bool control)
  {
    Key = key;
    Shift = shift;
    Alt = alt;
    Control = control;
  }

  public VirtualKeyCode VirtualKey()
  {
    return (VirtualKeyCode)Key;
  }

  public List<VirtualKeyCode> VirtualModifiers()
  {
    List<VirtualKeyCode> a = [];
    if (Shift) a.Add(VirtualKeyCode.SHIFT);
    if (Alt) a.Add(VirtualKeyCode.MENU);
    if (Control) a.Add(VirtualKeyCode.CONTROL);
    return a;
  }

  public bool Valid()
  {
    return Key != Keys.None;
  }

  public bool Fire()
  {
    if (!Valid()) return false;
    Workspace.Print($"KeyInfo: Firing virtual key '{this}'");
    Manager.Input.Keyboard.ModifiedKeyStroke(VirtualModifiers(), VirtualKey());
    return true;
  }

  public override string ToString()
  {
    if (!Valid()) return "No Key";
    return $"{(Control ? "Ctrl + " : "")}{(Alt ? "Alt + " : "")}{(Shift ? "Shift + " : "")}{Key}";
  }
}