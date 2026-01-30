using System;
using System.Collections.Generic;
using Code.ChipsGame.Data;
using Cysharp.Threading.Tasks;
using UnityEngine;
using Zenject;
using Random = UnityEngine.Random;

namespace Code.ChipsGame.Gameplay.Ending
{
    public class EndGameView : MonoBehaviour
    {
        [SerializeField] private List<Rigidbody> _chips;
        [SerializeField] private float _mainPeriod = 4f;
        [SerializeField] private float _fallPeriod = 1f;
        [SerializeField] private float _impulse = 1f;
        [SerializeField] private float _maxImpulse = 3f;
        [SerializeField]  private float _gravityForce = 5f;
        private GreyBarView _bar;
        private ChipsConfig _config;

        [Inject]
        public void Constructor(GreyBarView bar, ChipsConfig config)
        {
            _bar = bar;
            _config = config;
        }

        public async UniTask Explode()
        {
            await UniTask.Delay(TimeSpan.FromSeconds(_mainPeriod));
            foreach (var chip in _chips)
            {
                chip.isKinematic = false;
                chip.useGravity = true;
            }
            await UniTask.Delay(TimeSpan.FromSeconds(_fallPeriod));

            foreach (var chip in _chips)
            {
                float percent = _bar.Amount.Value > _config.RedBorders.x ? 
                    _config.BottomGreyValue : _bar.Amount.Value;
                
                Vector3 finalImpulse = new Vector3( Random.Range(_impulse * percent, 
                    _maxImpulse * percent)*  (Random.Range(0, 2) == 0 ? 1 : -1), 
                    _gravityForce, Random.Range(_impulse * percent, 
                        _maxImpulse * percent) * (Random.Range(0, 2) == 0 ? 1 : -1));
                
                chip.AddForce(finalImpulse,
                    ForceMode.Force);
            } 

        }
    
    
    }
}