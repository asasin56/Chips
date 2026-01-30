using UnityEngine;

namespace Code.ChipsGame.Data
{
    [CreateAssetMenu(menuName = "Mock Chips Config",  fileName = "MockChipsConfig")]
    public class MockChipsConfig : ScriptableObject
    {
        public int CurrentChipsQuantity => currentChipsQuantity;
        [SerializeField] private int currentChipsQuantity = 19;
        public int InGameMaxChipsQuantity => _inGameMaxChipsQuantit;
        [SerializeField] private int _inGameMaxChipsQuantit = 23;
    }
}