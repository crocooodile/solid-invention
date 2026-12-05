using UnityEngine;
using UnityEngine.UI;

namespace Chapter8
{
    /// <summary>
    /// HP 条：监听 GameManager 的掉血事件，改变填充图的 fillAmount。
    /// 占位图由 ArtFactory 提供；换成自己的 Hp_bar_Background.png / Hp_bar_Fill.png
    /// 只需把图片拖到对应 Image 的 Sprite 槽，并在 Inspector 里把 Image Type 设为 Filled。
    /// </summary>
    public class HpBarUI : MonoBehaviour
    {
        public Image background;
        public Image fill;

        void Awake()
        {
            if (background == null) background = GetComponent<Image>();
            if (background != null && background.sprite == null) background.sprite = ArtFactory.HpBackground;

            if (fill != null)
            {
                if (fill.sprite == null) fill.sprite = ArtFactory.HpFill;
                fill.type = Image.Type.Filled;
                fill.fillMethod = Image.FillMethod.Horizontal;
                fill.fillOrigin = (int)Image.OriginHorizontal.Left;
                fill.fillAmount = 1f;
            }
        }

        void Start()
        {
            if (GameManager.Instance == null) return;

            GameManager.Instance.OnHpChanged += Refresh;
            Refresh(GameManager.Instance.Hp, GameManager.Instance.maxHp);
        }

        void OnDestroy()
        {
            if (GameManager.Instance != null) GameManager.Instance.OnHpChanged -= Refresh;
        }

        void Refresh(int hp, int max)
        {
            if (fill != null && max > 0)
                fill.fillAmount = Mathf.Clamp01((float)hp / max);
        }
    }
}
