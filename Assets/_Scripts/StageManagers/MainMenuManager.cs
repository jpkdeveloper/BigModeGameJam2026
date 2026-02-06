using System.Collections;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuManager : MonoBehaviour
{
    [SerializeField] private Button startButton;
    [SerializeField] private Button quitButton;

    [SerializeField] private PlayableDirector pd;
    [SerializeField] private GameObject cutscene;

    private bool startedGame = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startButton.onClick.AddListener(StartGame);
        quitButton.onClick.AddListener(QuitGame);

        StartCoroutine(InitialSequence());
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void StartGame()
    {
        Debug.Log("Start game");
    }

    private IEnumerator InitialSequence()
    {
        cutscene.SetActive(true);
        pd.Play();

        //yield return new WaitUntil(() => pd. == );

        yield return new WaitForSeconds(3);
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "event:/Music/Tutorial", 1, -1, 1);

        SceneManager.LoadScene("TutorialScene", LoadSceneMode.Single);
    }
}
