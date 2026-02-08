using UnityEngine;

public class PlayDialogueTrigger : MonoBehaviour
{
    [SerializeField] private TextDisplayer textDisplayer;
    public TextSequence textSequence;
    public string sfx;

    public void PlayDialogue()
    {
        if (textSequence != null) textDisplayer.StartDisplayingText(textSequence, true);

        if (!string.IsNullOrEmpty(sfx))
        {
            AudioManager.Instance.StartEvent(AudioManager.AudioType.CUTSCENE, sfx, releaseImmediately: true);
        }
    }
}
