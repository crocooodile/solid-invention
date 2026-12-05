using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 用代码画出第 8 章需要的全部占位美术：玩家（打伞小人）、雨滴、天空背景、
    /// HP 条底/填充、左右按钮。这样不需要 Copilot 生成的 png 也能直接跑；
    /// 有自己的图时，把 Sprite 拖到 SpriteRenderer / Image 上即可（脚本只在为空时用占位图）。
    /// </summary>
    public static class ArtFactory
    {
        static Sprite _player, _raindrop, _background, _hpBackground, _hpFill, _buttonLeft, _buttonRight, _white;

        // 优先用 Assets/Resources/Art 里的图片；没有才用代码画的占位图
        public static Sprite Player
        {
            get
            {
                if (_player == null) _player = Resources.Load<Sprite>("Art/Player_Right");
                if (_player == null) _player = Build(128, 160, PlayerShader);
                return _player;
            }
        }
        public static Sprite Raindrop { get { if (_raindrop == null) _raindrop = Build(64, 96, RaindropShader); return _raindrop; } }
        public static Sprite Background
        {
            get
            {
                if (_background == null) _background = Resources.Load<Sprite>("Art/ParkBackground");
                if (_background == null) _background = Build(512, 288, BackgroundShader);
                return _background;
            }
        }
        public static Sprite HpBackground { get { if (_hpBackground == null) _hpBackground = Build(512, 48, HpBackgroundShader); return _hpBackground; } }
        public static Sprite HpFill { get { if (_hpFill == null) _hpFill = Build(512, 48, HpFillShader); return _hpFill; } }
        public static Sprite ButtonLeft { get { if (_buttonLeft == null) _buttonLeft = Build(256, 256, (u, v) => ButtonShader(u, v, -1f)); return _buttonLeft; } }
        public static Sprite ButtonRight { get { if (_buttonRight == null) _buttonRight = Build(256, 256, (u, v) => ButtonShader(u, v, 1f)); return _buttonRight; } }
        public static Sprite White { get { if (_white == null) _white = Build(4, 4, (u, v) => Color.white); return _white; } }

        delegate Color Shader(float u, float v);

        static Sprite Build(int width, int height, Shader shader)
        {
            var tex = new Texture2D(width, height, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            var pixels = new Color[width * height];
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    pixels[y * width + x] = shader((x + 0.5f) / width, (y + 0.5f) / height);
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return Sprite.Create(tex, new Rect(0, 0, width, height), new Vector2(0.5f, 0.5f), 100f);
        }

        // ------------------------------------------------------------ 形状工具

        static float SdCircle(float u, float v, float cx, float cy, float r)
        {
            float dx = u - cx, dy = v - cy;
            return Mathf.Sqrt(dx * dx + dy * dy) - r;
        }

        static float SdEllipse(float u, float v, float cx, float cy, float rx, float ry)
        {
            float dx = (u - cx) / rx, dy = (v - cy) / ry;
            return (Mathf.Sqrt(dx * dx + dy * dy) - 1f) * Mathf.Min(rx, ry);
        }

        static float SdBox(float u, float v, float cx, float cy, float hx, float hy, float r)
        {
            float dx = Mathf.Abs(u - cx) - (hx - r);
            float dy = Mathf.Abs(v - cy) - (hy - r);
            float ax = Mathf.Max(dx, 0f), ay = Mathf.Max(dy, 0f);
            return Mathf.Sqrt(ax * ax + ay * ay) + Mathf.Min(Mathf.Max(dx, dy), 0f) - r;
        }

        static Color Paint(Color color, float sd, float softness)
        {
            color.a *= Mathf.Clamp01(0.5f - sd / softness);
            return color;
        }

        static Color Over(Color dst, Color src)
        {
            float a = src.a + dst.a * (1f - src.a);
            if (a <= 0.0001f) return Color.clear;

            return new Color(
                (src.r * src.a + dst.r * dst.a * (1f - src.a)) / a,
                (src.g * src.a + dst.g * dst.a * (1f - src.a)) / a,
                (src.b * src.a + dst.b * dst.a * (1f - src.a)) / a,
                a);
        }

        // ------------------------------------------------------------ 玩家

        static Color PlayerShader(float u, float v)
        {
            Color c = Color.clear;

            var legs = new Color(0.18f, 0.22f, 0.34f);
            c = Over(c, Paint(legs, SdBox(u, v, 0.44f, 0.09f, 0.055f, 0.085f, 0.025f), 0.010f));
            c = Over(c, Paint(legs, SdBox(u, v, 0.56f, 0.09f, 0.055f, 0.085f, 0.025f), 0.010f));

            c = Over(c, Paint(new Color(0.22f, 0.45f, 0.85f), SdBox(u, v, 0.50f, 0.255f, 0.12f, 0.135f, 0.06f), 0.010f));

            // 背包（偏向左侧，让角色左右翻转时看得出来）
            c = Over(c, Paint(new Color(0.55f, 0.38f, 0.22f), SdBox(u, v, 0.405f, 0.27f, 0.055f, 0.09f, 0.025f), 0.010f));
            c = Over(c, Paint(new Color(0.42f, 0.28f, 0.16f), SdBox(u, v, 0.405f, 0.27f, 0.04f, 0.075f, 0.02f), 0.010f));

            c = Over(c, Paint(new Color(1f, 0.86f, 0.72f), SdCircle(u, v, 0.50f, 0.455f, 0.085f), 0.010f));

            // 五官：整体偏右，表示“面朝右”
            var ink = new Color(0.16f, 0.13f, 0.13f);
            c = Over(c, Paint(ink, SdCircle(u, v, 0.525f, 0.478f, 0.013f), 0.008f));   // 左眼
            c = Over(c, Paint(ink, SdCircle(u, v, 0.575f, 0.478f, 0.013f), 0.008f));   // 右眼
            c = Over(c, Paint(new Color(0.95f, 0.68f, 0.55f), SdBox(u, v, 0.575f, 0.442f, 0.03f, 0.012f, 0.008f), 0.008f)); // 嘴
            c = Over(c, Paint(new Color(0.98f, 0.78f, 0.66f), SdCircle(u, v, 0.592f, 0.452f, 0.016f), 0.010f));             // 鼻子

            c = Over(c, Paint(new Color(0.45f, 0.32f, 0.20f), SdBox(u, v, 0.50f, 0.545f, 0.008f, 0.20f, 0.004f), 0.008f));

            // 伞面：椭圆只保留上半（v > 0.70）
            float canopy = SdEllipse(u, v, 0.50f, 0.70f, 0.35f, 0.21f);
            canopy = Mathf.Max(canopy, 0.70f - v);
            c = Over(c, Paint(new Color(0.90f, 0.26f, 0.30f), canopy, 0.012f));

            // 伞尖 + 伞骨装饰
            c = Over(c, Paint(new Color(0.80f, 0.20f, 0.24f), SdBox(u, v, 0.50f, 0.915f, 0.012f, 0.03f, 0.01f), 0.010f));

            return c;
        }

        // ------------------------------------------------------------ 雨滴

        static Color RaindropShader(float u, float v)
        {
            float halfWidth;
            if (v < 0.34f)
            {
                float t = Mathf.Clamp((v - 0.34f) / 0.30f, -1f, 0f);
                halfWidth = 0.30f * Mathf.Sqrt(Mathf.Max(0f, 1f - t * t));
            }
            else
            {
                float t = Mathf.Clamp01((v - 0.34f) / 0.60f);
                halfWidth = 0.30f * Mathf.Pow(1f - t, 0.72f);
            }

            if (halfWidth <= 0.0001f) return Color.clear;

            float sd = Mathf.Abs(u - 0.5f) - halfWidth;
            Color body = Color.Lerp(new Color(0.62f, 0.85f, 1f), new Color(0.18f, 0.45f, 0.95f), Mathf.Clamp01(v));
            Color c = Paint(body, sd, 0.020f);

            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.55f), SdEllipse(u, v, 0.42f, 0.30f, 0.035f, 0.06f), 0.03f));
            return c;
        }

        // ------------------------------------------------------------ 背景

        static Color BackgroundShader(float u, float v)
        {
            Color top = new Color(0.60f, 0.79f, 0.98f);
            Color mid = new Color(0.33f, 0.58f, 0.92f);
            Color bottom = new Color(0.10f, 0.26f, 0.52f);

            Color c = v > 0.5f
                ? Color.Lerp(mid, top, (v - 0.5f) * 2f)
                : Color.Lerp(bottom, mid, v * 2f);

            // 几朵云（软椭圆）
            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.30f), SdEllipse(u, v, 0.20f, 0.82f, 0.11f, 0.055f), 0.06f));
            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.26f), SdEllipse(u, v, 0.26f, 0.79f, 0.08f, 0.045f), 0.06f));
            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.22f), SdEllipse(u, v, 0.72f, 0.88f, 0.13f, 0.05f), 0.07f));
            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.18f), SdEllipse(u, v, 0.55f, 0.70f, 0.09f, 0.035f), 0.06f));

            // 底部地面
            c = Over(c, Paint(new Color(0.16f, 0.30f, 0.24f, 0.85f), v - 0.10f, 0.02f));
            return c;
        }

        // ------------------------------------------------------------ HP 条

        static Color HpBackgroundShader(float u, float v)
        {
            Color c = Paint(new Color(0.07f, 0.11f, 0.20f, 0.95f), SdBox(u, v, 0.5f, 0.5f, 0.5f, 0.5f, 0.28f), 0.02f);
            c = Over(c, Paint(new Color(0.85f, 0.90f, 1f, 0.55f), Mathf.Abs(SdBox(u, v, 0.5f, 0.5f, 0.5f, 0.5f, 0.28f)) - 0.012f, 0.03f));
            return c;
        }

        static Color HpFillShader(float u, float v)
        {
            Color low = new Color(0.20f, 0.85f, 0.45f);
            Color high = new Color(0.45f, 1f, 0.60f);
            Color c = Color.Lerp(low, high, v);
            c = Paint(c, SdBox(u, v, 0.5f, 0.5f, 0.5f, 0.5f, 0.24f), 0.02f);
            c = Over(c, Paint(new Color(1f, 1f, 1f, 0.35f), SdBox(u, v, 0.5f, 0.68f, 0.48f, 0.10f, 0.05f), 0.03f));
            return c;
        }

        // ------------------------------------------------------------ 圆形按钮

        static Color ButtonShader(float u, float v, float direction)
        {
            Color c = Paint(new Color(1f, 0.83f, 0.20f, 0.95f), SdCircle(u, v, 0.5f, 0.5f, 0.46f), 0.012f);
            c = Over(c, Paint(new Color(1f, 0.95f, 0.65f, 0.9f), SdCircle(u, v, 0.5f, 0.5f, 0.40f), 0.02f));

            // 三角箭头
            float half = 0.13f;
            float centerX = 0.5f - direction * 0.02f;
            float y = (v - 0.5f) / half;

            bool inside;
            if (direction > 0f)
                inside = Mathf.Abs(y) <= 1f && (u >= centerX - half) && (u <= centerX - half + (1f - Mathf.Abs(y)) * half * 2f);
            else
                inside = Mathf.Abs(y) <= 1f && (u <= centerX + half) && (u >= centerX + half - (1f - Mathf.Abs(y)) * half * 2f);

            if (inside) c = Over(c, new Color(0.10f, 0.12f, 0.16f, 1f));
            return c;
        }
    }
}
