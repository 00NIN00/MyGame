using _Project.Develop.Runtime.Meta.Features;
using _Project.Develop.Runtime.Meta.Features.OutcomesGame;
using _Project.Develop.Runtime.Meta.Features.Wallet;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagement;

namespace _Project.Develop.Runtime.Gameplay.States
{
    public class WinState : LevelEndState
    {
        private readonly WalletService _wallet;

        public WinState(OutcomesCounterService outcomes, ICoroutinesPerformer coroutines, SceneSwitcherService scenes,
            WalletService wallet, int goldReward)
            : base(outcomes, coroutines, scenes)
        {
            _wallet = wallet;
            GoldReward = goldReward;
        }

        public int GoldReward { get; }

        protected override OutcomesType RecordResult()
        {
            _wallet.Add(CurrencyType.Gold, GoldReward);
            return OutcomesType.Win;
        }
    }
}
