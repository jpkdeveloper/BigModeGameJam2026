using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public enum TextIncomingEffects
{
    SEQUENTIAL_APPEARANCE,
    SEQUENTIAL_FADE,
    ALL_APPEARANCE,
    ALL_FADE,
    SEQUENTIAL_APPEARANCE_ADDITION,
}

public enum TextEffects
{
    NONE,
    SHAKE,
}

public enum TextOutgoingEffects
{
    ALL_DISAPPEAR,
    ALL_FADE,
}

public class TextDisplayer : MonoBehaviour
{
    public delegate void FinishedTextCallback();

    [SerializeField]
    private TMP_Text textDisplaySection;

    List<(TextSequence, (FinishedTextCallback, int))> textQueue = new List<(TextSequence, (FinishedTextCallback, int))>();
    private bool _isDisplayingText;
    private bool _hasTextChanged;

    private HashSet<string> alreadyDisplayedTexts = new HashSet<string>();

    private void Start()
    {
        textDisplaySection.maxVisibleCharacters = 0;
    }

    private void Update()
    {
        if (textQueue.Count > 0 && !_isDisplayingText)
        {
            StartCoroutine(DisplayText());
        }
    }

    public void ClearText()
    {
        StopAllCoroutines();
        textDisplaySection.text = string.Empty;
    }

    public void StartDisplayingText(TextSequence textSequence, bool overrideQueue, FinishedTextCallback method = null, int callbackIndex = -1)
    {
        if (!textSequence.canBeRetriggered && alreadyDisplayedTexts.Contains(textSequence.textSequenceID)) return;

        if (overrideQueue)
        {
            StopAllCoroutines();
            _isDisplayingText = false;
            textQueue.Insert(0, (textSequence, (method, callbackIndex)));
        }
        else
        {
            textQueue.Add((textSequence, (method, callbackIndex)));
        }
    }

    private IEnumerator DisplayText()
    {
        if (textQueue.Count == 0) yield break;

        TextSequence textToDisplay = textQueue[0].Item1;
        FinishedTextCallback method = textQueue[0].Item2.Item1;
        int callbackIndex = textQueue[0].Item2.Item2;
        callbackIndex = callbackIndex > 0 ? callbackIndex : textToDisplay.nodes.Count + callbackIndex;
        textQueue.RemoveAt(0);

        if (!textToDisplay.canBeRetriggered && alreadyDisplayedTexts.Contains(textToDisplay.textSequenceID)) yield break;

        _isDisplayingText = true;
        alreadyDisplayedTexts.Add(textToDisplay.textSequenceID);

        for (int i = 0; i < textToDisplay.nodes.Count; i++)
        {
            TextNode node = textToDisplay.nodes[i];
            if (node.playTextSfx) node.StartAudio();

            // start text effect
            Coroutine textEffectCoroutine = null;
            if (node.textEffect == TextEffects.SHAKE)
            {
                textEffectCoroutine = StartCoroutine(TextShake(node.shakeCurve, node.shakeAngleMultiplier, node.shakePause, node.delayBeforeEffect, node.textEffectDuration));
            }

            // text incoming behavior
            if (node.incomingEffect == TextIncomingEffects.SEQUENTIAL_APPEARANCE)
            {
                yield return SequentialAppearance(node.text, node.sequentualAppearancePause);
            }
            else if (node.incomingEffect == TextIncomingEffects.SEQUENTIAL_FADE)
            {
                yield return SequentualFadeIn(node.text, node.sequentualAppearancePause, node.fadeInDuration);
            }
            else if (node.incomingEffect == TextIncomingEffects.ALL_APPEARANCE)
            {
                AllAppear(node.text);
            }
            else if (node.incomingEffect == TextIncomingEffects.ALL_FADE)
            {
                yield return AllFadeIn(node.text, node.fadeInDuration);
            }
            else if (node.incomingEffect == TextIncomingEffects.SEQUENTIAL_APPEARANCE_ADDITION)
            {
                yield return SequentialAppearanceAddition(node.text, node.sequentualAppearancePause);
            }

            if (node.playTextSfx) node.StopAudio();
            yield return new WaitForSeconds(node.textDuration);

            // text on screen time
            if (!node.infiniteDuration)
            {
                // text outgoing behavior
                if (node.outgoingEffect == TextOutgoingEffects.ALL_DISAPPEAR)
                {
                    AllDisappear();
                }
                else if (node.outgoingEffect == TextOutgoingEffects.ALL_FADE)
                {
                    yield return AllFadeOut(node.fadeOutDuration);
                }

                // stop text effect
                if (textEffectCoroutine != null)
                {
                    StopCoroutine(textEffectCoroutine);
                }
            }

            if (method != null && i == callbackIndex)
            {
                method();
            }
        }

        _isDisplayingText = false;
    }

    #region incoming text effects

