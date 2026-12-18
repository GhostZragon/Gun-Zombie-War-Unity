using System;

/// <summary>Use a sealed type with a private parameterless constructor.</summary>
public abstract class Singleton<T> where T : Singleton<T>
{
    private static readonly Lazy<T> Shared = new Lazy<T>(() => (T)Activator.CreateInstance(typeof(T), true));

    public static T Instance => Shared.Value;
}
