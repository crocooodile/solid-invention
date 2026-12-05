using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chapter8
{
    /// <summary>
    /// 游戏状态：HP、存活时间、结束判定、重开。
    /// HP 归零 → 触发 OnGameOver，生成器停止、玩家停止响应。
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public int maxHp = 100;
        public int damagePerDrop = 20;

        public int Hp { get; private set; }
        public bool IsGameOver { get; private set; }
        public float SurviveTime { get; private set; }

        public event Action<int, int> OnHpChanged;
        public event Action OnGameOver;

        void Awake()
        {
            Instance = this;
            Hp = maxHp;
            IsGameOver = false;
            SurviveTime = 0f;
        }

        void Start()
        {
            if (OnHpChanged != null) OnHpChanged(Hp, maxHp);
        }

        void Update()
        {
            if (!IsGameOver) SurviveTime += Time.deltaTime;
        }

        /// <summary>被雨滴砸中一次。</summary>
        public void Damage(int drops)
        {
            if (IsGameOver) return;

            Hp = Mathf.Max(0, Hp - damagePerDrop * drops);
            if (OnHpChanged != null) OnHpChanged(Hp, maxHp);

            if (Hp <= 0) EndGame();
        }

        void EndGame()
        {
            if (IsGameOver) return;
            IsGameOver = true;
            if (OnGameOver != null) OnGameOver();
        }

        public void Restart()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}
