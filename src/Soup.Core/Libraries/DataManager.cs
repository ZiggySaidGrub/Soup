using System;
using System.IO;
using YamlDotNet.Serialization;

namespace Soup.Core.Libraries;

public class DataManager
{
    public string DataPath;
    public Config Config;
    public MusicLibrary Library;
    public DataManager()
    {
        var baseDataFolder = Environment.GetFolderPath(
            Environment.SpecialFolder.LocalApplicationData,
            Environment.SpecialFolderOption.Create
        );

        DataPath = Path.Combine(baseDataFolder, "Soup");
        Directory.CreateDirectory(DataPath);

        if (!File.Exists(Path.Join(DataPath, "config.yaml")))
        {
            Config = new Config(this);
        } else
        {
            var deserializer = new Deserializer();
            Config = deserializer.Deserialize<Config>(
                File.ReadAllText(Path.Join(DataPath, "config.yaml"))
            );
        }

        var serializer = new Serializer();
        string yamlString = serializer.Serialize(Config);

        File.WriteAllText(
            Path.Join(DataPath, "config.yaml"),
            yamlString
        );

        Library = new MusicLibrary(Config);
    }
}