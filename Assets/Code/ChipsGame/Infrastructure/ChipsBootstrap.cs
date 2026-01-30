using Code.ChipsGame.Gameplay;
using Code.ChipsGame.Input;
using UnityEngine;
using Zenject;

namespace Code.ChipsGame.Infrastructure
{
   public class ChipsBootstrap : MonoBehaviour
   {
      private ChipsShakingPresenter  _shakingPresenter;
      private InputListener _input;

      [Inject]
      public void Constructor(ChipsShakingPresenter shaking,
         InputListener inputListener)
      {
         _shakingPresenter = shaking;
         _input =  inputListener;
      }

      private void Start()
      {
         _shakingPresenter.Shake();
         _input.Listen();
      }
   }
}