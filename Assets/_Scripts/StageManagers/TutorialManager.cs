using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private float spawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;
    [SerializeField] private int initalSpawnCount = 20;
    [SerializeField] private GameObject player;
    [SerializeField] private AdventurerBehavior enemy;
    private Creature enemyCreature;
    private Entity playerEntity;
    private PlayerController playerController;

    [SerializeField] private Trigger enemyTrigger;
    [SerializeField] private PlayableDirector guildBoardPlayable;
    [SerializeField] private GameObject guildBoard;

    private float spawnTimer = 0;

    private bool finishedTutorial = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();
        playerController = player.GetComponent<PlayerController>();
        enemyCreature = enemy.GetComponent<Creature>();

        enemyTrigger.OnTrigger += StartEnemyMove;
        enemyCreature.OnSlip += FinishedTutorial;

        Cursor.lockState = CursorLockMode.Locked;

        EntitySpawner.Instance.RandomSpawn("prop", initalSpawnCount, 0.6f);

        // Limit player max size for tutorial
        playerEntity.maxSize = 3;
        // Disable player death for tutorial
        playerController.canDie = false;
        // Disable adventurer first
        enemy.enableBehavior = false;

        // Enable player controls and fade from black screen
        InputManager.Instance.EnablePlayerActionMap();

        UIHelpers.Instance.EndBlackScreen(5, false);
    }

    // Update is called once per frame
    void Update()
    {
        if (spawnTimer > 0) spawnTimer -= Time.deltaTime;

        if (spawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size - playerEntity.absorbableSizeDifference) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop",burstSpawnCount, 0.6f);
            spawnTimer = spawnCooldown;
        }

        // Audio params
        AudioManager.Instance.SetEventParameter(AudioManager.AudioType.MUSIC, "main_music", "size", Mathf.Min((playerEntity.size - playerEntity.minSize) / 1, 2));
    }

    private void StartEnemyMove()
    {
        enemy.enableBehavior = true;
    }

    private void FinishedTutorial()
    {
        if (finishedTutorial) return;

        finishedTutorial = true;

        StartCoroutine(EndTutorial());
    }

    private IEnumerator EndTutorial()
    {
        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 5, -1, 0.3f);

        enemy.enableBehavior = false;
        yield return new WaitForSeconds(5);

        yield return UIHelpers.Instance.StartBlackScreen(5);
        InputManager.Instance.DisablePlayerActionMap();
        yield return new WaitForSeconds(3);

        guildBoard.SetActive(true);

        UIHelpers.Instance.EndBlackScreen(5);
        // Cutscene audio
        AudioManager.Instance.StartEvent(AudioManager.AudioType.SFX, "event:/MUS/poster1", releaseImmediately: true);
        yield return new WaitForSeconds(5);

        guildBoardPlayable.Play();

        yield return new WaitUntil(() => guildBoardPlayable.state != PlayState.Playing);

        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 3, -1, 1);

        yield return UIHelpers.Instance.StartBlackScreen(4);

        // Fade cutscene audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.SFX, "event:/MUS/poster1", 3, -1, 0);

        yield return new WaitForSeconds(3);

        // Stop cutscene audio
        AudioManager.Instance.StopEvent(AudioManager.AudioType.SFX, "event:/MUS/poster1");

        SceneManager.LoadScene("Forest", LoadSceneMode.Single);
    }
}
