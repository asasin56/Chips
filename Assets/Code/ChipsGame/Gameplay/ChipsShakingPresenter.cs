using Code.ChipsGame.Data;
using DG.Tweening;
using UnityEngine;

namespace Code.ChipsGame.Gameplay
{
    public class ChipsShakingPresenter
    {
        private GreyBarView  _greyBarView;
        private ChipsConfig _config;
        private Tweener  _tweener;
        private MockChipsConfig _mock;

        public ChipsShakingPresenter(GreyBarView greyBarView, ChipsConfig config,
            MockChipsConfig mock)
        {
            _greyBarView = greyBarView;
            _config = config;
            _mock = mock;
        }
        
        public void Shake()
        {
            float baseValue = _config.BaseGreyScale; 
            float offset = baseValue * _config.OffsetPercent;
            
    
            float minValue = baseValue - offset;
            float maxValue = baseValue + offset;

            _greyBarView.Amount.Value = minValue;

            _tweener = DOTween.To(() => _greyBarView.Amount.Value,
                    x => _greyBarView.Amount.Value = x,
                    maxValue, Mathf.Lerp(_config.ShakeLoopDuration.y, 
                        _config.ShakeLoopDuration.x,  
                        (float) _mock.CurrentChipsQuantity / _mock.InGameMaxChipsQuantity))
                .SetEase(Ease.InOutSine)
                .SetLoops(-1, LoopType.Yoyo);
        }

        public void Stop()
        {
          _tweener?.Kill();
          _tweener = null; 
        } 
    }
}