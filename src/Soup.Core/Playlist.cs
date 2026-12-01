using System.Collections.Generic;
using Soup.Core.Libraries;
using YamlDotNet.Serialization;

namespace Soup.Core;

[YamlSerializable]
public class Playlist
{
    public void GenerateReferences(MusicLibrary library)
    {
        Songs.Clear();

        foreach (string uuid in AlbumUUIDs)
        {
            foreach (Song song in library.Albums[uuid].Songs.Values)
            {
                Songs.Add(song);
            }
        }
        foreach (KeyValuePair<string, string> uuid in SongUUIDs)
        {
            Songs.Add(library.Albums[uuid.Key].Songs[uuid.Value]);
        }
    }

    public string UUID {  get; private set; } = "";

    public string Name { get; private set; } = "Unnamed Playlist";

    [YamlIgnore]
    public List<Song> Songs { get; private set; } = [];

    public List<string> AlbumUUIDs { get; private set; } = [];
    public OrderedDictionary<string, string> SongUUIDs { get; private set; } = [];
}