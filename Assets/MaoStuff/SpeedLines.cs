using UnityEngine;
using UnityEngine.VFX;

public class SpeedLines : MonoBehaviour
{
    public VisualEffect vfx;

    public void Play(float particleSize)
    {
        vfx.SendEvent("OnPlay");
    }

    public void Stop()
    {
        vfx.SendEvent("OnStop");
    }

}
