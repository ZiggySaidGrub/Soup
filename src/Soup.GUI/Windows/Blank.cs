namespace Soup.GUI.Windows;

public class Blank(Core.Soup soup) : DearWindow(soup)
{
    public override string Name => "Blank";
    public override bool Debug => true;
    public override void SubmitUI() { }
}