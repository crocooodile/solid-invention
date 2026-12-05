using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 雨滴生成器：每隔一个“随机间隔”在屏幕上方随机 X 位置生成一个雨滴。
    /// 对应书本 8_5「RaindropGenerator」，并满足检查项：
    ///   - 不是只掉一个，而是随机、持续地掉；
    ///   - 生成间隔、下落速度都能在 Inspector 里调。
    /// </summary>
    public class RaindropGenerator : MonoBehaviour
    {
        public GameObject raindropPrefab;

        [Tooltip("基础生成间隔（秒）")]
        public float interval = 1f;

        [Tooltip("间隔的随机浮动：实际间隔 = interval ± 这个值")]
        public float intervalJitter = 0.4f;

        [Tooltip("最小间隔下限，防止太密")]
        public float minInterval = 0.25f;

        public float minX = -8.2f;
        public float maxX = 8.2f;

        [Tooltip("生成高度（屏幕上方）")]
        public float spawnY = 5.8f;

        [Header("随机下落速度")]
        public float minSpeed = 4.5f;
        public float maxSpeed = 6.5f;

        float _timer;
        float _nextInterval = 1f;

        void Start()
        {
            _nextInterval = NextInterval();
            Spawn();
        }

        void Update()
        {
            if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

            _timer += Time.deltaTime;
            if (_timer >= _nextInterval)
            {
                _timer = 0f;
                _nextInterval = NextInterval();
                Spawn();
            }
        }

        float NextInterval()
        {
            float value = interval + Random.Range(-intervalJitter, intervalJitter);
            return Mathf.Max(minInterval, value);
        }

        void Spawn()
        {
            if (raindropPrefab == null) return;

            var position = new Vector3(Random.Range(minX, maxX), spawnY, 0f);
            var go = Instantiate(raindropPrefab, position, Quaternion.identity);
            go.SetActive(true);

            var drop = go.GetComponent<RaindropController>();
            if (drop != null) drop.speed = Random.Range(minSpeed, maxSpeed);

            Sound.PlayDrop();
        }
    }
}
