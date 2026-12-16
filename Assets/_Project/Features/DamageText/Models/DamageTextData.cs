using UnityEngine;

public readonly struct DamageTextData
{
    public Vector3 Position { get; }
    public string Text { get; }
    public DamageTextSpace Space { get; }
    public DamageType Type { get; }

    private DamageTextData(Vector3 position, string text, DamageTextSpace space, DamageType type)
    {
        Position = position;
        Text = text;
        Space = space;
        Type = type;
    }

    public static DamageTextData FromWorld(Vector3 position, string text, DamageType type = DamageType.Normal)
    {
        return new DamageTextData(position, text, DamageTextSpace.World, type);
    }

    public static DamageTextData FromScreen(Vector2 position, string text, DamageType type = DamageType.Normal)
    {
        return new DamageTextData(position, text, DamageTextSpace.Screen, type);
    }
}
