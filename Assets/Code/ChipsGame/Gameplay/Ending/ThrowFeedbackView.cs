using Code.ChipsGame.Data;
using DG.Tweening;
using TMPro;
using UnityEngine;
using Zenject;

namespace Code.ChipsGame.Gameplay.Ending
{
    public class ThrowFeedbackView : MonoBehaviour
    {
        [SerializeField] private GreyBarView _greyBar;
        [SerializeField] TextMeshProUGUI _perfectDisplay;
        [SerializeField] TextMeshProUGUI _fineDisplay;
        [SerializeField] TextMeshProUGUI _badDisplay;
        [SerializeField] private float _appearDuration = 0.3f;
        [SerializeField] private float _appearScaleValue = 1.2f;
        [SerializeField] private float _feedbackWaitInterval = 1.0f;
        [SerializeField] private float _disapearDuration = 0.3f;

        private ChipsConfig _config;

        [Inject]
        public void Constructor(ChipsConfig config) => 
            _config = config;

        public void DisplayResultInText()
        { 
            float greyValue = _greyBar.Amount.Value;
            TextMeshProUGUI current;
      
            if (greyValue < _config.YellowBorders.x) 
                current = _badDisplay;
            else if (greyValue >  _config.YellowBorders.x &&
                     greyValue <=  _config.YellowBorders.y)
                current = _fineDisplay;
            else if (greyValue > _config.GreenBorders.x &&
                     greyValue <= _config.GreenBorders.y)
                current = _perfectDisplay;
            else 
                current = _badDisplay;
            
            current.gameObject.SetActive(true);
            
            AnimateTextEffect(current);
        }

        private void AnimateTextEffect(TextMeshProUGUI text)
        {
        
            text.transform.localScale = Vector3.zero; 
            
            Sequence sequence = DOTween.Sequence();
            
            sequence.Append(text.transform.DOScale(_appearScaleValue, _appearDuration)
                .SetEase(Ease.OutBack));
            
            sequence.AppendInterval(_feedbackWaitInterval);
            
            sequence.Append(text.transform.DOScale(0f, _disapearDuration)
                .SetEase(Ease.InBack)); 
            
            sequence.OnComplete(() => text.gameObject.SetActive(false));
        }
    }
}