    private IEnumerator SequentialAppearance(string text, float pause)
    {
        textDisplaySection.text = text;
        _hasTextChanged = true;
        textDisplaySection.maxVisibleCharacters = 0;

        for (int i = 0; i < text.Length; i++)
        {
            textDisplaySection.maxVisibleCharacters += 1;

            yield return new WaitForSeconds(pause);
        }
    }

    private IEnumerator SequentialAppearanceAddition(string text, float pause)
    {
        textDisplaySection.text += text;
        _hasTextChanged = true;

        for (int i = 0; i < text.Length; i++)
        {
            textDisplaySection.maxVisibleCharacters += 1;

            yield return new WaitForSeconds(pause);
        }
    }

    private IEnumerator SequentualFadeIn(string text, float pause, float duration)
    {
        textDisplaySection.text = text;
        _hasTextChanged = true;

        textDisplaySection.maxVisibleCharacters = text.Length;
        textDisplaySection.ForceMeshUpdate();

        TMP_TextInfo textInfo = textDisplaySection.textInfo;
        for (int i = 0; i < textDisplaySection.textInfo.characterCount; i++)
        {
            SetLetterAlpha(textInfo, textInfo.characterInfo[i], 0);
        }

        for (int i = 0; i < textDisplaySection.textInfo.characterCount; i++)
        {
            if (!textInfo.characterInfo[i].isVisible) continue;

            if (i != textDisplaySection.textInfo.characterCount - 1)
            {
                StartCoroutine(FadeInLetter(textInfo, textInfo.characterInfo[i], duration));

                yield return new WaitForSeconds(pause);
            }
            else
            {
                yield return FadeInLetter(textInfo, textInfo.characterInfo[i], duration);
            }
        }
    }

    private IEnumerator FadeInLetter(TMP_TextInfo textInfo, TMP_CharacterInfo info, float duration)
    {
        int meshIndex = info.materialReferenceIndex;
        int vertexIndex = info.vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[meshIndex].colors32;

        float timer = 0;
        while (timer < duration)
        {
            byte alpha = (byte)Mathf.Floor(255 * (timer / duration));

            vertexColors[vertexIndex + 0].a = alpha;
            vertexColors[vertexIndex + 1].a = alpha;
            vertexColors[vertexIndex + 2].a = alpha;
            vertexColors[vertexIndex + 3].a = alpha;

            textDisplaySection.UpdateVertexData(TMP_VertexDataUpdateFlags.All);

            timer += Time.deltaTime;
            yield return null;
        }
    }

    private void SetLetterAlpha(TMP_TextInfo textInfo, TMP_CharacterInfo info, byte alpha)
    {
        int meshIndex = info.materialReferenceIndex;
        int vertexIndex = info.vertexIndex;
        Color32[] vertexColors = textInfo.meshInfo[meshIndex].colors32;

        vertexColors[vertexIndex + 0].a = alpha;
        vertexColors[vertexIndex + 1].a = alpha;
        vertexColors[vertexIndex + 2].a = alpha;
        vertexColors[vertexIndex + 3].a = alpha;

        textDisplaySection.UpdateVertexData(TMP_VertexDataUpdateFlags.All);
    }

    private void AllAppear(string text)
    {
        textDisplaySection.text = text;
        _hasTextChanged = true;
        textDisplaySection.maxVisibleCharacters = text.Length;
    }

    private IEnumerator AllFadeIn(string text, float duration)
    {
        textDisplaySection.text = text;
        _hasTextChanged = true;
        textDisplaySection.maxVisibleCharacters = text.Length;

        Color startCol = textDisplaySection.color;
        startCol.a = 0;
        Color targetCol = startCol;
        targetCol.a = 1;

        float timer = 0;
        while (timer < duration)
        {
            textDisplaySection.color = Color.Lerp(startCol, targetCol, timer / duration);

            timer += Time.deltaTime;
            yield return null;
        }
    }

    #endregion

    #region outgoing text effects

    private void AllDisappear()
    {
        textDisplaySection.text = "";
        textDisplaySection.maxVisibleCharacters = 0;
    }

    private IEnumerator AllFadeOut(float duration)
    {
        Color startCol = textDisplaySection.color;
        Color targetCol = startCol;
        targetCol.a = 0;

        float timer = 0;
        while (timer < duration)
        {
            textDisplaySection.color = Color.Lerp(startCol, targetCol, timer / duration);

            timer += Time.deltaTime;
            yield return null;
        }

        textDisplaySection.text = "";
        textDisplaySection.maxVisibleCharacters = 0;
        textDisplaySection.color = startCol;
    }

    #endregion

    #region text effects

    /// <summary>
    /// Structure to hold pre-computed animation data.
    /// </summary>
    private struct VertexAnim
    {
        public float angleRange;
        public float angle;
        public float speed;
    }

