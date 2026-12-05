using UnityEngine;

namespace Chapter8
{
    /// <summary>取 Unity 内置字体，供 UI Text 使用（不同版本内置字体名字不同，这里都试一遍）。</summary>
    public static class FontHelper
    {
        static Font _font;

        public static Font Default
        {
            get
            {
                if (_font != null) return _font;

                try { _font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf"); } catch { }
                if (_font == null)
                {
                    try { _font = Resources.GetBuiltinResource<Font>("Arial.ttf"); } catch { }
                }

                return _font;
            }
        }
    }
}
