using UnityEngine;

public class OscillateBackAndForth : MonoBehaviour
{
    public bool isLocal = true;
    public Vector3 targetPos1;
    public Vector3 targetPos2;
    public float lerpTime;
    public float pauseTime;

    private bool goingRight = true;
    private float timer = 0;
    private OscillateStage stage = OscillateStage.TO_POS_1;

    private enum OscillateStage
    {
        TO_POS_1 = 1,
        PAUSE_1 = 2,
        TO_POS_2 = 3,
        PAUSE_2 = 4
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (timer > 0) timer -= Time.deltaTime;

        if (timer <= 0)
        {
            stage = GetNextStage(stage);
            SetTimer(stage);
        }

        if (stage != OscillateStage.PAUSE_1 && stage != OscillateStage.PAUSE_2)
        {
            Vector3 targetPos = stage == OscillateStage.TO_POS_1 ? targetPos1 : targetPos2;

            if (isLocal)
            {
                transform.localPosition = Vector3.Lerp(transform.localPosition, targetPos, (lerpTime - timer) / lerpTime);
            }
            else
            {
                transform.position = Vector3.Lerp(transform.position, targetPos, (lerpTime - timer) / lerpTime);
            }
        }
    }

    private OscillateStage GetNextStage(OscillateStage stage)
    {
        switch (stage)
        {
            case OscillateStage.TO_POS_1:
                return OscillateStage.PAUSE_1;
            case OscillateStage.PAUSE_1:
                return OscillateStage.TO_POS_2;
            case OscillateStage.TO_POS_2:
                return OscillateStage.PAUSE_2;
            default:
                return OscillateStage.TO_POS_1;
        }
    }

    private void SetTimer(OscillateStage stage)
    {
        if (stage == OscillateStage.TO_POS_1 || stage == OscillateStage.TO_POS_2)
        {
            timer = lerpTime;
        }
        else
        {
            timer = pauseTime;
        }
    }
}
