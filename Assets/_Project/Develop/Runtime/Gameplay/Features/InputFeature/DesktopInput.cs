using UnityEngine;
using UnityEngine.EventSystems;

namespace _Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class DesktopInput : IInputService
    {
        private readonly Camera _camera;
        private readonly Plane _ground = new Plane(Vector3.up, Vector3.zero);

        public DesktopInput(Camera camera) => _camera = camera;

        public bool TryGetClick(out Vector3 position)
        {
            position = default;
            if (!Input.GetMouseButtonDown(0) || EventSystem.current?.IsPointerOverGameObject() == true)
                return false;

            Vector3 mouse = Input.mousePosition;
            if (!_camera.pixelRect.Contains(mouse))
                return false;

            Ray ray = _camera.ScreenPointToRay(mouse);
            if (!_ground.Raycast(ray, out float distance))
                return false;

            position = ray.GetPoint(distance);
            return true;
        }
    }
}
