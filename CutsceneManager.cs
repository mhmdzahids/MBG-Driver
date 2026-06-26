using UnityEngine;
using UnityEngine.Video;

public class CutsceneManager : MonoBehaviour
{
    public static CutsceneManager Instance;

    [Header("Cutscene")]
    public GameObject cutscenePanel;
    public VideoPlayer videoPlayer;
    public GameObject skipButton;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    public void PlayVomitCutscene()
    {
        cutscenePanel.SetActive(true);
        skipButton.SetActive(true);
        videoPlayer.Play();
        videoPlayer.loopPointReached += EndCutscene;

        // Freeze car saat cutscene
        Time.timeScale = 0f;
    }

    public void SkipCutscene()
    {
        EndCutscene(videoPlayer);
    }

    private void EndCutscene(VideoPlayer vp)
    {
        cutscenePanel.SetActive(false);
        skipButton.SetActive(false);
        videoPlayer.Stop();
        Time.timeScale = 1f;
        videoPlayer.loopPointReached -= EndCutscene;
    }
}