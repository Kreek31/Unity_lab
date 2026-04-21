using UnityEngine;

public class PortalRenderer : MonoBehaviour
{
    [SerializeField] private Color _outlineColor;
    [SerializeField] private Renderer _outline;
    [SerializeField] private Camera _portalCamera;

    private Material _material;
    private Renderer _renderer;
    private RenderTexture _rTexture;
    private const int RENDER_ITERATIONS = 3;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _material = _renderer.material;
        _rTexture = new RenderTexture(Screen.width, Screen.height, 24);
        _material.mainTexture = _rTexture;
        _portalCamera.targetTexture = _rTexture;
        _outline.material.color = _outlineColor;
    }

    private void RenderInternal(Camera mainCamera, Transform otherPortal, int iteration)
    {
        //Точки входного и выходного порталов
        Transform enterPoint = transform;
        Transform exitPoint = otherPortal;

        //Передаем в камеру портала позицию и вращение камеры игрока
        Transform portalCamTransform = _portalCamera.transform;
        portalCamTransform.position = mainCamera.transform.position;
        portalCamTransform.rotation = mainCamera.transform.rotation;

        for (int i = 0; i < iteration; i++)
        {
            //Отзеркаливаем камеру входного портала относительно выходного портала
            portalCamTransform.MirrorPosition(enterPoint, exitPoint);
            portalCamTransform.MirrorRotation(enterPoint, exitPoint);
        }

        SetupProjection(mainCamera, exitPoint);
    }

    public void Render(Camera mainCamera, Transform otherPortal)
    {
        //Проверка на видимость _renderer
        if (!_renderer.isVisible)
        {
            //Если _renderer не в поле зрения, то пропускаем отрисовку
            return;
        }
        for (int i = RENDER_ITERATIONS; i > 0; i--)
        {
            RenderInternal(mainCamera, otherPortal, i);
        }
    }

    private void SetupProjection(Camera mainCamera, Transform exitPoint)
    {
        Plane p = new Plane(-exitPoint.forward, exitPoint.position);
        Vector4 clipPlane = new Vector4(p.normal.x, p.normal.y, p.normal.z, p.distance);
        Vector4 clipPlaneCameraSpace = Matrix4x4.Transpose(Matrix4x4.Inverse(_portalCamera.worldToCameraMatrix)) * clipPlane;

        var newMatrix = mainCamera.CalculateObliqueMatrix(clipPlaneCameraSpace);
        _portalCamera.projectionMatrix = newMatrix;
    }
}
