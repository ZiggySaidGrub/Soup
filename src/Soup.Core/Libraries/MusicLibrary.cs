using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;

namespace Soup.Core.Libraries;

public class MusicLibrary
{
    public string LibraryPath;
    public string AlbumsPath;
    public string PlaylistsPath;

    public Dictionary<string, Album> Albums = [];
    public Dictionary<string, Song> Songs = [];
    public Dictionary<string, Playlist> Playlists = [];

    public MusicLibrary(Config config)
    {
        LibraryPath = config.LibraryPath;
        Directory.CreateDirectory(AlbumsPath = Path.Join(LibraryPath, "Albums"));
        Directory.CreateDirectory(PlaylistsPath = Path.Join(LibraryPath, "Playlists"));

        RefreshAll();
    }
    public void RefreshAll()
    {
        RefreshAlbums();
        RefreshPlaylists();
    }
    public void RefreshAlbums()
    {
        Albums.Clear();
        Songs.Clear();

        string[] albums = Directory.GetDirectories(AlbumsPath);
        foreach (string albumPath in albums)
        {
            DirectoryInfo albumDir = new DirectoryInfo(albumPath);
            Album album = null;
            FileInfo[] files = albumDir.GetFiles();
            foreach (FileInfo file in files)
            {
                if (file.Extension == ".syml") // Song Metadata
                {
                    var deserializer = new Deserializer();
                    Song song = deserializer.Deserialize<Song>(
                        File.ReadAllText(file.FullName)
                    );

                    if (!File.Exists(song.AudioPath) || song.UUID == "")
                    {
                        Console.Error.WriteLine($"Error loading song: {song.Name}!!");
                    }

                    Songs.Add(song.UUID, song);
                } else if (file.Extension == ".ayml") // Album Metadata
                {
                    if (album != null) continue; 

                    var deserializer = new Deserializer();
                    album = deserializer.Deserialize<Album>(
                        File.ReadAllText(file.FullName)
                    );

                    Albums.Add(album.UUID, album);
                }
            }

            album.GenerateReferences(this);
            foreach (Song song in album.Songs)
            {
                song.GenerateReferences(this);
            }
        }
    }
    public void RefreshPlaylists()
    {
        
    }
}