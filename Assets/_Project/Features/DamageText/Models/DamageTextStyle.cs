using System;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

[Serializable]
public struct DamageTextStyle
{
    public Color Color;
    [FormerlySerializedAs("customFont")] public TMP_FontAsset CustomFont;

    public DamageTextStyle(Color color)
    {
        Color = color;
        CustomFont = null;
    }
}
