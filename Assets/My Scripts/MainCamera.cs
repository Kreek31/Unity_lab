using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class MainCamera : MonoBehaviour
{
    [SerializeField] private Portal[] _portals;

    private Camera _myCamera;

    private void Awake()
    {
        _myCamera = GetComponent<Camera>();
    }

    private void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += OnBeginCameraRendering;
    }

    private void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= OnBeginCameraRendering;
    }

    private void OnBeginCameraRendering(ScriptableRenderContext context, Camera camera)
    {
        if (camera != _myCamera)
            return;

        RenderPortals(_myCamera);
    }

    private void RenderPortals(Camera mainCamera)
    {
        for (int i = 0; i < _portals.Length; i++)
        {
            _portals[i].Render(mainCamera);
        }
    }
}
