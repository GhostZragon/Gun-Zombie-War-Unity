using UnityEngine;
using UnityEngine.Pool;

public class DamageTextController : MonoBehaviour, IDamageTextService
{
    public static DamageTextController instance;

    [Header("References")]
    [SerializeField] private Canvas canvas;
    [SerializeField] private RectTransform container;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private DamageTextView prefab;
    [SerializeField] private DamageTextStyleConfig styleConfig;

    [Header("Pool Settings")]
    [SerializeField] private int defaultCapacity = 32;
    [SerializeField] private int maxPoolSize = 256;

    private ObjectPool<DamageTextView> pool;
    [SerializeField, Min(0)] private int prewarmCount = 32;

    [SerializeField] private bool isShowDamageText = true;

    private void Awake()
    {
        instance = this;

        pool = new ObjectPool<DamageTextView>(
            createFunc: CreateView,
            actionOnGet: OnGetView,
            actionOnRelease: OnReleaseView,
            actionOnDestroy: OnDestroyView,
            collectionCheck: true,
            defaultCapacity: defaultCapacity,
            maxSize: maxPoolSize
        );

        if(canvas == null)
        {
            canvas = GetComponentInParent<Canvas>();
        }
        if(container == null)
        {
            container = gameObject.GetComponent<RectTransform>();
        }
        if(worldCamera == null)
        {
            worldCamera = Camera.main;
        }
    }

    private void Start()
    {
        // PREVENT DROP FPS FIRST TIME CREATE DAMAGE TEXT
        var count = Mathf.Min(prewarmCount, maxPoolSize);
        var views = new DamageTextView[count];

        for (var i = 0; i < views.Length; i++)
        {
            views[i] = pool.Get();
        }

        foreach (var view in views)
        {
            pool.Release(view);
        }
    }

    public void CreateDamageText(DamageTextData data)
    {
        if (!isShowDamageText) return;

        if (!TryGetLocalPosition(data, out var position))
            return;

        DamageTextStyle? style = styleConfig != null ? styleConfig.GetStyle(data.Type) : null;
        var view = pool.Get();
        view.Init(position, data.Text, style);
    }

    private bool TryGetLocalPosition(
        DamageTextData data,
        out Vector2 localPosition)
    {
        var screenPosition = data.Position;

        if (data.Space == DamageTextSpace.World)
        {
            screenPosition = worldCamera.WorldToScreenPoint(
                data.Position
            );

            if (screenPosition.z <= 0f)
            {
                localPosition = default;
                return false;
            }
        }

        var uiCamera =
            canvas.renderMode == RenderMode.ScreenSpaceOverlay
                ? null
                : canvas.worldCamera;

        return RectTransformUtility
            .ScreenPointToLocalPointInRectangle(
                container,
                screenPosition,
                uiCamera,
                out localPosition
            );
    }

    private DamageTextView CreateView()
    {
        var view = Instantiate(prefab, container);

        view.Completed += ReleaseView;
        view.gameObject.SetActive(false);

        return view;
    }

    private void OnGetView(DamageTextView view)
    {
        view.gameObject.SetActive(true);
    }

    private void OnReleaseView(DamageTextView view)
    {
        view.gameObject.SetActive(false);
    }

    private void OnDestroyView(DamageTextView view)
    {
        view.Completed -= ReleaseView;

        Destroy(view.gameObject);
    }

    private void ReleaseView(DamageTextView view)
    {
        pool.Release(view);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            instance = null;
        }

        pool?.Dispose();
    }
}
