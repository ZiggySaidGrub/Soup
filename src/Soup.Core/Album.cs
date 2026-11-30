using System.Collections.Generic;
using Soup.Core.Libraries;
using YamlDotNet.Serialization;

namespace Soup.Core;

[YamlSerializable]
public class Album
{
    public void GenerateReferences(MusicLibrary library)
    {
        Songs.Clear();
        foreach (string songUUID in SongUUIDs)
        {
            Songs.Add(library.Songs[songUUID]);
        }
    }

    public string UUID { get; private set; } = "";

    public string Name { get; private set; } = "Unnamed Album";
    public List<string> Artists = ["Nobody?!"];

    [YamlIgnore]
    public List<Song> Songs { get; private set; } = [];
    public List<string> SongUUIDs { get; private set; }
}