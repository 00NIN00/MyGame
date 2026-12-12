using _Project.Develop.Runtime.Configs.Gameplay.Levels;
using _Project.Develop.Runtime.Gameplay.Infrastructure;
using _Project.Develop.Runtime.Utilities.CoroutinesManagement;
using _Project.Develop.Runtime.Utilities.SceneManagement;
using UnityEngine;

namespace _Project.Develop.Runtime.Meta.Features.LevelSelection
{
    public class RandomLevelStartService
    {
        private readonly ConfigLevelsList _configLevelsList;

        private readonly ICoroutinesPerformer _coroutinesPerformer;
        private readonly SceneSwitcherService _sceneSwitcherService;

        public RandomLevelStartService(
            ConfigLevelsList configLevelsList,
            ICoroutinesPerformer coroutinesPerformer,
            SceneSwitcherService sceneSwitcherService)
        {
            _configLevelsList = configLevelsList;
            _coroutinesPerformer = coroutinesPerformer;
            _sceneSwitcherService = sceneSwitcherService;
        }

        public void SelectRandomLevel()
        {
            if (_configLevelsList.Levels.Count == 0)
            {
                Debug.LogWarning("Нет уровней для запуска: список ConfigLevels пуст.");
                return;
            }

            int levelNumber = Random.Range(0, _configLevelsList.Levels.Count) + 1;

            _coroutinesPerformer.StartPerform(_sceneSwitcherService.ProcessSwitchTo(Scenes.Gameplay, new GameplayInputArgs(levelNumber)));
        }
    }
}
