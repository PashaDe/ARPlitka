using System.Text;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;

namespace ARPlitka.App.Runtime
{
    public sealed class ARDiagnosticsOverlay : MonoBehaviour
    {
        private const float AutoHideSeconds = 20f;

        private readonly StringBuilder _builder = new StringBuilder(512);
        private Text _text;
        private GameObject _panelObject;
        private float _startedAt;

        private void Awake()
        {
            _startedAt = Time.unscaledTime;
            EnsureCanvas();
            Debug.Log("AR diagnostics overlay started.");
        }

        private void Update()
        {
            if (_text == null)
            {
                EnsureCanvas();
            }

            if (_text == null)
            {
                return;
            }

            if (Time.unscaledTime - _startedAt > AutoHideSeconds)
            {
                _panelObject.SetActive(false);
                enabled = false;
                return;
            }

            _builder.Clear();
            _builder.AppendLine($"ARSession.state: {ARSession.state}");
            _builder.AppendLine($"NotTrackingReason: {ARSession.notTrackingReason}");
            _builder.AppendLine($"ARSession: {Found<ARSession>()}");
            _builder.AppendLine($"ARPlaneManager: {Found<ARPlaneManager>()}");
            _builder.AppendLine($"ARRaycastManager: {Found<ARRaycastManager>()}");
            _builder.AppendLine($"Camera permission: {HasCameraPermission()}");

            _text.text = _builder.ToString();
        }

        private void EnsureCanvas()
        {
            var canvasObject = new GameObject("AR Diagnostics Canvas");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            canvasObject.AddComponent<GraphicRaycaster>();

            _panelObject = new GameObject("Panel");
            _panelObject.transform.SetParent(canvasObject.transform, false);
            var panel = _panelObject.AddComponent<Image>();
            panel.color = new Color(0f, 0f, 0f, 0.5f);
            var panelTransform = panel.GetComponent<RectTransform>();
            panelTransform.anchorMin = new Vector2(0f, 1f);
            panelTransform.anchorMax = new Vector2(0.72f, 1f);
            panelTransform.pivot = new Vector2(0.5f, 1f);
            panelTransform.anchoredPosition = Vector2.zero;
            panelTransform.sizeDelta = new Vector2(0f, 230f);

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(_panelObject.transform, false);
            _text = textObject.AddComponent<Text>();
            _text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _text.fontSize = 22;
            _text.color = Color.white;
            _text.alignment = TextAnchor.UpperLeft;
            _text.horizontalOverflow = HorizontalWrapMode.Wrap;
            _text.verticalOverflow = VerticalWrapMode.Overflow;

            var textTransform = _text.GetComponent<RectTransform>();
            textTransform.anchorMin = Vector2.zero;
            textTransform.anchorMax = Vector2.one;
            textTransform.offsetMin = new Vector2(28f, 24f);
            textTransform.offsetMax = new Vector2(-28f, -24f);
        }

        private static string Found<T>() where T : Object
        {
            var component = FindFirstObjectByType<T>();
            return component == null ? "missing" : "ok";
        }

        private static string HasCameraPermission()
        {
#if UNITY_ANDROID && !UNITY_EDITOR
            try
            {
                using var unityPlayer = new AndroidJavaClass("com.unity3d.player.UnityPlayer");
                using var activity = unityPlayer.GetStatic<AndroidJavaObject>("currentActivity");
                return activity.Call<int>("checkSelfPermission", "android.permission.CAMERA") == 0
                    ? "granted"
                    : "denied";
            }
            catch (AndroidJavaException exception)
            {
                return $"check failed: {exception.GetType().Name}";
            }
#else
            return "not Android";
#endif
        }
    }
}
