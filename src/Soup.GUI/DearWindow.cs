namespace Soup.GUI;

public abstract class DearWindow(Core.Soup soup)
{
    public bool Open = false;
    
    protected Core.Soup soup = soup; 

    public abstract string Name { get; }
    public virtual bool Debug => false;
    public abstract void SubmitUI();
}

public abstract class DearWindowNoWindow(Core.Soup soup) : DearWindow(soup) { }