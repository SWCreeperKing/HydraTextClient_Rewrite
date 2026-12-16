using System;
using System.Collections.Generic;
using Godot;
using HydraTextClient.Scripts.Controllers;

namespace HydraTextClient.Scripts.Utilities;

public partial class Utilities : TabContainer
{
    [Export] private PackedScene SlotUtilScene;
    [Export] private Control InventoryContainer;
    private Dictionary<string, SlotUtility> UtilityPages = [];

    public override void _Ready()
    {
        ConnectionController.OnClientConnection += (name, _, _) => CallDeferred("OpenPage", name);
        ConnectionController.OnClientRemoved += (name, _, _) => CallDeferred("ClosePage", name);
    }

    public void OpenPage(string name)
    {
        try
        {
            var client = ConnectionController.GetClient(name);
            var page = UtilityPages[name] = SlotUtilScene.Instantiate<SlotUtility>();
            page.SetupPlayer(client);
            page.Name = name;
            InventoryContainer.AddChild(page);
        }
        catch (Exception e) { MainController.ShowError(e); }
    }

    public void ClosePage(string name)
    {
        try
        {
            if (!UtilityPages.Remove(name, out var page)) return;
            InventoryContainer.RemoveChild(page);
            page.QueueFree();
        }
        catch (Exception e) { MainController.ShowError(e); }
    }
}