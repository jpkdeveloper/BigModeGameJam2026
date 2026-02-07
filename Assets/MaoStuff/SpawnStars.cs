using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class SpawnStars : MonoBehaviour
{
    private VisualEffect vfx;
    
    void Awake()
    {
        if (vfx == null)
            vfx = GetComponent<VisualEffect>();

    }

    public void Play()
    {
        vfx.SendEvent("OnPlay");
    }

}
