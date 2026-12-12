using _Project.Develop.Runtime.Configs.Gameplay.Stages;
using _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage;
using _Project.Develop.Runtime.Gameplay.States;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.InputFeature
{
    public class PlayerControlService
    {
        private readonly IInputService _input;
        private readonly PlayerAttackService _attack;
        private readonly MinePlacementService _minesPlacement;
        private readonly StageProviderService _stages;
        private readonly GameplayStatesContext _gameplay;

        public PlayerControlService(IInputService input, PlayerAttackService attack, MinePlacementService minesPlacement,
            StageProviderService stages, GameplayStatesContext gameplay)
        {
            _input = input;
            _attack = attack;
            _minesPlacement = minesPlacement;
            _stages = stages;
            _gameplay = gameplay;
        }

        public void Update()
        {
            if (_gameplay.ActiveState is not StageProcessState || _stages.IsCompleted ||
                !_input.TryGetClick(out Vector3 position))
                return;

            if (_stages.CurrentStage is WaveStage wave)
                _attack.Shoot(position, wave.Enemies);
            else if (_stages.CanPlaceMine())
                _minesPlacement.TryPlace(position);
        }
    }
}
