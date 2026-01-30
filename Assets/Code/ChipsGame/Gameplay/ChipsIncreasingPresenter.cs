using Code.ChipsGame.Data;
using Code.ChipsGame.Gameplay.Ending;
using DG.Tweening;
using UnityEngine;

namespace Code.ChipsGame.Gameplay
{
    public class ChipsIncreasingPresenter
    {
        private GreyBarView  _greyBarView;
        private ChipsConfig _config;
        private Tweener  _tweener;
        private EndGamePresenter _endGame;
        private MockChipsConfig  _mock;

        public ChipsIncreasingPresenter(GreyBarView greyBarView, ChipsConfig config,
            EndGamePresenter endGame, MockChipsConfig mock)
        {
            _greyBarView = greyBarView;
            _config = config;
            _endGame = endGame;
            _mock = mock;
        }
        public void Start()
        {
            Stop();
            _tweener = DOTween.To(() => _greyBarView.Amount.Value,
                x => _greyBarView.Amount.Value = x, 1f, 
                Mathf.Lerp(_config.IncreasingSpeed.y,  _config.IncreasingSpeed.x,
                    (float)  _mock.CurrentChipsQuantity / _mock.InGameMaxChipsQuantity ))
                .OnComplete(() =>
                { 
                    _endGame.End();
                }); 
        }

        public void Stop()
        {
            _tweener?.Kill();
            _tweener = null; 
        }
    }
}
