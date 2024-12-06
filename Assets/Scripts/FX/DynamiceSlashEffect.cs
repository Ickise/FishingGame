using UnityEngine;

public class DynamicSlashEffect : MonoBehaviour
{
    [Header("Line Renderer")] [SerializeField]
    private LineRenderer lineRenderer;

    [SerializeField] private float lineWidth = 0.5f;
    [SerializeField] private float trailDuration = 0.5f;
    [SerializeField] private int maxPoints = 20;

    private bool isDrawing;
    private float[] segmentLifetimes;

    private float elapsedTrailTime;

    private void Start()
    {
        lineRenderer.positionCount = 0;
        lineRenderer.startWidth = lineWidth;
        lineRenderer.endWidth = lineWidth;
        lineRenderer.enabled = false;

        segmentLifetimes = new float[maxPoints];
    }

    private void Update()
    {
        if (InputManager.instance.isSlicing)
        {
            if (!isDrawing)
            {
                StartDrawing();
            }

            UpdateLine();
        }
        else if (isDrawing)
        {
            StopDrawing();
        }

        UpdateTrailLifetime();
    }

    private void StartDrawing()
    {
        isDrawing = true;
        lineRenderer.enabled = true;
    }

    private void StopDrawing()
    {
        isDrawing = false;
    }

    private void UpdateLine()
    {
        Vector3 currentMousePosition = InputManager.instance.worldPosition;

        if (lineRenderer.positionCount == 0 ||
            Vector3.Distance(lineRenderer.GetPosition(lineRenderer.positionCount - 1), currentMousePosition) > 0.1f)
        {
            AddPointToLine(currentMousePosition);
        }
    }

    private void AddPointToLine(Vector3 point)
    {
        if (lineRenderer.positionCount >= maxPoints)
        {
            for (int i = 1; i < lineRenderer.positionCount; i++)
            {
                lineRenderer.SetPosition(i - 1, lineRenderer.GetPosition(i));
                segmentLifetimes[i - 1] = segmentLifetimes[i];
            }

            lineRenderer.positionCount--;
        }

        lineRenderer.positionCount++;
        lineRenderer.SetPosition(lineRenderer.positionCount - 1, point);
        segmentLifetimes[lineRenderer.positionCount - 1] = trailDuration;
    }

    private void UpdateTrailLifetime()
    {
        if (lineRenderer.positionCount > 0)
        {
            elapsedTrailTime += Time.deltaTime;

            for (int i = 0; i < lineRenderer.positionCount; i++)
            {
                segmentLifetimes[i] -= Time.deltaTime;
            }

            for (int i = 1; i < lineRenderer.positionCount; i++)
            {
                segmentLifetimes[i - 1] = segmentLifetimes[i];
            }

            if (elapsedTrailTime >= trailDuration)
            {
                ApplyFadeEffect();
            }

            if (segmentLifetimes.Length > 0 && segmentLifetimes[0] <= 0f)
            {
                OnFadeComplete();
            }
        }
    }


    private void ApplyFadeEffect()
    {
        Gradient gradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[Mathf.Min(lineRenderer.positionCount, 8)];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[Mathf.Min(lineRenderer.positionCount, 8)];

        for (int i = 0; i < colorKeys.Length; i++)
        {
            float segmentIndex = (float)i / lineRenderer.positionCount;
            float t = segmentLifetimes[i] / trailDuration;

            Color color = Color.white;

            colorKeys[i] = new GradientColorKey(color, segmentIndex);
            alphaKeys[i] = new GradientAlphaKey(Mathf.Clamp01(1 - t), segmentIndex);
        }

        gradient.SetKeys(colorKeys, alphaKeys);
        lineRenderer.colorGradient = gradient;

        bool allSegmentsFaded = true;
        foreach (float lifetime in segmentLifetimes)
        {
            if (lifetime < trailDuration)
            {
                allSegmentsFaded = false;
                break;
            }
        }

        if (allSegmentsFaded)
        {
            OnFadeComplete();
        }
    }

    private void OnFadeComplete()
    {
        lineRenderer.positionCount = 0;
        elapsedTrailTime = 0f;
    }
}