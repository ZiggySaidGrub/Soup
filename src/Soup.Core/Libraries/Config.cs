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

    [YamlMember(Description = "Where your music library is stored. (Default: [DataPath]/Library/)")]
    public string LibraryPath;

    [YamlMember(Description = "How many folders deep to search when scanning a directory. (Default: 50)")]
    public int RecursionDepth = 50;
}