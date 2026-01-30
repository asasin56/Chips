using System;
using Code.ChipsGame.Gameplay;
using Code.ChipsGame.Gameplay.Ending;

namespace Code.ChipsGame.Input
{
    public class InputListener : IDisposable
    {
        private ChipsShakingPresenter  _chipsShakingPresenter; 
        private ChipsIncreasingPresenter  _chipsIncreasingPresenter;
        private SecondPhaseChipsGame_Actions _actions;
        private bool _isLMBPhase;
        private bool _isEndPhase;
        private EndGamePresenter _endGame;

        public InputListener(ChipsShakingPresenter chipsShakingPresenter,
            ChipsIncreasingPresenter chipsIncreasingPresenter,
            SecondPhaseChipsGame_Actions actions,
            EndGamePresenter endGame)
        {
            _chipsShakingPresenter = chipsShakingPresenter;
            _chipsIncreasingPresenter = chipsIncreasingPresenter;
            _actions = actions;
            _endGame = endGame;
        }
        
        public void Listen()
        {
            _actions.Enable();
            _actions.ChipsMap.ChipsLMBInteractionPress.started += x =>
            {
                if (_isLMBPhase)
                    return;
                _chipsShakingPresenter?.Stop();
                _chipsIncreasingPresenter?.Start();
                _isLMBPhase = true;
            };
            _actions.ChipsMap.ChipsLMBInteractionPress.canceled += x =>
            {
                if (!_isLMBPhase || _isEndPhase)
                    return;
                _chipsIncreasingPresenter?.Stop();
                _endGame?.End();
                _isEndPhase = true;
            };
        }

        public void Dispose() => _actions?.Dispose();
    }
}
