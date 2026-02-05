using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DissolveProp : MonoBehaviour
{
    [Header("Dissolve Test (Play Mode)")]
    public bool Dissolve;

    [Header("Properties")]
    [SerializeField] private float dissolveDuration = 1f;

    private Renderer rend;
    private Material[] instanceMaterials;

    private float dissolveAmount;
    private bool initialized;

    private static readonly int DissolveID =
        Shader.PropertyToID("_DissolveAmount");

    void Awake()
    {
        rend = GetComponent<Renderer>();
        Dissolve = false;
    }

    void Update()
    {
        if (!Dissolve)
            return;

        if (!initialized)
            InitializeMaterials();

        dissolveAmount += Time.deltaTime / dissolveDuration;
        dissolveAmount = Mathf.Clamp01(dissolveAmount);

        for (int i = 0; i < instanceMaterials.Length; i++)
        {
            instanceMaterials[i].SetFloat(DissolveID, dissolveAmount);
        }

        if (dissolveAmount >= 1f)
            Destroy(gameObject);
    }

    void InitializeMaterials()
    {
        var sharedMats = rend.sharedMaterials;
        instanceMaterials = new Material[sharedMats.Length];

        for (int i = 0; i < sharedMats.Length; i++)
        {
            var matInstance = new Material(sharedMats[i]);
            matInstance.SetFloat(DissolveID, 0f);
            instanceMaterials[i] = matInstance;
        }

        rend.materials = instanceMaterials;

        dissolveAmount = 0f;
        initialized = true;
    }

    void OnDestroy()
    {
        if (instanceMaterials == null)
            return;

        for (int i = 0; i < instanceMaterials.Length; i++)
        {
            if (instanceMaterials[i] != null)
                Destroy(instanceMaterials[i]);
        }
    }
}
