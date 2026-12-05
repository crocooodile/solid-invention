using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 命中特效：雨滴砸到玩家时，爆出几个很小的白色粒子（几帧就消失）。
    /// 老师的要求：不能是大方块，要细小、白色、转瞬即逝。
    /// </summary>
    public static class HitFx
    {
        static Material _material;
        static Texture2D _dot;

        public static void Spawn(Vector3 position, int count = 8)
        {
            var go = new GameObject("HitFx");
            go.transform.position = position;

            var ps = go.AddComponent<ParticleSystem>();

            // AddComponent 会自动开始播放，先停掉再改参数（否则 duration 改不了）
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            var main = ps.main;
            main.playOnAwake = false;
            main.duration = 0.2f;
            main.loop = false;
            main.startLifetime = 0.25f;
            main.startSpeed = 2f;
            main.startSize = 0.06f;
            main.startColor = Color.white;
            main.gravityModifier = 0f;
            main.maxParticles = 40;
            main.simulationSpace = ParticleSystemSimulationSpace.World;

            var emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

            var shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.02f;

            var renderer = ps.GetComponent<ParticleSystemRenderer>();
            if (renderer != null)
            {
                renderer.renderMode = ParticleSystemRenderMode.Billboard;
                renderer.sharedMaterial = SharedMaterial;
                renderer.sortingOrder = 20;
            }

            ps.Play();
            Object.Destroy(go, 0.8f);
        }

        static Material SharedMaterial
        {
            get
            {
                if (_material != null) return _material;

                string[] candidates =
                {
                    "Universal Render Pipeline/Particles/Unlit",
                    "Particles/Standard Unlit",
                    "Legacy Shaders/Particles/Alpha Blended",
                    "Sprites/Default",
                };

                Shader shader = null;
                for (int i = 0; i < candidates.Length && shader == null; i++)
                    shader = Shader.Find(candidates[i]);

                if (shader == null) shader = Shader.Find("Sprites/Default");

                _material = new Material(shader) { mainTexture = Dot };
                return _material;
            }
        }

        static Texture2D Dot
        {
            get
            {
                if (_dot != null) return _dot;

                const int size = 32;
                _dot = new Texture2D(size, size, TextureFormat.RGBA32, false);
                _dot.filterMode = FilterMode.Bilinear;

                var pixels = new Color[size * size];
                float c = (size - 1) * 0.5f;
                float r = size * 0.5f - 1f;

                for (int y = 0; y < size; y++)
                {
                    for (int x = 0; x < size; x++)
                    {
                        float dx = x - c, dy = y - c;
                        float d = Mathf.Sqrt(dx * dx + dy * dy);
                        float a = Mathf.Clamp01(r - d + 0.5f);
                        pixels[y * size + x] = new Color(1f, 1f, 1f, a);
                    }
                }

                _dot.SetPixels(pixels);
                _dot.Apply();
                return _dot;
            }
        }
    }
}
