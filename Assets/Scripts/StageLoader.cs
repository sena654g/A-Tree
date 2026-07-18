using UnityEngine;
using UnityEngine.SceneManagement;

public class StageLoader : MonoBehaviour
{
    public void LoadFloatingIsland()
    {
        StartCoroutine(LoadStageRoutine("FloatingIsland"));
    }

    public void LoadSnowNight()
    {
        StartCoroutine(LoadStageRoutine("SnowNight"));
    }

    System.Collections.IEnumerator LoadStageRoutine(string stageSceneName)
    {
        // Coreをロード(まだロードされてなければ)
        if (!SceneManager.GetSceneByName("Core").isLoaded)
        {
            yield return SceneManager.LoadSceneAsync("Core", LoadSceneMode.Additive);
        }

        // 選んだステージをロード
        yield return SceneManager.LoadSceneAsync(stageSceneName, LoadSceneMode.Additive);

        // メニューシーンをアンロード
        yield return SceneManager.UnloadSceneAsync("MenuScene");
    }
}