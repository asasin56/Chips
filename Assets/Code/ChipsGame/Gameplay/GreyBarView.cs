using UniRx;
using UnityEngine;
using UnityEngine.UI;

namespace Code.ChipsGame.Gameplay
{
    public class GreyBarView : MonoBehaviour
    {
        public ReactiveProperty<float> Amount = new(0f);
        [SerializeField] private Image _bar;

        private void Start() => 
            Amount.Subscribe(x => _bar.fillAmount = x);
    }
}