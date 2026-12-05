using UnityEngine;
using UnityEngine.SceneManagement;

namespace Chapter8
{
    /// <summary>
    /// 结束场景：按 Esc 回到游戏场景（书本 9_4 的 Game_overDirector）。
    /// </summary>
    public class GameOverDirector : MonoBehaviour
    {
        public string gameSceneName = "Raindrop";

        void Update()
        {
            if (InputCompat.RestartPressed || InputCompat.CancelPressed)
                SceneManager.LoadScene(gameSceneName);
        }
    }
}