    private IEnumerator TextShake(float curveScale, float shakeAngleMultiplier, float shakePause, float delay, float duration)
    {
        textDisplaySection.ForceMeshUpdate();

        TMP_TextInfo textInfo = textDisplaySection.textInfo;

        Matrix4x4 matrix;

        int loopCount = 0;

        // Create an Array which contains pre-computed Angle Ranges and Speeds for a bunch of characters.
        VertexAnim[] vertexAnim = new VertexAnim[1024];
        for (int i = 0; i < 1024; i++)
        {
            vertexAnim[i].angleRange = Random.Range(10f, 25f);
            vertexAnim[i].speed = Random.Range(1f, 3f);
        }

        // Cache the vertex data of the text object as the Jitter FX is applied to the original position of the characters.
        TMP_MeshInfo[] cachedMeshInfo = textInfo.CopyMeshInfoVertexData();

        // Delay before starting shake effect
        if (delay > 0)
        {
            yield return new WaitForSeconds(delay);
        }

        float timer = 0;
        while (timer < duration)
        {
            // Get new copy of vertex data if the text has changed.
            if (_hasTextChanged)
            {
                // Update the copy of the vertex data for the text object.
                cachedMeshInfo = textInfo.CopyMeshInfoVertexData();

                _hasTextChanged = false;
            }

            int characterCount = textInfo.characterCount;

            // If No Characters then just yield and wait for some text to be added
            if (characterCount == 0)
            {
                yield return new WaitForSeconds(0.25f);
                continue;
            }


            for (int i = 0; i < characterCount; i++)
            {
                TMP_CharacterInfo charInfo = textInfo.characterInfo[i];

                // Skip characters that are not visible and thus have no geometry to manipulate.
                if (!charInfo.isVisible)
                    continue;

                // Retrieve the pre-computed animation data for the given character.
                VertexAnim vertAnim = vertexAnim[i];

                // Get the index of the material used by the current character.
                int materialIndex = textInfo.characterInfo[i].materialReferenceIndex;

                // Get the index of the first vertex used by this text element.
                int vertexIndex = textInfo.characterInfo[i].vertexIndex;

                // Get the cached vertices of the mesh used by this text element (character or sprite).
                Vector3[] sourceVertices = cachedMeshInfo[materialIndex].vertices;

                // Determine the center point of each character at the baseline.
                //Vector2 charMidBasline = new Vector2((sourceVertices[vertexIndex + 0].x + sourceVertices[vertexIndex + 2].x) / 2, charInfo.baseLine);
                // Determine the center point of each character.
                Vector2 charMidBasline = (sourceVertices[vertexIndex + 0] + sourceVertices[vertexIndex + 2]) / 2;

                // Need to translate all 4 vertices of each quad to aligned with middle of character / baseline.
                // This is needed so the matrix TRS is applied at the origin for each character.
                Vector3 offset = charMidBasline;

                Vector3[] destinationVertices = textInfo.meshInfo[materialIndex].vertices;

                destinationVertices[vertexIndex + 0] = sourceVertices[vertexIndex + 0] - offset;
                destinationVertices[vertexIndex + 1] = sourceVertices[vertexIndex + 1] - offset;
                destinationVertices[vertexIndex + 2] = sourceVertices[vertexIndex + 2] - offset;
                destinationVertices[vertexIndex + 3] = sourceVertices[vertexIndex + 3] - offset;

                vertAnim.angle = Mathf.SmoothStep(-vertAnim.angleRange, vertAnim.angleRange, Mathf.PingPong(loopCount / 25f * vertAnim.speed, 1f));
                Vector3 jitterOffset = new Vector3(Random.Range(-.25f, .25f), Random.Range(-.25f, .25f), 0);

                matrix = Matrix4x4.TRS(jitterOffset * curveScale, Quaternion.Euler(0, 0, Random.Range(-5f, 5f) * shakeAngleMultiplier), Vector3.one);

                destinationVertices[vertexIndex + 0] = matrix.MultiplyPoint3x4(destinationVertices[vertexIndex + 0]);
                destinationVertices[vertexIndex + 1] = matrix.MultiplyPoint3x4(destinationVertices[vertexIndex + 1]);
                destinationVertices[vertexIndex + 2] = matrix.MultiplyPoint3x4(destinationVertices[vertexIndex + 2]);
                destinationVertices[vertexIndex + 3] = matrix.MultiplyPoint3x4(destinationVertices[vertexIndex + 3]);

                destinationVertices[vertexIndex + 0] += offset;
                destinationVertices[vertexIndex + 1] += offset;
                destinationVertices[vertexIndex + 2] += offset;
                destinationVertices[vertexIndex + 3] += offset;

                vertexAnim[i] = vertAnim;
            }

            // Push changes into meshes
            for (int i = 0; i < textInfo.meshInfo.Length; i++)
            {
                textInfo.meshInfo[i].mesh.vertices = textInfo.meshInfo[i].vertices;
                textDisplaySection.UpdateGeometry(textInfo.meshInfo[i].mesh, i);
            }

            loopCount += 1;

            timer += shakePause;
            yield return new WaitForSeconds(shakePause);
        }
    }

    #endregion
}