using System;
using System.Collections.Generic;
using ImGuiNET;
using Soup.Core;

namespace Soup.GUI.Windows;

public class Playlists(Core.Soup soup) : DearWindow(soup)
{
    public override string Name => "Playlists";
    public override void SubmitUI()
    {
        ImGuiTableFlags flags = ImGuiTableFlags.RowBg | ImGuiTableFlags.Borders;
        if (ImGui.BeginTable("playlists", 1, flags))
        {
            foreach (KeyValuePair<string, Playlist> playlist in soup.DataManager.Library.Playlists)
            {
                ImGui.TableNextRow();
                ImGui.TableSetColumnIndex(0);

                if (ImGui.Button(playlist.Value.Name))
                {
                    soup.Player.SelectPlaylist(playlist.Value);
                }
            }
            ImGui.EndTable();
        }
    }
}