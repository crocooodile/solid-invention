using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Chapter8
{
    /// <summary>
    /// 屏幕上的左右方向按钮（手机用）。按住持续移动，松开停止。
    /// 不依赖 EventSystem / Button 组件，自己用 RectTransform 命中测试，
    /// 所以新旧输入系统都能用，也不用额外配置 EventSystem。
    /// </summary>
    [RequireComponent(typeof(Image))]
    public class TouchButton : MonoBehaviour
    {
        public static readonly List<TouchButton> All = new List<TouchButton>();

        [Tooltip("-1 = 向左，+1 = 向右")]
        public float direction = -1f;

        public bool IsHeld { get; private set; }

        RectTransform _rect;
        Canvas _canvas;
        Image _image;
        Color _normalColor = Color.white;

        void Awake()
        {
            _rect = GetComponent<RectTransform>();
            _canvas = GetComponentInParent<Canvas>();
            _image = GetComponent<Image>();

            if (_image != null)
            {
                _image.sprite = direction < 0f ? ArtFactory.ButtonLeft : ArtFactory.ButtonRight;
                _normalColor = _image.color;
            }
        }

        void OnEnable()
        {
            if (!All.Contains(this)) All.Add(this);
        }

        void OnDisable()
        {
            All.Remove(this);
            IsHeld = false;
        }

        void Update()
        {
            bool held = false;

            if (InputCompat.MouseHeld && _rect != null)
            {
                Camera cam = (_canvas != null && _canvas.renderMode != RenderMode.ScreenSpaceOverlay)
                    ? _canvas.worldCamera
                    : null;

                held = RectTransformUtility.RectangleContainsScreenPoint(_rect, InputCompat.MousePosition, cam);
            }

            IsHeld = held;

            if (_image != null)
                _image.color = held ? new Color(_normalColor.r, _normalColor.g, _normalColor.b, 0.6f) : _normalColor;
        }
    }
}
