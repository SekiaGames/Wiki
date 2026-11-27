using Godot;
using System.Collections.Generic;
using WorldEditor.Game;
using WorldEditor.Game.Generated;

public static class Lighting
{
    public static bool Ready { get; private set; }
    public static string Family { get; private set; } = "DNCLordaeron";
    public static readonly List<string> Families = new();

    static SceneLighting _lighting;

    public static void Load()
    {
        Families.Clear();
        foreach (string family in DayNight.Environments.Keys) Families.Add(family);
        Families.Sort();

        Ready = Families.Count > 0;
        if (!DayNight.Environments.ContainsKey(Family) && Families.Count > 0) Family = Families[0];
        _lighting = null;
    }

    public static void SetFamily(string family)
    {
        if (!DayNight.Environments.ContainsKey(family)) return;

        Family = family;
        _lighting = null;
    }

    public static void Sample(float hour, out Vector3 direction, out Vector3 color, out Vector3 ambient)
    {
        SceneLight light = SceneLight.Fallback;
        if (Ready)
        {
            _lighting ??= SceneLighting.Load(Family, hour);
            _lighting.Update(hour);
            light = _lighting.Units;
        }

        direction = light.Direction;
        color = light.DiffuseColor * light.DiffuseIntensity;
        ambient = light.AmbientColor * light.AmbientIntensity;
    }
}
