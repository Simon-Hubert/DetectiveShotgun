using UnityEngine;
using UnityEngine.Rendering;

namespace DShotgun
{
    [RequireComponent(typeof(Camera))]
    public class BlurOverlayCamera : MonoBehaviour
    {
        public const string LAYER = "AuDessusDuFlou";

        [SerializeField] private Camera _baseCamera;

        private Camera _camera;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
        }

        private void OnEnable()
        {
            RenderPipelineManager.beginCameraRendering += HandleBeginCameraRendering;
        }

        private void OnDisable()
        {
            RenderPipelineManager.beginCameraRendering -= HandleBeginCameraRendering;
        }
        private void HandleBeginCameraRendering(ScriptableRenderContext context, Camera camera)
        {
            if (camera != _camera) return;
            _camera.orthographicSize = _baseCamera.orthographicSize;
        }
    }
}
