using System.Collections.Generic;
using Code.ChipsGame.Data;
using UniRx;
using UnityEngine;
using Zenject;

namespace Code.ChipsGame.Gameplay
{
    public class ChipsTowerView : MonoBehaviour
    {
        [SerializeField] private Transform _root, _up, _down;
        [SerializeField] private List<GameObject> _chipsTowerPool;
        [SerializeField] private GreyBarView _greyBarView;
        private MockChipsConfig  _mockConfig;

        [Inject]
        public void Constructor(MockChipsConfig  mockConfig)
        {
            _mockConfig = mockConfig;
        }

        private void Start()
        {
            for (int i = 0; i < _mockConfig.CurrentChipsQuantity; i++)
            {
                _chipsTowerPool[i].SetActive(true);
            }
            
            _greyBarView.Amount
                .Subscribe(value => 
                {
                    float percent = value;
                    ChangeChipsTower(percent);
                })
                .AddTo(this);
           
        }

        private void ChangeChipsTower(float factor)
        {
            _root.position = new Vector3(_root.position.x,
                Mathf.Lerp(_down.position.y,  _up.position.y, factor)
                , _root.position.z) ;
        }
    }
}