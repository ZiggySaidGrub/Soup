using System.Collections.Generic;
using Soup.Core.Libraries;
using YamlDotNet.Serialization;

namespace Soup.Core;

[YamlSerializable]
public class Album
{
    public void GenerateReferences()
    {
        foreach (Song song in Songs.Values)
        {
            song.GenerateReferences(this);
        }
    }

    public string UUID { get; private set; } = "";

    public string Name { get; private set; } = "Unnamed Album";
    public List<string> Artists = ["Nobody?!"];

    public OrderedDictionary<string, Song> Songs { get; private set; } = [];
}