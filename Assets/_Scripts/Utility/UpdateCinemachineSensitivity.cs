using Unity.Cinemachine;
using UnityEngine;

public class UpdateCinemachineSensitivity : MonoBehaviour
{
    [SerializeField] private CinemachineInputAxisController controller;

    // Update is called once per frame
    void Update()
    {
        UpdateInputController();
    }

    void UpdateInputController()
    {
        foreach (var c in controller.Controllers)
        {
            c.Enabled = InputManager.Instance.IsPlayerActionMapEnabled();

            if (c.Name.Contains("Orbit X"))
            {
                c.Input.Gain = GameSettings.sensX;
            }
            else if (c.Name.Contains("Orbit Y"))
            {
                c.Input.Gain = -GameSettings.sensY;
            }
        }
    }
}