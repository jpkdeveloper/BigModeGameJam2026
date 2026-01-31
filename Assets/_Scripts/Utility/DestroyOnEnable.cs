using UnityEngine;

public class DestroyOnEnable : MonoBehaviour
{
    public float delay = 4;

    // Update is called once per frame
    void Update()
    {
        if (delay > 0) delay-= Time.deltaTime;

        if (delay <= 0)
        {
            Destroy(gameObject);
        }
    }
}
