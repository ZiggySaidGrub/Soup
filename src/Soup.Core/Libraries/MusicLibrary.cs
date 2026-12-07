using System;
using System.Collections.Generic;
using System.IO;
using YamlDotNet.Serialization;

namespace Soup.Core.Libraries;

public class MusicLibrary
{
    private Config config;

    public string LibraryPath;
    public string AlbumsPath;
    public string PlaylistsPath;

    public Dictionary<string, Album> Albums = [];
    public Dictionary<string, Playlist> Playlists = [];

    public MusicLibrary(Config config)
    {
        this.config = config;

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

        void searchDir(DirectoryInfo info, int depth)
        {
            if (depth > config.RecursionDepth) return;
            
            FileInfo[] files = info.GetFiles();
            foreach (FileInfo file in files)
            {
                if (file.Extension != ".ayml") continue;

                using StreamReader r = file.OpenText();
                var deserializer = new Deserializer();
                Album album = deserializer.Deserialize<Album>(r);

                Albums.Add(album.UUID, album);
                album.GenerateReferences();
            }

            DirectoryInfo[] subDirs = info.GetDirectories();
            foreach (DirectoryInfo dir in subDirs)
            {
                searchDir(dir, depth + 1);
            }
        }

        searchDir(new DirectoryInfo(AlbumsPath), 0);
    }
    public void RefreshPlaylists()
    {
        Playlists.Clear();

        void searchDir(DirectoryInfo info, int depth)
        {
            if (depth > config.RecursionDepth) return;

            FileInfo[] files = info.GetFiles();
            foreach (FileInfo file in files)
            {
                if (file.Extension != ".pyml") continue;

                using StreamReader r = file.OpenText();
                var deserializer = new Deserializer();
                Playlist playlist = deserializer.Deserialize<Playlist>(r);

                Playlists.Add(playlist.UUID, playlist);
                playlist.GenerateReferences(this);
            }

            DirectoryInfo[] subDirs = info.GetDirectories();
            foreach (DirectoryInfo dir in subDirs)
            {
                searchDir(dir, depth + 1);
            }
        }

        searchDir(new DirectoryInfo(PlaylistsPath), 0);
    }
}