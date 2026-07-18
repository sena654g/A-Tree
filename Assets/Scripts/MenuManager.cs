using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [Header("ƒpƒlƒ‹")]
    public GameObject homePanel;
    public GameObject stageSelectPanel;
    public GameObject howToPlayPanel;

    public void ShowStageSelect()
    {
        homePanel.SetActive(false);
        stageSelectPanel.SetActive(true);
        howToPlayPanel.SetActive(false);
    }

    public void ShowHowToPlay()
    {
        homePanel.SetActive(false);
        stageSelectPanel.SetActive(false);
        howToPlayPanel.SetActive(true);
    }

    public void ShowHome()
    {
        homePanel.SetActive(true);
        stageSelectPanel.SetActive(false);
        howToPlayPanel.SetActive(false);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
    UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}