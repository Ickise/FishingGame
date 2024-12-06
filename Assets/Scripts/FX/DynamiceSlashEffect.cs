using UnityEngine;

public class DynamicSlashEffect : MonoBehaviour
{
    [Header("Line Renderer")]
    [SerializeField] private LineRenderer lineRenderer;
    [SerializeField] private float lineWidth = 0.5f;
    [SerializeField] private float trailDuration = 0.5f;  
    [SerializeField] private int maxPoints = 20;

    private bool isDrawing;
    private float[] segmentLifetimes;
    private float elapsedTrailTime;
    private Vector3 lastMousePosition;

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

        if (lineRenderer.positionCount == 0 || Vector3.Distance(lastMousePosition, currentMousePosition) > 0.1f)
        {
            AddPointToLine(currentMousePosition);
            lastMousePosition = currentMousePosition;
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

            ApplyFadeEffect();

            if (segmentLifetimes[0] <= 0f)
            {
                OnFadeComplete();
            }
        }
    }

    private void ApplyFadeEffect()
    {
        int keysCount = Mathf.Min(lineRenderer.positionCount, 8);

        Gradient gradient = new Gradient();
        GradientColorKey[] colorKeys = new GradientColorKey[keysCount];
        GradientAlphaKey[] alphaKeys = new GradientAlphaKey[keysCount];

        for (int i = 0; i < keysCount; i++)
        {
            float segmentIndex = (float)i / (keysCount - 1); 

            int segmentIdx = Mathf.FloorToInt(i * (lineRenderer.positionCount / (float)keysCount));

            float t = Mathf.Clamp01(segmentLifetimes[segmentIdx] / trailDuration);  

            colorKeys[i] = new GradientColorKey(Color.white, segmentIndex);
            alphaKeys[i] = new GradientAlphaKey(t, segmentIndex);
        }

        gradient.SetKeys(colorKeys, alphaKeys);
        lineRenderer.colorGradient = gradient;
    }


    private void OnFadeComplete()
    {
        lineRenderer.positionCount = 0;
        elapsedTrailTime = 0f;
        lastMousePosition = Vector3.zero;
    }
}
