using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.EntitiesCore;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using UnityEngine;

namespace _Project.Develop.Runtime.Gameplay.Features.AreaTakeDamage
{
    public class MinePlacementService
    {
        private readonly LevelConfig _level;
        private readonly WalletService _wallet;
        private readonly EntitiesFactory _factory;

        public MinePlacementService(LevelConfig level, WalletService wallet, EntitiesFactory factory)
        {
            _level = level;
            _wallet = wallet;
            _factory = factory;
        }

        public void TryPlace(Vector3 position)
        {
            if (!_wallet.Enough(CurrencyType.Gold, _level.MineCost))
                return;

            _factory.CreateMine(position, _level);
            _wallet.Spend(CurrencyType.Gold, _level.MineCost);
        }
    }
}
