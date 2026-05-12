using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARPlitka.App.Runtime
{
    public sealed class ARGuidanceOverlay : MonoBehaviour
    {
        private const float FirstScanSeconds = 6f;
        private const float AutoHideSeconds = 45f;

        [SerializeField]
        private SurfaceSelectionController surfaceSelectionController;

        private Text _text;
        private float _startedAt;
        private bool _surfaceSelected;

        private void Awake()
        {
            if (surfaceSelectionController == null)
            {
                surfaceSelectionController = GetComponent<SurfaceSelectionController>();
            }

            _startedAt = Time.unscaledTime;
            EnsureCanvas();
        }

        private void OnEnable()
        {
            if (surfaceSelectionController != null)
            {
                surfaceSelectionController.SurfaceSelected += OnSurfaceSelected;
            }
        }

        private void OnDisable()
        {
            if (surfaceSelectionController != null)
            {
                surfaceSelectionController.SurfaceSelected -= OnSurfaceSelected;
            }
        }

        private void Update()
        {
            if (_text == null || _surfaceSelected)
            {
                return;
            }

            var elapsed = Time.unscaledTime - _startedAt;
            if (elapsed > AutoHideSeconds)
            {
                Hide();
                return;
            }

            var planeCount = FindFirstObjectByType<ARPlaneManager>()?.trackables.count ?? 0;
            if (planeCount == 0 || elapsed < FirstScanSeconds)
            {
                _text.text = "Медленно наведите камеру на пол или стену.\nДвигайте телефон из стороны в сторону.";
                return;
            }

            _text.text = "Плоскость найдена.\nКоснитесь поверхности, чтобы выбрать ее.";
        }

        private void OnSurfaceSelected(ARPlitka.Shared.XR.Domain.XRSurface surface, ARPlitka.Shared.XR.Domain.XRRaycastHit hit)
        {
            _surfaceSelected = true;
            Hide();
        }

        private void Hide()
        {
            if (_text != null)
            {
                _text.transform.parent.gameObject.SetActive(false);
            }
        }

        private void EnsureCanvas()
        {
            var canvasObject = new GameObject("AR Guidance Canvas");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 1;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            var panelObject = new GameObject("Panel");
            panelObject.transform.SetParent(canvasObject.transform, false);
            var panel = panelObject.AddComponent<Image>();
            panel.color = new Color(0f, 0f, 0f, 0.55f);
            var panelTransform = panel.GetComponent<RectTransform>();
            panelTransform.anchorMin = new Vector2(0f, 1f);
            panelTransform.anchorMax = new Vector2(1f, 1f);
            panelTransform.pivot = new Vector2(0.5f, 1f);
            panelTransform.anchoredPosition = new Vector2(0f, -540f);
            panelTransform.sizeDelta = new Vector2(0f, 150f);

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(panelObject.transform, false);
            _text = textObject.AddComponent<Text>();
            _text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _text.fontSize = 30;
            _text.color = Color.white;
            _text.alignment = TextAnchor.UpperLeft;
            _text.horizontalOverflow = HorizontalWrapMode.Wrap;
            _text.verticalOverflow = VerticalWrapMode.Overflow;

            var textTransform = _text.GetComponent<RectTransform>();
            textTransform.anchorMin = Vector2.zero;
            textTransform.anchorMax = Vector2.one;
            textTransform.offsetMin = new Vector2(28f, 18f);
            textTransform.offsetMax = new Vector2(-28f, -18f);
        }
    }
}
