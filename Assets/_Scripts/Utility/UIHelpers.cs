using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIHelpers : MonoBehaviour
{
    private static UIHelpers _instance;
    public static UIHelpers Instance
    {
        get
        {
            if (_instance == null)
            {
                Debug.LogError("UIHelpers is null");
            }

            return _instance;
        }
    }

    private void OnDisable()
    {
        _instance = null;
    }

    private void OnEnable()
    {
        if (_instance == this)
        {
            return;
        }
        else if (_instance == null)
        {
            _instance = this;
        }
        else
        {
            Debug.Log("UIHelpers already exists");
            Destroy(gameObject);
        }
    }

    [SerializeField] private Image blackScreen;

    public Coroutine StartBlackScreen(float speed, bool startFromCurrent = true)
    {
        Color startColor = startFromCurrent ? blackScreen.color : new Color(0, 0, 0, 0);
        return StartCoroutine(SetBlackScreen(speed, new Color(0, 0, 0, 1), startColor));
    }

    public Coroutine EndBlackScreen(float speed, bool startFromCurrent = true)
    {
        Color startColor = startFromCurrent ? blackScreen.color : new Color(0, 0, 0, 1);
        return StartCoroutine(SetBlackScreen(speed, new Color(0, 0, 0, 0), startColor));
    }

    private IEnumerator SetBlackScreen(float speed, Color targetColor, Color startColor)
    {
        float timer = 0;
        while (timer < speed)
        {
            blackScreen.color = Color.Lerp(startColor, targetColor, timer / speed);

            timer += Time.deltaTime;
            yield return null;
        }

        blackScreen.color = targetColor;
    }
}