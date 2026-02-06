using UnityEngine;

public class PlayDialogueTrigger : MonoBehaviour
{
    [SerializeField] private TextDisplayer textDisplayer;
    [SerializeField] private TextSequence textSequence;

    public void PlayDialogue()
    {
        textDisplayer.StartDisplayingText(textSequence, true);
    }
}
