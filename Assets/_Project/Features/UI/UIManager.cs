using System;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class UIManager : MonoSingleton<UIManager>
{
    public static UIManager instance => Instance;

    [SerializeField] private ConfigUI config;
    [SerializeField] private RectTransform viewRoot;

    public ConfigUI Config => config;

    protected override bool PersistAcrossScenes => true;

    private readonly Dictionary<Type, UIViewBase> instances = new Dictionary<Type, UIViewBase>();

    internal void HideGameplay()
    {
        if (instances.TryGetValue(typeof(UIGameplayView), out var view) && view)
            view.Hide(true);
    }

    public T Get<T>() where T : UIViewBase
    {
        Type type = typeof(T);
        if (!instances.TryGetValue(type, out var view) || view == null)
        {
            Transform root = viewRoot != null ? viewRoot : transform;
            view = root.GetComponentInChildren<T>(true);
            if (view == null)
            {
                if (config == null)
                    throw new InvalidOperationException($"Assign ConfigUI to {name} before opening {type.Name}.");

                view = Instantiate(config.GetPrefab<T>(), root, false);
                view.Hide();
            }

            instances[type] = view;
        }

        return (T)view;
    }
}
