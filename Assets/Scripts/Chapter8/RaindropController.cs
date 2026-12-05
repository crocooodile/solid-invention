using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 雨滴：持续下落，出屏幕销毁；碰到玩家时自己消失并扣血。
    /// 按书上的要求，碰撞**不用物理系统**，只用坐标做矩形重叠检测。
    /// </summary>
    public class RaindropController : MonoBehaviour
    {
        public float speed = 5f;

        [Tooltip("低于这个高度就销毁")]
        public float bottomY = -6.5f;

        [Tooltip("雨滴的碰撞半尺寸（世界单位）")]
        public Vector2 halfSize = new Vector2(0.22f, 0.32f);

        [Tooltip("最长存活时间（秒）：即使没撞到人、也没出屏，到时间也自动消失")]
        public float maxLifetime = 6f;

        PlayerController _player;
        GameManager _game;
        float _bornTime;

        void Awake()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr != null)
            {
                if (sr.sprite == null) sr.sprite = ArtFactory.Raindrop;
                sr.sortingOrder = 4;
            }
        }

        void Start()
        {
            _bornTime = Time.time;
            _player = FindFirstObjectByType<PlayerController>();
            _game = GameManager.Instance;
        }

        void Update()
        {
            transform.position += Vector3.down * (speed * Time.deltaTime);

            // 到时间就消失（老师检查项：没撞到人也要在一定时间后消失）
            if (maxLifetime > 0f && Time.time - _bornTime > maxLifetime)
            {
                Destroy(gameObject);
                return;
            }

            if (transform.position.y < bottomY)
            {
                Destroy(gameObject);
                return;
            }

            if (_game == null) _game = GameManager.Instance;
            if (_game != null && _game.IsGameOver) return;
            if (_player == null) return;

            if (HitPlayer(_player.transform.position))
            {
                HitFx.Spawn(transform.position);
                Sound.PlayHit();
                if (GameDirector.Instance != null) GameDirector.Instance.OnPlayerHit();
                Destroy(gameObject);
            }
        }

        bool HitPlayer(Vector3 playerPos)
        {
            // 玩家精灵 1.28 x 1.6 世界单位，取其中身体+伞的范围
            const float playerHalfX = 0.38f;
            const float playerHalfY = 0.70f;

            Vector3 p = transform.position;
            return Mathf.Abs(p.x - playerPos.x) < playerHalfX + halfSize.x
                && Mathf.Abs(p.y - playerPos.y) < playerHalfY + halfSize.y;
        }
    }
}
