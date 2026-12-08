namespace Soup.GUI.Windows;

public class BlankNoWindow(Core.Soup soup) : DearWindowNoWindow(soup)
{
    public override string Name => "Blank No Window";
    public override bool Debug => true;
    public override void SubmitUI() { }
}