using UnityEngine;

public abstract class MonoSingleton<T> : MonoBehaviour where T : MonoSingleton<T>
{
    public static T Instance { get; private set; }

    protected virtual bool PersistAcrossScenes => false;

    protected void Awake()
    {
        if (Instance != null && Instance != this)
        {
            enabled = false;
            Destroy(this);
            return;
        }

        Instance = (T)this;
        if (PersistAcrossScenes)
        {
            DontDestroyOnLoad(gameObject);
        }

        OnSingletonAwake();
    }

    protected void OnDestroy()
    {
        if (Instance != this)
        {
            return;
        }

        Instance = null;
        OnSingletonDestroyed();
    }

    protected virtual void OnSingletonAwake() { }
    protected virtual void OnSingletonDestroyed() { }
}
