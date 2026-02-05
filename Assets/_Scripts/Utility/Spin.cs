using UnityEngine;

public class Spin : MonoBehaviour
{
    [SerializeField] private float spinSpeed = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0, -20 * Time.deltaTime * spinSpeed, 0, Space.Self);
    }
}
