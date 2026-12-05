using UnityEngine;

namespace Chapter8
{
    /// <summary>
    /// 音效播放：从 Assets/Resources/Audio 里读 wav，第一次调用时自动创建一个隐藏的 AudioSource。
    /// 想换成 FreeSound 下载的真实录音，覆盖同名文件即可：
    ///   Assets/Resources/Audio/RainDropSound.wav
    ///   Assets/Resources/Audio/CollisionSound.wav
    /// </summary>
    public static class Sound
    {
        static AudioSource _source;
        static AudioClip _drop;
        static AudioClip _hit;

        static void Ensure()
        {
            if (_source != null) return;

            var go = new GameObject("SoundPlayer");
            Object.DontDestroyOnLoad(go);

            _source = go.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;

            _drop = Resources.Load<AudioClip>("Audio/RainDropSound");
            _hit = Resources.Load<AudioClip>("Audio/CollisionSound");

            if (_drop == null) Debug.LogWarning("[Sound] 没找到 Resources/Audio/RainDropSound.wav");
            if (_hit == null) Debug.LogWarning("[Sound] 没找到 Resources/Audio/CollisionSound.wav");
        }

        /// <summary>雨滴落下/生成时的“滴”声。</summary>
        public static void PlayDrop(float volume = 0.35f)
        {
            Ensure();
            if (_drop != null) _source.PlayOneShot(_drop, volume);
        }

        /// <summary>雨滴砸到玩家时的撞击声。</summary>
        public static void PlayHit(float volume = 0.8f)
        {
            Ensure();
            if (_hit != null) _source.PlayOneShot(_hit, volume);
        }
    }
}
