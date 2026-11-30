using System.IO;
using YamlDotNet.Serialization;

namespace Soup.Core.Libraries;

[YamlSerializable]
public class Config
{
    public Config() { }
    public Config(DataManager manager)
    {
        // Default Settings
        LibraryPath = Path.Join(manager.DataPath, "Library");
    }
    public string LibraryPath;
}