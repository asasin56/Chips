using Code.ChipsGame.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Code.ChipsGame.Gameplay.Ending
{
    public class EndGamePresenter
    {
        private GreyBarView  _greyBarView;
        private ThrowFeedbackView _throwFeedbackView;
        private ChipsConfig _config;
        private EndGameView _endGameView;
        private MockChipsConfig  _mock;


        public EndGamePresenter(GreyBarView greyBarView, ChipsConfig config, EndGameView view
        , ThrowFeedbackView throwFeedbackView, MockChipsConfig mock)
        {
            _greyBarView = greyBarView;
            _config = config;
            _endGameView = view;
            _throwFeedbackView = throwFeedbackView;
            _mock = mock;
        }
        public void End()
        {
            _throwFeedbackView.DisplayResultInText();
            float endValue = _greyBarView.Amount.Value;
            float playerChipsPercent = 1f; 
            
            if (endValue < _config.YellowBorders.x) 
                playerChipsPercent = _config.RedWinRate;
            else if (endValue >  _config.YellowBorders.x &&
                     endValue <=  _config.YellowBorders.y)
                playerChipsPercent = _config.YellowWinRate;
            else if (endValue > _config.GreenBorders.x && 
                     endValue <=  _config.GreenBorders.y)
                playerChipsPercent = _config.GreenWinRate;
            else
                playerChipsPercent = _config.RedWinRate;

            Debug.Log($"Player has" +
                      $" {Mathf.Round(playerChipsPercent * _mock.CurrentChipsQuantity)}" +
                      $" chips");
            
             _endGameView.Explode().Forget();
             
             
          
            
            
        }
        

    }
}