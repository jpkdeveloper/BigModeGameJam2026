using UnityEngine;

public class DestroyOnEnable : MonoBehaviour
{
    public float delay;

    private float countdown = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        countdown = delay;
    }

    // Update is called once per frame
    void Update()
    {
        if (countdown > 0) countdown--;

        if (countdown <= 0)
        {
            Destroy(gameObject);
        }
    }
}
