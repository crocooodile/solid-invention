using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 背景：优先使用 SpriteRenderer 上已拖好的图；没有就现画一张渐变天空，
    /// 并按相机视口自动放大到铺满屏幕（换分辨率/换手机比例都不会露边）。
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class BackgroundView : MonoBehaviour
    {
        public Camera targetCamera;

        void Awake()
        {
            var sr = GetComponent<SpriteRenderer>();
            if (sr.sprite == null) sr.sprite = ArtFactory.Background;
            sr.sortingOrder = -10;

            var cam = targetCamera != null ? targetCamera : Camera.main;
            if (cam == null || sr.sprite == null) return;

            float worldHeight = cam.orthographic ? cam.orthographicSize * 2f : 10f;
            float worldWidth = worldHeight * cam.aspect;

            Vector2 spriteSize = sr.sprite.bounds.size;
            if (spriteSize.x <= 0.001f || spriteSize.y <= 0.001f) return;

            float scale = Mathf.Max(worldWidth / spriteSize.x, worldHeight / spriteSize.y);
            transform.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
