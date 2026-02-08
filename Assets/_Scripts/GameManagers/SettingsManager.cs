using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{
    [SerializeField] private GameObject settingsMenu;

    [Header("Buttons")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button quitButton;

    [Header("Sensitvity UI")]
    [SerializeField] private Slider sensXSlider;
    [SerializeField] private TextMeshProUGUI sensXText;
    [SerializeField] private Slider sensYSlider;
    [SerializeField] private TextMeshProUGUI sensYText;

    [Header("Volume UI")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private TextMeshProUGUI masterVolumeText;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private TextMeshProUGUI musicVolumeText;
    [SerializeField] private Slider ambianceVolumeSlider;
    [SerializeField] private TextMeshProUGUI ambianceVolumeText;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private TextMeshProUGUI sfxVolumeText;

    //[Header("Other Settings UI")]
    //[SerializeField] private Toggle vsyncToggle;
    //[SerializeField] private TextMeshProUGUI vsyncText;
    //[SerializeField] private Toggle motionBlurToggle;
    //[SerializeField] private TextMeshProUGUI motionBlurText;
    //[SerializeField] private Color enabledTextColor;
    //[SerializeField] private Color disabledTextColor;

    private bool isSettingsOpen;
    private bool wasPlayerInputEnabled = true;
    private bool wasCursorLocked = true;
    private bool prevSfxWasPaused = false;
    private bool prevCutsceneWasPaused = false;

    private void OpenSettings()
    {
        isSettingsOpen = true;
        wasPlayerInputEnabled = InputManager.Instance.IsPlayerActionMapEnabled();
        InputManager.Instance.DisablePlayerActionMap();

        wasCursorLocked = Cursor.lockState == CursorLockMode.Locked;
        Cursor.lockState = CursorLockMode.None;

        settingsMenu.SetActive(true);
        Pause();
    }

    private void CloseSettings()
    {
        isSettingsOpen = false;
        if (wasPlayerInputEnabled) InputManager.Instance.EnablePlayerActionMap();
        if (wasCursorLocked) Cursor.lockState = CursorLockMode.Locked;

        settingsMenu.SetActive(false);
        UnPause();
    }

    private void QuitGame()
    {
        Application.Quit();
    }

    private void EscapePressed()
    {
        if (isSettingsOpen)
        {
            CloseSettings();
        }
        else
        {
            OpenSettings();
        }
    }

    private void Start()
    {
        // Initialize UI to match settings
        sensXSlider.value = GameSettings.sensX;
        sensYSlider.value = GameSettings.sensY;
        masterVolumeSlider.value = GameSettings.masterVolume;
        musicVolumeSlider.value = GameSettings.musicVolume;
        sfxVolumeSlider.value = GameSettings.sfxVolume;
        ambianceVolumeSlider.value = GameSettings.ambVolume;

        sensXText.text = GameSettings.sensX.ToString();
        sensYText.text = GameSettings.sensY.ToString();
        masterVolumeText.text = GameSettings.masterVolume.ToString() + "%";
        musicVolumeText.text = GameSettings.musicVolume.ToString() + "%";
        sfxVolumeText.text = GameSettings.sfxVolume.ToString() + "%";
        ambianceVolumeText.text = GameSettings.ambVolume.ToString() + "%";

        //UpdateVsync(GameSettings.vsync);
        //UpdateMotionBlur(GameSettings.motionBlur);

        // Set up slider events
        sensXSlider.onValueChanged.AddListener(delegate { UpdateSensX(); });
        sensYSlider.onValueChanged.AddListener(delegate { UpdateSensY(); });
        masterVolumeSlider.onValueChanged.AddListener(delegate { UpdateMasterVolume(); });
        musicVolumeSlider.onValueChanged.AddListener(delegate { UpdateMusicVolume(); });
        sfxVolumeSlider.onValueChanged.AddListener(delegate { UpdateSFXVolume(); });
        ambianceVolumeSlider.onValueChanged.AddListener(delegate { UpdateAmbienceVolume(); });

        // Set up Button events
        closeButton.onClick.AddListener(CloseSettings);
        quitButton.onClick.AddListener(QuitGame);
        if (settingsButton != null)
        {
            settingsButton.onClick.AddListener(OpenSettings);
        }

        // Set up toggle events
        //vsyncToggle.onValueChanged.AddListener(UpdateVsync);
        //motionBlurToggle.onValueChanged.AddListener(UpdateMotionBlur);
    }

    private void Update()
    {
        if (InputManager.Instance.GetEscapeInput())
        {
            EscapePressed();
        }
    }

    public void UpdateSensX()
    {
        GameSettings.sensX = (int)sensXSlider.value;
        sensXText.text = GameSettings.sensX.ToString();

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/ui");
    }

    public void UpdateSensY()
    {
        GameSettings.sensY = (int)sensYSlider.value;
        sensYText.text = GameSettings.sensY.ToString();

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/ui");
    }

    public void UpdateMasterVolume()
    {
        GameSettings.masterVolume = (int)masterVolumeSlider.value;
        masterVolumeText.text = GameSettings.masterVolume.ToString() + "%";

        AudioManager.Instance.SetMasterVolume(GameSettings.masterVolume / 100f);

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/ui");
    }

    public void UpdateMusicVolume()
    {
        GameSettings.musicVolume = (int)musicVolumeSlider.value;
        musicVolumeText.text = GameSettings.musicVolume.ToString() + "%";

        AudioManager.Instance.setMusicVolume(GameSettings.musicVolume / 100f);

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/ui");
    }

    public void UpdateSFXVolume()
    {
        GameSettings.sfxVolume = (int)sfxVolumeSlider.value;
        sfxVolumeText.text = GameSettings.sfxVolume.ToString() + "%";

        AudioManager.Instance.setSFXVolume(GameSettings.sfxVolume / 100f);

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/ui");
    }

    public void UpdateAmbienceVolume()
    {
        GameSettings.ambVolume = (int)ambianceVolumeSlider.value;
        ambianceVolumeText.text = GameSettings.ambVolume.ToString() + "%";

        AudioManager.Instance.setAmbienceVolume(GameSettings.ambVolume / 100f);

        // Slider sound
        //AudioManager.Instance.PlayOneShot("event:/SFX/UIHover");
    }

    //public void UpdateVsync(bool isEnabled)
    //{
    //    GameSettings.vsync = isEnabled;

    //    vsyncText.text = isEnabled ? "Enabled" : "Disabled";
    //    vsyncText.color = isEnabled ? enabledTextColor : disabledTextColor;
    //    QualitySettings.vSyncCount = isEnabled ? 1 : 0;
    //}

    //public void UpdateMotionBlur(bool isEnabled)
    //{
    //    MotionBlur motionBlur;
    //    Volume globalVolume = GameObject.Find("Global Volume").GetComponent<Volume>();
    //    globalVolume.profile.TryGet<MotionBlur>(out motionBlur);

    //    if (motionBlur == null)
    //    {
    //        Debug.LogError("Trying to modify motion blur settings but could not find motion blur instance.");
    //        return;
    //    }

    //    GameSettings.motionBlur = isEnabled;

    //    motionBlurText.text = isEnabled ? "Enabled" : "Disabled";
    //    motionBlurText.color = isEnabled ? enabledTextColor : disabledTextColor;

    //    motionBlur.active = isEnabled;
    //}

    private void Pause()
    {
        Time.timeScale = 0;
        prevSfxWasPaused = AudioManager.Instance.isEventsPaused[AudioManager.AudioType.SFX];
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, true);

        prevCutsceneWasPaused = AudioManager.Instance.isEventsPaused[AudioManager.AudioType.CUTSCENE];
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.CUTSCENE, true);
    }

    private void UnPause()
    {
        Time.timeScale = 1;
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.SFX, prevSfxWasPaused);
        AudioManager.Instance.SetAllEventPause(AudioManager.AudioType.CUTSCENE, prevCutsceneWasPaused);
    }
}