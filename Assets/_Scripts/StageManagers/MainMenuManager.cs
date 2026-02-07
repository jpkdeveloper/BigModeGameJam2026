using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button quitButton;
    [SerializeField] private List<TextMeshProUGUI> textsToFade;
    [SerializeField] private List<Color> colorsToFade;
    [SerializeField] private List<GameObject> panelsToHideInBeginning;

    [SerializeField] private PlayableDirector pd;
    [SerializeField] private GameObject cutscene;

    [SerializeField] private TimelineAsset openingLoop;
    [SerializeField] private TimelineAsset openingCutscene;

    private bool startedGame = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);

        Cursor.lockState = CursorLockMode.None;

        StartCoroutine(StartMenu());

        // Stop all previous audio
        AudioManager.Instance.StopAllEvents(new List<AudioManager.AudioType> { AudioManager.AudioType.AMBIENCE, AudioManager.AudioType.MUSIC, AudioManager.AudioType.SFX });

        // Start amb
        AudioManager.Instance.StartEvent(AudioManager.AudioType.AMBIENCE, "event:/AMB/amb_nature", 1, "nature");
        AudioManager.Instance.StartEvent(AudioManager.AudioType.MUSIC, "event:/MUS/menu_music", 1, "menu_music");
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void StartGame()
    {
        startedGame = true;
    }

    private IEnumerator StartMenu()
    {
        yield return UIHelpers.Instance.StartBlackScreen(0);
        UIHelpers.Instance.EndBlackScreen(5);

        cutscene.SetActive(true);
        foreach (GameObject obj in panelsToHideInBeginning)
        {
            obj.SetActive(false);
        }

        pd.playableAsset = openingLoop;
        pd.Play();

        yield return new WaitUntil(() => startedGame);

        // Fade music param
        AudioManager.Instance.FadeEventParam(AudioManager.AudioType.MUSIC, "menu_music", "start", 10, 0, 1);

        foreach (GameObject obj in panelsToHideInBeginning)
        {
            obj.SetActive(true);
        }

        StartCoroutine(fadeButtonsAndTitle(2.5f));
        double prevTime = pd.time;
        pd.playableAsset = openingCutscene;
        pd.extrapolationMode = DirectorWrapMode.None;
        pd.RebuildGraph();
        pd.time = prevTime;
        pd.Resume();

        yield return new WaitUntil(() => pd.state != PlayState.Playing);

        // Fade and stop menu music
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "menu_music", 3, -1, 0);

        yield return new WaitForSeconds(3);

        // Stop menu music
        AudioManager.Instance.StopEvent(AudioManager.AudioType.MUSIC, "menu_music");

        SceneManager.LoadScene("Tutorial", LoadSceneMode.Single);
    }

    private IEnumerator fadeButtonsAndTitle(float duration)
    {
        startButton.enabled = false;
        settingsButton.enabled = false;
        quitButton.enabled = false;

        float timer = 0;
        while (timer < duration)
        {
            for (int i = 0; i < textsToFade.Count; i++)
            {
                var text = textsToFade[i];
                var startColor = colorsToFade[i];
                var targetColor = colorsToFade[i];
                targetColor.a = 0;

                text.color = Color.Lerp(startColor, targetColor, timer / duration);
            }

            timer += Time.deltaTime;
            yield return null;
        }

        for (int i = 0; i < textsToFade.Count; i++)
        {
            var text = textsToFade[i];
            var targetColor = colorsToFade[i];
            targetColor.a = 0;

            text.color = targetColor;
        }
    }
}
