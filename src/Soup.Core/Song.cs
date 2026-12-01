using System.Collections.Generic;
using Soup.Core.Libraries;
using YamlDotNet.Serialization;

namespace Soup.Core;

[YamlSerializable]
public class Song
{
    public void GenerateReferences(Album album)
    {
        Album = album;
    }

    public string AudioPath { get; private set; } = "/home/grub/Downloads/Autumn Every Day - Jamie Paige.mp3"; // Test Song
    public string Name { get; private set; } = "Unnamed Song";
    public List<string> Artists = ["Nobody?!"];
    
    [YamlIgnore]
    public Album Album { get; private set; }
}