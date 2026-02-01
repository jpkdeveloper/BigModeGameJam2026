using Unity.Cinemachine;
using UnityEngine;

public class UpdateCinemachineRadius : MonoBehaviour
{
    [SerializeField] private float baseRadius = 5;
    [SerializeField] private Entity slimeEntity;
    [SerializeField] private CinemachineOrbitalFollow orbit;

    // Update is called once per frame
    void Update()
    {
        if (slimeEntity != null)
        {
            orbit.Radius = baseRadius + (slimeEntity.size - slimeEntity.minSize);
        }
    }
}
