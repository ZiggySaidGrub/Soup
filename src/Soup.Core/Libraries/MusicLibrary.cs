using System.IO;

namespace Soup.Core.Libraries;

public class MusicLibrary
{
    public string LibraryPath;
    public string AlbumsPath;
    public string PlaylistsPath;
    public MusicLibrary(Config config)
    {
        LibraryPath = config.LibraryPath;
        Directory.CreateDirectory(AlbumsPath = Path.Join(LibraryPath, "Albums"));
        Directory.CreateDirectory(PlaylistsPath = Path.Join(LibraryPath, "Playlists"));
    }
}