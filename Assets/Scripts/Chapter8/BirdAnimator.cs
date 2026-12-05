using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 小鸟扇翅膀：按固定间隔循环切换 4 张图（对应书本 9_2 的 0.06 秒一帧）。
    /// 图放在 Assets/Resources/Art/Bird_0..3。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class BirdAnimator : MonoBehaviour
    {
        public Sprite[] frames;
        public float frameTime = 0.06f;

        SpriteRenderer _sr;
        float _timer;
        int _index;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();

            if (frames == null || frames.Length == 0)
            {
                frames = new Sprite[4];
                for (int i = 0; i < 4; i++)
                    frames[i] = Resources.Load<Sprite>("Art/Bird_" + i);
            }

            if (_sr != null && frames.Length > 0 && frames[0] != null)
                _sr.sprite = frames[0];
        }

        void Update()
        {
            if (frames == null || frames.Length < 2) return;
            if (frames[0] == null) return;

            _timer += Time.deltaTime;
            if (_timer < frameTime) return;

            _timer -= frameTime;
            _index = (_index + 1) % frames.Length;

            if (_sr != null && frames[_index] != null)
                _sr.sprite = frames[_index];
        }
    }
}
