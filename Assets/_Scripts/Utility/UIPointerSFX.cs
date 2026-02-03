using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class UIPointerSFX : MonoBehaviour, IPointerEnterHandler, IPointerUpHandler, IPointerClickHandler
{
    public bool enablePointerEnter = false;
    public bool enablePointerUp = false;
    public bool enablePointerClick = false;

    public float sfxVolume = 0.6f;
    public string enterSfx = "event:/SFX/UIHover";
    public string upSfx = "event:/SFX/UIHover";
    public string clickSfx = "event:/SFX/UISelect";

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (enablePointerEnter)
        {
            AudioManager.Instance.PlayOneShot(enterSfx);
        }
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if (enablePointerUp)
        {
            AudioManager.Instance.PlayOneShot(enterSfx);
        }
    }

    public void OnPointerClick(PointerEventData pointerEventData)
    {
        //Use this to tell when the user left-clicks on the Button
        if (enablePointerClick && pointerEventData.button == PointerEventData.InputButton.Left)
        {
            AudioManager.Instance.PlayOneShot(clickSfx);
        }
    }
}