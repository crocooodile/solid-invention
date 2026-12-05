using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace Chapter8
{
    /// <summary>
    /// 第 9 章的“导演”脚本：统一管理 HP，收到雨滴命中通知后扣 10%，并刷新 HP 条。
    /// HP 归零 → 切到 GameoverScene。
    /// </summary>
    public class GameDirector : MonoBehaviour
    {
        public static GameDirector Instance { get; private set; }

        [Header("HP 设置")]
        public float maxHp = 100f;
        public float hp = 100f;

        [Tooltip("每次被雨滴命中扣掉最大生命的百分比")]
        public float damagePercent = 0.1f;

        [Header("UI")]
        public Image hpFill;

        [Header("场景")]
        public string gameOverSceneName = "GameoverScene";

        void Awake()
        {
            Instance = this;
            hp = maxHp;
        }

        void Start()
        {
            // Filled 模式必须有 Sprite 才能按比例裁切，否则看起来一直是满的
            if (hpFill != null)
            {
                if (hpFill.sprite == null) hpFill.sprite = ArtFactory.White;

                hpFill.type = Image.Type.Filled;
                hpFill.fillMethod = Image.FillMethod.Horizontal;
                hpFill.fillOrigin = (int)Image.OriginHorizontal.Left;
            }

            RefreshUI();
        }

        /// <summary>雨滴打到玩家时由 RaindropController 调用。</summary>
        public void OnPlayerHit()
        {
            if (hp <= 0f) return;

            hp -= maxHp * damagePercent;
            if (hp < 0f) hp = 0f;

            RefreshUI();

            Debug.Log("[GameDirector] 被雨滴命中，剩余 HP = " + hp + " / " + maxHp);

            if (hp <= 0f)
                SceneManager.LoadScene(gameOverSceneName);
        }

        void RefreshUI()
        {
            if (hpFill != null && maxHp > 0f)
                hpFill.fillAmount = hp / maxHp;
        }
    }
}
