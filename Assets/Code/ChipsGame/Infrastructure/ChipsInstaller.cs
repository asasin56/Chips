using Code.ChipsGame.Data;
using Code.ChipsGame.Gameplay;
using Code.ChipsGame.Gameplay.Ending;
using Code.ChipsGame.Input;
using UnityEngine;
using Zenject;

namespace Code.ChipsGame.Infrastructure
{
    public class ChipsInstaller : MonoInstaller
    { 
        [SerializeField]  private GreyBarView _greyBar;
      [SerializeField] private ChipsConfig _chipsConfig; 
      [SerializeField] private MockChipsConfig _mockConfig;
      [SerializeField] private ThrowFeedbackView throwFeedbackView;
      [SerializeField] private EndGameView _endGame;
   

      public override void InstallBindings()
        {
            Container.Bind<ChipsConfig>()
                .FromInstance(_chipsConfig)
                .AsSingle()
                .NonLazy();
            
            Container.Bind<MockChipsConfig>()
                .FromInstance(_mockConfig)
                .AsSingle()
                .NonLazy();
            
            Container.Bind<SecondPhaseChipsGame_Actions>()
                .AsSingle()
                .NonLazy();
            
            BindViews();
            BindPresenters();
            
        }

        private void BindViews()
        {
            Container.Bind<GreyBarView>()
                .FromInstance(_greyBar)
                .AsSingle()
                .NonLazy();
            
            Container.Bind<EndGameView>()
                .FromInstance(_endGame)
                .AsSingle()
                .NonLazy();
            
            Container.Bind<ThrowFeedbackView>()
                .FromInstance(throwFeedbackView)
                .AsSingle()
                .NonLazy();
        }

        private void BindPresenters()
        {
                        
            Container.Bind<ChipsIncreasingPresenter>()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<InputListener>()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<EndGamePresenter>()
                .AsSingle()
                .NonLazy();
            
            Container.Bind<ChipsShakingPresenter>()
                .AsSingle()
                .NonLazy();
        }
    }
}