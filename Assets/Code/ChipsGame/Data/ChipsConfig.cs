using UnityEngine;

namespace Code.ChipsGame.Data
{
    [CreateAssetMenu(menuName = "Chips Config",  fileName = "ChipsConfig")]
    public class ChipsConfig : ScriptableObject
    {
        public float BottomGreyValue => _bottomGreyValue;
        [SerializeField] [Range(0, 1f)] private float _bottomGreyValue = 0.255f;
        public float BaseGreyScale => _baseGreyScale;
        [SerializeField] [Range(0, 1f)] private float _baseGreyScale = 0.3f;
        public float OffsetPercent => _offsetPercent;
        [SerializeField] [Range(0, 1f)] private float _offsetPercent = 0.15f;
        
        public Vector2 ShakeLoopDuration => _shakeLoopDuration;
        [SerializeField] private Vector2 _shakeLoopDuration = new Vector2(0.35f, 0.65f);

        public Vector2 IncreasingSpeed => _increasingSpeed;
        [SerializeField] private Vector2 _increasingSpeed = new Vector2(0.8f, 2f);

        public Vector2 RedBorders => _redBorders;
        [SerializeField] private Vector2 _redBorders = new Vector2(0.8f, 1f);
        public Vector2 GreenBorders => _greenBorders;
        [SerializeField] private Vector2 _greenBorders = new Vector2(0.6f, 0.8f);
        public Vector2 YellowBorders => _yellowBorders;
        [SerializeField] private Vector2 _yellowBorders = new Vector2(0.4f, 0.6f);
        
        public float YellowWinRate => _yellowWinRate;
        [SerializeField] [Range(0, 1f)] private float _yellowWinRate = 0.4f;
        public float GreenWinRate => _greenWinRate;
        [SerializeField] [Range(0, 1f)] private float _greenWinRate = 0.85f;
        public float RedWinRate => _redWinRate;

        [SerializeField] [Range(0, 1f)] private float _redWinRate = 0.15f;
        public float PoolAwaitTime => _poolAwaitTime;
        [SerializeField][Min(0f)] private float _poolAwaitTime = 3.5f;
    }
}