using System.Collections.Generic;
using ARPlitka.Shared.Geometry.Domain;
using ARPlitka.Shared.XR.Domain;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace ARPlitka.App.Runtime
{
    public sealed class PavingContourDrawingController : MonoBehaviour
    {
        private const float MinPointDistanceMeters = 0.06f;
        private const float SurfaceOffsetMeters = 0.004f;
        private const float TestTextureTileSizeMeters = 1.1f;
        private const string TestTextureResourceName = "TestPavingTexture";

        [SerializeField]
        private SurfaceSelectionController surfaceSelectionController;

        private readonly List<Vector3> _worldPoints = new List<Vector3>();
        private readonly List<MetricPoint2> _localPoints = new List<MetricPoint2>();
        private readonly List<int> _triangles = new List<int>();
        private readonly List<Vector2> _uvs = new List<Vector2>();
        private readonly List<GameObject> _pointMarkers = new List<GameObject>();

        private string _surfaceId;
        private LineRenderer _lineRenderer;
        private MeshFilter _meshFilter;
        private MeshRenderer _meshRenderer;
        private Mesh _mesh;
        private Text _statusText;
        private Material _pointMaterial;
        private Vector3 _planeOrigin;
        private Vector3 _planeNormal = Vector3.up;
        private Vector3 _planeAxisX = Vector3.right;
        private Vector3 _planeAxisY = Vector3.forward;
        private bool _isFinished;

        private void Awake()
        {
            if (surfaceSelectionController == null)
            {
                surfaceSelectionController = GetComponent<SurfaceSelectionController>();
            }

            EnsureRenderObjects();
            EnsureStatusOverlay();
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

        private void OnSurfaceSelected(XRSurface surface, XRRaycastHit hit)
        {
            if (surface.Kind != XRSurfaceKind.Horizontal || !hit.HasHit)
            {
                return;
            }

            if (string.IsNullOrEmpty(_surfaceId))
            {
                _surfaceId = surface.Id;
                ConfigurePlaneBasis(ToVector3(hit.WorldPoint), ToVector3(hit.WorldNormal));
            }

            AddPoint(ToVector3(hit.WorldPoint), ToVector3(hit.WorldNormal));
        }

        private void AddPoint(Vector3 point, Vector3 normal)
        {
            if (_isFinished)
            {
                return;
            }

            var normalizedNormal = normal.sqrMagnitude > 0.0001f ? normal.normalized : Vector3.up;
            point += normalizedNormal * SurfaceOffsetMeters;
            if (_worldPoints.Count > 0 &&
                Vector3.Distance(_worldPoints[_worldPoints.Count - 1], point) < MinPointDistanceMeters)
            {
                return;
            }

            if (_worldPoints.Count >= 3 &&
                Vector3.Distance(_worldPoints[0], point) < MinPointDistanceMeters)
            {
                UpdateVisuals();
                return;
            }

            _worldPoints.Add(point);
            AddPointMarker(point);
            RebuildLocalPoints();
            UpdateVisuals();
        }

        private void Clear()
        {
            _surfaceId = null;
            _isFinished = false;
            _worldPoints.Clear();
            _localPoints.Clear();
            _triangles.Clear();
            _uvs.Clear();
            ClearPointMarkers();
            UpdateVisuals();
        }

        private void UndoLastPoint()
        {
            if (_worldPoints.Count == 0)
            {
                return;
            }

            _isFinished = false;
            var lastMarkerIndex = _pointMarkers.Count - 1;
            if (lastMarkerIndex >= 0)
            {
                var marker = _pointMarkers[lastMarkerIndex];
                _pointMarkers.RemoveAt(lastMarkerIndex);
                if (marker != null)
                {
                    Destroy(marker);
                }
            }

            _worldPoints.RemoveAt(_worldPoints.Count - 1);
            RebuildLocalPoints();
            UpdateVisuals();
        }

        private void FinishContour()
        {
            if (_worldPoints.Count >= 3 && !PolygonMath.HasSelfIntersections(_localPoints))
            {
                _isFinished = true;
                UpdateVisuals();
            }
        }

        private void RebuildLocalPoints()
        {
            _localPoints.Clear();
            _uvs.Clear();
            if (_worldPoints.Count == 0)
            {
                return;
            }

            foreach (var point in _worldPoints)
            {
                var fromOrigin = point - _planeOrigin;
                var localPoint = new MetricPoint2(
                    Vector3.Dot(fromOrigin, _planeAxisX),
                    Vector3.Dot(fromOrigin, _planeAxisY));
                _localPoints.Add(localPoint);
                _uvs.Add(new Vector2(
                    localPoint.X / TestTextureTileSizeMeters,
                    localPoint.Y / TestTextureTileSizeMeters));
            }
        }

        private void UpdateVisuals()
        {
            _lineRenderer.positionCount = _worldPoints.Count;
            _lineRenderer.loop = _worldPoints.Count >= 3;
            for (var i = 0; i < _worldPoints.Count; i++)
            {
                _lineRenderer.SetPosition(i, _worldPoints[i]);
            }

            RebuildMesh();
            UpdateStatusText();
        }

        private void RebuildMesh()
        {
            _mesh.Clear();
            if (_worldPoints.Count < 3)
            {
                return;
            }

            if (!TryBuildEarClippingTriangles())
            {
                return;
            }

            _mesh.SetVertices(_worldPoints);
            _mesh.SetUVs(0, _uvs);
            _mesh.SetTriangles(_triangles, 0);
            _mesh.RecalculateNormals();
            _mesh.RecalculateBounds();
        }

        private bool TryBuildEarClippingTriangles()
        {
            _triangles.Clear();
            if (_localPoints.Count < 3 || PolygonMath.HasSelfIntersections(_localPoints))
            {
                return false;
            }

            var indices = new List<int>(_localPoints.Count);
            for (var i = 0; i < _localPoints.Count; i++)
            {
                indices.Add(i);
            }

            var isClockwise = SignedArea(_localPoints) < 0f;
            var guard = 0;
            while (indices.Count > 3 && guard < 500)
            {
                guard++;
                var earFound = false;
                for (var i = 0; i < indices.Count; i++)
                {
                    var previous = indices[(i - 1 + indices.Count) % indices.Count];
                    var current = indices[i];
                    var next = indices[(i + 1) % indices.Count];
                    if (!IsEar(previous, current, next, indices, isClockwise))
                    {
                        continue;
                    }

                    AddDoubleSidedTriangle(previous, current, next);
                    indices.RemoveAt(i);
                    earFound = true;
                    break;
                }

                if (!earFound)
                {
                    _triangles.Clear();
                    return false;
                }
            }

            if (indices.Count == 3)
            {
                AddDoubleSidedTriangle(indices[0], indices[1], indices[2]);
            }

            return _triangles.Count > 0;
        }

        private void AddDoubleSidedTriangle(int a, int b, int c)
        {
            _triangles.Add(a);
            _triangles.Add(b);
            _triangles.Add(c);
            _triangles.Add(a);
            _triangles.Add(c);
            _triangles.Add(b);
        }

        private void UpdateStatusText()
        {
            if (_statusText == null)
            {
                return;
            }

            if (_worldPoints.Count == 0)
            {
                _statusText.text = "Контур плитки: коснитесь найденной плоскости.";
                return;
            }

            var area = PolygonMath.CalculateAreaSquareMeters(_localPoints);
            var perimeter = PolygonMath.CalculatePerimeterMeters(_localPoints, close: _localPoints.Count >= 3);
            var intersections = PolygonMath.HasSelfIntersections(_localPoints) ? "\nЕсть пересечение линий" : string.Empty;
            var state = _isFinished ? "завершен" : "редактирование";
            _statusText.text = $"Контур плитки ({state}): точек {_worldPoints.Count}\nПлощадь: {area:0.00} м², периметр: {perimeter:0.00} м\nТекстура: 1.10 x 1.10 м{intersections}";
        }

        private void ConfigurePlaneBasis(Vector3 origin, Vector3 normal)
        {
            _planeOrigin = origin;
            _planeNormal = normal.sqrMagnitude > 0.0001f ? normal.normalized : Vector3.up;
            var cameraRight = Camera.main == null ? Vector3.right : Camera.main.transform.right;
            _planeAxisX = Vector3.ProjectOnPlane(cameraRight, _planeNormal);
            if (_planeAxisX.sqrMagnitude < 0.0001f)
            {
                _planeAxisX = Vector3.ProjectOnPlane(Vector3.right, _planeNormal);
            }

            if (_planeAxisX.sqrMagnitude < 0.0001f)
            {
                _planeAxisX = Vector3.ProjectOnPlane(Vector3.forward, _planeNormal);
            }

            _planeAxisX.Normalize();
            _planeAxisY = Vector3.Cross(_planeNormal, _planeAxisX).normalized;
        }

        private bool IsEar(int previous, int current, int next, List<int> polygonIndices, bool isClockwise)
        {
            var a = _localPoints[previous];
            var b = _localPoints[current];
            var c = _localPoints[next];
            if (!IsConvex(a, b, c, isClockwise))
            {
                return false;
            }

            foreach (var pointIndex in polygonIndices)
            {
                if (pointIndex == previous || pointIndex == current || pointIndex == next)
                {
                    continue;
                }

                if (PointInTriangle(_localPoints[pointIndex], a, b, c))
                {
                    return false;
                }
            }

            return true;
        }

        private static bool IsConvex(MetricPoint2 a, MetricPoint2 b, MetricPoint2 c, bool isClockwise)
        {
            var cross = Cross(a, b, c);
            return isClockwise ? cross < -0.0001f : cross > 0.0001f;
        }

        private static bool PointInTriangle(MetricPoint2 point, MetricPoint2 a, MetricPoint2 b, MetricPoint2 c)
        {
            var d1 = Cross(point, a, b);
            var d2 = Cross(point, b, c);
            var d3 = Cross(point, c, a);
            var hasNegative = d1 < 0f || d2 < 0f || d3 < 0f;
            var hasPositive = d1 > 0f || d2 > 0f || d3 > 0f;
            return !(hasNegative && hasPositive);
        }

        private static float SignedArea(IReadOnlyList<MetricPoint2> points)
        {
            var area = 0f;
            for (var i = 0; i < points.Count; i++)
            {
                var current = points[i];
                var next = points[(i + 1) % points.Count];
                area += current.X * next.Y - next.X * current.Y;
            }

            return area * 0.5f;
        }

        private static float Cross(MetricPoint2 a, MetricPoint2 b, MetricPoint2 c)
        {
            return (b.X - a.X) * (c.Y - a.Y) - (b.Y - a.Y) * (c.X - a.X);
        }

        private void EnsureRenderObjects()
        {
            var contourObject = new GameObject("Paving Contour");
            contourObject.transform.position = Vector3.zero;
            contourObject.transform.rotation = Quaternion.identity;
            contourObject.transform.localScale = Vector3.one;

            _lineRenderer = contourObject.AddComponent<LineRenderer>();
            _lineRenderer.sharedMaterial = CreateMaterial(new Color(1f, 0.86f, 0.1f, 0.95f));
            _lineRenderer.widthMultiplier = 0.024f;
            _lineRenderer.useWorldSpace = true;
            _lineRenderer.loop = false;

            _meshFilter = contourObject.AddComponent<MeshFilter>();
            _meshRenderer = contourObject.AddComponent<MeshRenderer>();
            _meshRenderer.sharedMaterial = CreateFillMaterial();
            _mesh = new Mesh { name = "Paving Contour Mesh" };
            _meshFilter.sharedMesh = _mesh;
            _pointMaterial = CreateMaterial(new Color(0.84f, 0.66f, 0.42f, 1f));
        }

        private void EnsureStatusOverlay()
        {
            EnsureEventSystem();
            var canvasObject = new GameObject("Paving Contour Canvas");
            canvasObject.transform.SetParent(transform, false);

            var canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = short.MaxValue - 2;

            var scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1080f, 1920f);

            var panelObject = new GameObject("Panel");
            panelObject.transform.SetParent(canvasObject.transform, false);
            var panel = panelObject.AddComponent<Image>();
            panel.color = new Color(0f, 0f, 0f, 0.45f);
            var panelTransform = panel.GetComponent<RectTransform>();
            panelTransform.anchorMin = new Vector2(0f, 0f);
            panelTransform.anchorMax = new Vector2(1f, 0f);
            panelTransform.pivot = new Vector2(0.5f, 0f);
            panelTransform.anchoredPosition = Vector2.zero;
            panelTransform.sizeDelta = new Vector2(0f, 230f);

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(panelObject.transform, false);
            _statusText = textObject.AddComponent<Text>();
            _statusText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _statusText.fontSize = 28;
            _statusText.color = Color.white;
            _statusText.alignment = TextAnchor.UpperLeft;
            _statusText.horizontalOverflow = HorizontalWrapMode.Wrap;
            _statusText.verticalOverflow = VerticalWrapMode.Overflow;

            var textTransform = _statusText.GetComponent<RectTransform>();
            textTransform.anchorMin = Vector2.zero;
            textTransform.anchorMax = new Vector2(1f, 0.62f);
            textTransform.offsetMin = new Vector2(28f, 12f);
            textTransform.offsetMax = new Vector2(-28f, -18f);
            CreateButton(panelObject.transform, "Undo", new Vector2(0.02f, 0.66f), new Vector2(0.31f, 0.94f), UndoLastPoint);
            CreateButton(panelObject.transform, "Clear", new Vector2(0.355f, 0.66f), new Vector2(0.645f, 0.94f), Clear);
            CreateButton(panelObject.transform, "Finish", new Vector2(0.69f, 0.66f), new Vector2(0.98f, 0.94f), FinishContour);
            UpdateStatusText();
        }

        private static void EnsureEventSystem()
        {
            if (EventSystem.current != null)
            {
                return;
            }

            var eventSystemObject = new GameObject("EventSystem");
            eventSystemObject.AddComponent<EventSystem>();
            eventSystemObject.AddComponent<StandaloneInputModule>();
        }

        private static void CreateButton(
            Transform parent,
            string label,
            Vector2 anchorMin,
            Vector2 anchorMax,
            UnityEngine.Events.UnityAction onClick)
        {
            var buttonObject = new GameObject(label);
            buttonObject.transform.SetParent(parent, false);
            var image = buttonObject.AddComponent<Image>();
            image.color = new Color(0.84f, 0.66f, 0.42f, 0.92f);

            var button = buttonObject.AddComponent<Button>();
            button.targetGraphic = image;
            button.onClick.AddListener(onClick);

            var rectTransform = button.GetComponent<RectTransform>();
            rectTransform.anchorMin = anchorMin;
            rectTransform.anchorMax = anchorMax;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;

            var textObject = new GameObject("Text");
            textObject.transform.SetParent(buttonObject.transform, false);
            var text = textObject.AddComponent<Text>();
            text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            text.fontSize = 30;
            text.color = Color.black;
            text.alignment = TextAnchor.MiddleCenter;
            text.text = label;

            var textTransform = text.GetComponent<RectTransform>();
            textTransform.anchorMin = Vector2.zero;
            textTransform.anchorMax = Vector2.one;
            textTransform.offsetMin = Vector2.zero;
            textTransform.offsetMax = Vector2.zero;
        }

        private static Material CreateMaterial(Color color)
        {
            var shader = Shader.Find("Sprites/Default") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard");
            var material = new Material(shader)
            {
                color = color,
                renderQueue = (int)UnityEngine.Rendering.RenderQueue.Transparent
            };
            return material;
        }

        private static Material CreateFillMaterial()
        {
            var material = CreateMaterial(new Color(1f, 1f, 1f, 0.88f));
            var texture = Resources.Load<Texture2D>(TestTextureResourceName);
            if (texture == null)
            {
                material.color = new Color(1f, 0.75f, 0.15f, 0.32f);
                return material;
            }

            texture.wrapMode = TextureWrapMode.Repeat;
            texture.filterMode = FilterMode.Bilinear;
            material.mainTexture = texture;
            return material;
        }

        private void AddPointMarker(Vector3 point)
        {
            var marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = $"Paving Point {_pointMarkers.Count + 1}";
            marker.transform.position = point;
            marker.transform.localScale = Vector3.one * 0.045f;

            var collider = marker.GetComponent<Collider>();
            if (collider != null)
            {
                Destroy(collider);
            }

            var renderer = marker.GetComponent<MeshRenderer>();
            if (renderer != null)
            {
                renderer.sharedMaterial = _pointMaterial;
            }

            _pointMarkers.Add(marker);
        }

        private void ClearPointMarkers()
        {
            foreach (var marker in _pointMarkers)
            {
                if (marker != null)
                {
                    Destroy(marker);
                }
            }

            _pointMarkers.Clear();
        }

        private static Vector3 ToVector3(MetricPoint3 point)
        {
            return new Vector3(point.X, point.Y, point.Z);
        }
    }
}
