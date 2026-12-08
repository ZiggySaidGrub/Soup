using System;
using System.Collections.Generic;
using System.Linq;

namespace Soup.Core;

public enum ShuffleMode
{
    Ordered,
    BagShuffle,
    Random
}

public class SongQueue
{
    public bool RefillQueue = true;

    public LinkedList<Song> Queue = [];
    public LinkedList<Song> BackQueue = [];
    public Song Current;
    public Song Next()
    {
        if (RefillQueue && Queue.Count <= 0)
        {
            FromPlaylist(Playlist, ShuffleMode);
        }

        if (Current != null) BackQueue.AddLast(Current);
        Current = Queue.First.Value;
        Queue.RemoveFirst();
        return Current;
    }
    public bool CanGoNext()
    {
        if (!RefillQueue) return Queue.Count > 0;

        return Playlist != null;
    }
    public Song Back()
    {
        if (Current != null) Queue.AddFirst(Current);
        Current = BackQueue.Last.Value;
        BackQueue.RemoveLast();
        return Current;
    }
    public bool CanGoBack()
    {
        return BackQueue.Count > 0;
    }

    public void Clear()
    {
        Queue.Clear();
        BackQueue.Clear();
        Current = null;
    }

    public Playlist Playlist;
    public ShuffleMode ShuffleMode = ShuffleMode.Ordered;
    public void FromPlaylist(Playlist playlist, ShuffleMode shuffleMode)
    {
        Playlist = playlist;
        ShuffleMode = shuffleMode;
        
        var r = new Random();
        switch (shuffleMode)
        {
            case ShuffleMode.Ordered:
                foreach (Song song in playlist.Songs)
                {
                    Queue.AddLast(song);
                }
                break;
            case ShuffleMode.BagShuffle:
                Song[] songs = playlist.Songs.ToArray();
                r.Shuffle(songs);
                foreach (Song song in songs)
                {
                    Queue.AddLast(song);
                }
                break;
            case ShuffleMode.Random:
                var index = r.Next(playlist.Songs.Count);
                Queue.AddLast(playlist.Songs[index]);
                break;
        }
    }
}