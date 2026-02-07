using UnityEngine;

public class PlayDialogueTrigger : MonoBehaviour
{
    [SerializeField] private TextDisplayer textDisplayer;
    public TextSequence textSequence;

    public void PlayDialogue()
    {
        textDisplayer.StartDisplayingText(textSequence, true);
    }
}
