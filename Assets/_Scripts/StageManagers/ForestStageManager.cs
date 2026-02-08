using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ForestStageManager : MonoBehaviour
{
    [Header("Spawn Attributes")]
    [SerializeField] private bool enableEntitySpawning = true;
    [SerializeField] private int initialSpawnAmount = 20;
    [SerializeField] private float propSpawnCooldown = 5;
    [SerializeField] private float spawnIfLessThanNumConsumableEntitiesCount = 4;
    [SerializeField] private int burstSpawnCount = 5;

    [SerializeField] private int environmentSpawnAmount = 30;

    [SerializeField] private float targetNumHostiles = 5;
    [SerializeField] private float hostileSpawnCooldown = 5;
    [SerializeField] private int hostileSpawnAmount = 2;

    [SerializeField] private int numEnvLeftForNextStage = 20;

    [SerializeField] private float targetNumCreatures = 20;
    [SerializeField] private float creatureSpawnCooldown = 3;
    [SerializeField] private int creatureSpawnAmount = 2;

    [Header("Other")]
    [SerializeField] private GameObject player;
    [SerializeField] private float adventurerSize;

    [Header("Cutscenes")]
    [SerializeField] private PlayableDirector guildBoardPlayable;
    [SerializeField] private GameObject guildBoard;
    [SerializeField] private PlayDialogueTrigger dialogue;
    [SerializeField] private GameObject poster2;
    [SerializeField] private GameObject poster3;
    [SerializeField] private GameObject deathPoster;
    [SerializeField] private TextSequence poster2Seq;
    [SerializeField] private TextSequence poster3Seq;
    [SerializeField] private TextSequence deathSeq;
    [SerializeField] private List<Image> shadows;

    private Entity playerEntity;
    private PlayerController playerController;

    private float propSpawnTimer = 0;
    private float hostileSpawnTimer = 30;
    private float creatureSpawnTimer = 0;

    private bool hasEatenAdventurerBefore = false;
    private bool stageOver = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerEntity = player.GetComponent<Entity>();
        playerController = player.GetComponent<PlayerController>();

        Cursor.lockState = CursorLockMode.Locked;

        playerController.OnDeath += () => { StartCoroutine(PlayerDied()); };

        // Initial spawning
        EntitySpawner.Instance.RandomSpawn("prop", initialSpawnAmount, playerEntity.size);
        EntitySpawner.Instance.RandomSpawn("environment", environmentSpawnAmount, playerEntity.size);

        StartCoroutine(StartStage());

        // Audio
        AudioManager.Instance.StartEvent(AudioManager.AudioType.MUSIC, "event:/MUS/music", 1, "main_music");
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "main_music", 5, 0, 1);
    }

    // Update is called once per frame
    void Update()
    {
        if (stageOver) return;

        if (propSpawnTimer > 0) propSpawnTimer -= Time.deltaTime;
        if (hostileSpawnTimer > 0) hostileSpawnTimer -= Time.deltaTime;
        if (creatureSpawnTimer > 0) creatureSpawnTimer -= Time.deltaTime;

        if (enableEntitySpawning && propSpawnTimer <= 0 && EntitySpawner.Instance.GetNumSmallerSpawnedObjects(playerEntity.size - playerEntity.absorbableSizeDifference) < spawnIfLessThanNumConsumableEntitiesCount)
        {
            EntitySpawner.Instance.RandomSpawn("prop", burstSpawnCount, playerEntity.size);
            propSpawnTimer = propSpawnCooldown;
        }

        if (enableEntitySpawning && hostileSpawnTimer <= 0 && EntitySpawner.Instance.GetTotalEntitiesInScene("hostiles") < targetNumHostiles)
        {
            Debug.Log("Spawning hostiles");
            EntitySpawner.Instance.RandomSpawn("hostiles", hostileSpawnAmount, playerEntity.size);
            hostileSpawnTimer = hostileSpawnCooldown;
        }

        if (enableEntitySpawning && creatureSpawnTimer <= 0 && EntitySpawner.Instance.GetTotalEntitiesInScene("creature") < targetNumCreatures)
        {
            Debug.Log("Spawning creatures");
            EntitySpawner.Instance.RandomSpawn("creature", creatureSpawnAmount, playerEntity.size);
            creatureSpawnTimer = creatureSpawnCooldown;
        }

        if (CheckPlayerCanEatAdventurer() && playerController.consumeSizeForTrail)
        {
            playerController.consumeSizeForTrail = false;
            playerController.canTakeDamage = false;
        }

        if (!hasEatenAdventurerBefore && playerController.ateAdventurer)
        {
            StartCoroutine(StartMidStage());
            hasEatenAdventurerBefore = true;
        }

        if (!stageOver && EntitySpawner.Instance.GetTotalEntitiesInScene("environment") < numEnvLeftForNextStage)
        {
            StartCoroutine(StartNextStage());
            stageOver = true;
        }

        // Audio params
        AudioManager.Instance.SetEventParameter(AudioManager.AudioType.MUSIC, "main_music", "size", Mathf.Min((playerEntity.size - playerEntity.minSize) / 1, 2));
    }

    public bool CheckPlayerCanEatAdventurer()
    {
        return playerEntity.size - playerEntity.absorbableSizeDifference >= adventurerSize;
    }

    private IEnumerator StartStage()
    {
        InputManager.Instance.DisablePlayerActionMap();

        UIHelpers.Instance.StartBlackScreen(0);
        yield return new WaitForSeconds(3);

        // Enable player controls and fade from black screen
        InputManager.Instance.EnablePlayerActionMap();

        UIHelpers.Instance.EndBlackScreen(5, false);
    }

    private IEnumerator StartMidStage()
    {
        ResetShadows();

        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "main_music", 3, -1, 0);
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 3, -1, 0);

        yield return UIHelpers.Instance.StartBlackScreen(5);

        InputManager.Instance.DisablePlayerActionMap();

        yield return new WaitForSeconds(3);

        guildBoard.SetActive(true);
        poster2.SetActive(true);
        poster3.SetActive(false);
        deathPoster.SetActive(false);
        dialogue.textSequence = poster2Seq;
        dialogue.sfx = "event:/MUS/poster2_vo";

        UIHelpers.Instance.EndBlackScreen(5);

        // Pause sfx
        AudioManager.Instance.allowPlayOneShots = false;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, true);

        // Cutscene audio
        AudioManager.Instance.StartEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster2", releaseImmediately: true);
        yield return new WaitForSeconds(5);

        guildBoardPlayable.Play();

        yield return new WaitUntil(() => guildBoardPlayable.state != PlayState.Playing);
        yield return UIHelpers.Instance.StartBlackScreen(4);

        yield return new WaitForSeconds(3);

        guildBoard.SetActive(false);
        InputManager.Instance.EnablePlayerActionMap();

        UIHelpers.Instance.EndBlackScreen(5);

        // Enable sfx again
        AudioManager.Instance.allowPlayOneShots = true;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, false);
        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "main_music", 3, -1, 1);
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 3, -1, 1);
        // Stop cutscene audio
        AudioManager.Instance.StopEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster2");

        // Parameters adjustments for stage 1.5
        targetNumHostiles = 30;
        hostileSpawnCooldown = 2;
        hostileSpawnAmount = 2;
        hostileSpawnTimer = 0;
        playerController.alwaysEnableTrail = true;
    }

    private IEnumerator StartNextStage()
    {
        ResetShadows();

        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "main_music", 3, -1, 0);
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 3, -1, 0);

        yield return UIHelpers.Instance.StartBlackScreen(5);

        InputManager.Instance.DisablePlayerActionMap();

        yield return new WaitForSeconds(3);

        guildBoard.SetActive(true);
        poster2.SetActive(false);
        poster3.SetActive(true);
        deathPoster.SetActive(false);
        dialogue.textSequence = poster3Seq;
        dialogue.sfx = "";

        UIHelpers.Instance.EndBlackScreen(5);

        // Pause sfx
        AudioManager.Instance.allowPlayOneShots = false;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, true);

        // Cutscene audio
        AudioManager.Instance.StartEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster3", releaseImmediately: true);
        yield return new WaitForSeconds(5);

        guildBoardPlayable.Play();

        yield return new WaitUntil(() => guildBoardPlayable.state != PlayState.Playing);
        yield return UIHelpers.Instance.StartBlackScreen(4);

        yield return new WaitForSeconds(3);

        // Enable sfx again
        AudioManager.Instance.allowPlayOneShots = true;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, false);
        // Stop Audio
        AudioManager.Instance.StopEvent(AudioManager.AudioType.MUSIC, "main_music");
        AudioManager.Instance.StopEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster3");

        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    private IEnumerator PlayerDied()
    {
        ResetShadows();

        // Fade Audio
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.MUSIC, "main_music", 3, -1, 0.3f);
        AudioManager.Instance.FadeEventVolume(AudioManager.AudioType.AMBIENCE, "nature", 3, -1, 0.3f);

        InputManager.Instance.DisablePlayerActionMap();

        yield return UIHelpers.Instance.StartBlackScreen(5);

        yield return new WaitForSeconds(3);

        guildBoard.SetActive(true);
        poster2.SetActive(false);
        poster3.SetActive(false);
        deathPoster.SetActive(true);
        dialogue.textSequence = deathSeq;
        dialogue.sfx = "";

        UIHelpers.Instance.EndBlackScreen(5);

        // Pause sfx
        AudioManager.Instance.allowPlayOneShots = false;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, true);

        // Cutscene audio
        AudioManager.Instance.StartEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster3", releaseImmediately: true);
        yield return new WaitForSeconds(5);

        guildBoardPlayable.Play();

        yield return new WaitUntil(() => guildBoardPlayable.state != PlayState.Playing);
        yield return UIHelpers.Instance.StartBlackScreen(5);

        yield return new WaitForSeconds(3);

        // Enable sfx again
        AudioManager.Instance.allowPlayOneShots = true;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, false);
        // Stop Audio
        AudioManager.Instance.StopEvent(AudioManager.AudioType.MUSIC, "main_music");
        AudioManager.Instance.StopEvent(AudioManager.AudioType.CUTSCENE, "event:/MUS/poster3");

        SceneManager.LoadScene("MainMenu", LoadSceneMode.Single);
    }

    private void ResetShadows()
    {
        foreach (Image shadow in shadows)
        {
            shadow.color = new Color(255, 255, 255, 0);
        }
    }
}
