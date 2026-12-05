using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 玩家控制（第 9 章）：
    /// - 键盘左右 / A、D 移动；
    /// - 手机 UI 按钮调用 MoveLeft() / MoveRight()；
    /// - 按移动方向水平翻转。
    /// </summary>
    public class PlayerController : MonoBehaviour
    {
        [Tooltip("移动速度（单位/秒）")]
        public float speed = 8f;

        public float minX = -8.2f;
        public float maxX = 8.2f;
        public float fixedY = -3.5f;

        [Tooltip("点一次 UI 按钮移动的距离")]
        public float buttonStep = 1.2f;

        SpriteRenderer _sr;

        void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();

            if (_sr != null && _sr.sprite == null)
                _sr.sprite = Resources.Load<Sprite>("Art/Bird_0");

            if (_sr != null) _sr.sortingOrder = 5;
        }

        void Update()
        {
            float axis = InputCompat.Horizontal;

            if (Mathf.Abs(axis) > 0.01f)
            {
                Move(axis * speed * Time.deltaTime);
                Face(axis < 0f);
            }
        }

        // 供 UI Button 的 OnClick 调用
        public void MoveLeft() { Move(-buttonStep); Face(true); }
        public void MoveRight() { Move(buttonStep); Face(false); }

        void Move(float deltaX)
        {
            Vector3 pos = transform.position;
            pos.x = Mathf.Clamp(pos.x + deltaX, minX, maxX);
            pos.y = fixedY;
            pos.z = 0f;
            transform.position = pos;
        }

        void Face(bool left)
        {
            if (_sr != null) _sr.flipX = left;
        }
    }
}
