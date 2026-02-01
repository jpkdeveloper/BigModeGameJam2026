using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "TextNode")]
public class TextNode : ScriptableObject
{
    [TextArea(3, 10)]
    public string text;

    public float textDuration;
    public bool infiniteDuration = false;

    public TextIncomingEffects incomingEffect;
    public TextEffects textEffect;
    public TextOutgoingEffects outgoingEffect;

    public float fadeInDuration = 2; // Time to fade text in
    public float fadeOutDuration = 2; // Time to fade text out
    public float sequentualAppearancePause = 0.025f; // Time between sequential appearance of letters
    public float shakeCurve = 1; // determines curve of shake effect
    public float shakeAngleMultiplier = 1; // multiplier for shake angle
    public float shakePause = 0.1f; // Time between shake animation
    public float delayBeforeEffect = 0; // How long before text effect kicks in
    public float textEffectDuration = 2; // Duration text effect lasts

    public string textSfxEventName;
    public bool playTextSfx = false;

    public void StartAudio()
    {
        AudioManager.Instance.StartEvent(AudioManager.AudioType.SFX, textSfxEventName);
        AudioManager.Instance.SetEventParameter(AudioManager.AudioType.SFX, textSfxEventName, "Talking", 1);
    }

    public void StopAudio()
    {
        AudioManager.Instance.StopEvent(AudioManager.AudioType.SFX, textSfxEventName);
    }
}