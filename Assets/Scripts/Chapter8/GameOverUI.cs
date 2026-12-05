using UnityEngine;
using UnityEngine.UI;

namespace Chapter8
{
    /// <summary>
    /// 游戏结束面板：HP 归零时显示 GAME OVER + 存活时间，按 R 或点击屏幕重开。
    /// 文字全部可以在 Inspector 里改（下面这些 public 字段），不用动代码。
    /// </summary>
    public class GameOverUI : MonoBehaviour
    {
        public GameObject panel;
        public Text message;

        [Header("结束面板文案（可改）")]
        public string titleText = "GAME OVER";
        public string surviveLabel = "存活时间";
        public string surviveUnit = "秒";
        public string restartHint = "按 R 或点击屏幕重新开始";

        float _shownAt = -1f;

        void Awake()
        {
            if (panel != null) panel.SetActive(false);
        }

        void Start()
        {
            if (message != null && message.font == null) message.font = FontHelper.Default;

            if (GameManager.Instance != null)
                GameManager.Instance.OnGameOver += Show;
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null)
                GameManager.Instance.OnGameOver -= Show;
        }

        void Show()
        {
            _shownAt = Time.unscaledTime;

            if (panel != null) panel.SetActive(true);

            if (message != null && GameManager.Instance != null)
            {
                int seconds = Mathf.FloorToInt(GameManager.Instance.SurviveTime);

                message.text = titleText + "\n\n" +
                               surviveLabel + "  " + seconds + " " + surviveUnit + "\n\n" +
                               restartHint;
            }
        }

        void Update()
        {
            if (GameManager.Instance == null || !GameManager.Instance.IsGameOver) return;
            if (_shownAt < 0f || Time.unscaledTime - _shownAt < 0.4f) return;

            if (InputCompat.RestartPressed || InputCompat.MouseDownThisFrame)
                GameManager.Instance.Restart();
        }
    }
}
