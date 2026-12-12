using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public interface IInputService
    {
        bool TryGetClick(out Vector3 position);
    }
}
