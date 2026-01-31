using UnityEngine;
using UnityEngine.VFX;

[RequireComponent(typeof(VisualEffect))]
public class SlimeHit : MonoBehaviour
{
    private VisualEffect vfx;

    void Awake()
    {
        if (vfx == null)
            vfx = GetComponent<VisualEffect>();

        //Test
        //Play(2);
    }

    public void Play(float particleSize)
    {
        vfx.SetFloat("DecalSizeMultiplier", particleSize);
        vfx.SetFloat("SlimeSizeMultiplier", particleSize);

        vfx.SendEvent("OnPlay");

        Destroy(gameObject, 5f);
    }
}
