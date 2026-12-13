using Dalamud.Bindings.ImGui;
using Dalamud.Interface.Components;
using Dalamud.Interface.Utility.Raii;
using Newtonsoft.Json.Linq;
using System;
using System.IO;

namespace Navmesh;

public class Config
{
    private const int _version = 1;

    public bool AutoLoadNavmesh = true;
    public bool EnableDTR = true;
    public bool ShowQueryStatusInDTR = true;
    public bool AlignCameraToMovement;
    public float AlignCameraHeight = -15;
    public bool ShowWaypoints;
    public bool ForceShowGameCollision;
    public bool CancelMoveOnUserInput;
    public bool StopOnStuck = false;
    public float StuckTolerance = 0.05f;
    public int StuckTimeoutMs = 500;
    public bool RetryOnStuck = true;
    public float RandomnessMultiplier = 1f;
    public int BuildMaxCores = 1;

    private static readonly int realMaxCores = Environment.ProcessorCount;

    public event Action? Modified;

    public void NotifyModified() => Modified?.Invoke();

    public void Draw()
    {
        if (ImGui.Checkbox(TcLoc.L("Automatically load/build navigation data when changing zones"), ref AutoLoadNavmesh))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Enable DTR bar"), ref EnableDTR))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Show detailed query status in DTR"), ref ShowQueryStatusInDTR))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Align camera to movement direction"), ref AlignCameraToMovement))
            NotifyModified();
        using (ImRaii.Disabled(!AlignCameraToMovement))
        {
            ImGui.SetNextItemWidth(200);
            if (ImGui.SliderFloat(TcLoc.L("Camera height (degrees)"), ref AlignCameraHeight, -75, 75))
                NotifyModified();
        }
        if (ImGui.Checkbox(TcLoc.L("Show active waypoints"), ref ShowWaypoints))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Always visualize game collision"), ref ForceShowGameCollision))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Cancel current path on player movement input"), ref CancelMoveOnUserInput))
            NotifyModified();
        if (ImGui.Checkbox(TcLoc.L("Stop pathing when stuck"), ref StopOnStuck))
            NotifyModified();

        ImGui.SetNextItemWidth(200);
        if (ImGui.SliderInt(TcLoc.L("Max cores used during mesh build"), ref BuildMaxCores, -8, realMaxCores))
            NotifyModified();
        ImGuiComponents.HelpMarker(TcLoc.T("0 = use all available; positive number = use that many cores; negative number = leave that many cores idle"));

        if (StopOnStuck)
        {
            if (ImGui.SliderFloat(TcLoc.L("Stuck tolerance (yalms/second)"), ref StuckTolerance, 0.5f, 3f))
                NotifyModified();
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(TcLoc.T("The minimum distance the object must move each frame to avoid being considered stuck."));

            if (ImGui.SliderInt(TcLoc.L("Stuck timeout (ms)"), ref StuckTimeoutMs, 100, 10_000))
                NotifyModified();
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(TcLoc.T("How long you can remain under the stuck threshold before stopping."));

            if (ImGui.Checkbox(TcLoc.L("Retry pathing after stop"), ref RetryOnStuck))
                NotifyModified();
            if (ImGui.IsItemHovered())
                ImGui.SetTooltip(TcLoc.T("If enabled, the agent will attempt to re-path after being considered stuck."));
        }

        ImGui.SetNextItemWidth(200);
        if (ImGui.SliderFloat(TcLoc.L("Randomness Multiplier"), ref RandomnessMultiplier, 0f, 1.0f, "%.2f"))
            NotifyModified();
    }

    public void Save(FileInfo file)
    {
        try
        {
            JObject jContents = new()
            {
                { "Version", _version },
                { "Payload", JObject.FromObject(this) }
            };
            File.WriteAllText(file.FullName, jContents.ToString());
        }
        catch (Exception e)
        {
            Service.Log.Error($"Failed to save config to {file.FullName}: {e}");
        }
    }

    public void Load(FileInfo file)
    {
        try
        {
            var contents = File.ReadAllText(file.FullName);
            var json = JObject.Parse(contents);
            var version = (int?)json["Version"] ?? 0;
            if (json["Payload"] is JObject payload)
            {
                payload = ConvertConfig(payload, version);
                var thisType = GetType();
                foreach (var (f, data) in payload)
                {
                    var thisField = thisType.GetField(f);
                    if (thisField != null)
                    {
                        var value = data?.ToObject(thisField.FieldType);
                        if (value != null)
                        {
                            thisField.SetValue(this, value);
                        }
                    }
                }
            }
        }
        catch (Exception e)
        {
            Service.Log.Error($"Failed to load config from {file.FullName}: {e}");
        }
    }

    private static JObject ConvertConfig(JObject payload, int version)
    {
        return payload;
    }
}
