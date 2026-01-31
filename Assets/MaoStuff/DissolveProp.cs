using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class DissolveProp : MonoBehaviour
{
    [Header("Dissolve Test (Play Mode)")]
    public bool Dissolve;

    [Header("Properties")]
    [SerializeField] private float dissolveDuration = 1f;

    private Renderer rend;
    private Material instanceMaterial;

    private float dissolveAmount;
    private bool initialized;

    private static readonly int DissolveID =
        Shader.PropertyToID("_DissolveAmount");

    private static readonly string shaderID = "Shader Graphs/PropLit";

    void Awake()
    {
        rend = GetComponent<Renderer>();
        Dissolve = false;

        if (rend.sharedMaterial == null || rend.sharedMaterial.shader.name != shaderID)
        {
            Debug.LogError($"{gameObject.name}: is not using expected shader '{shaderID}'", this);

            enabled = false;
            return;
        }
    }

    void Update()
    {
        if (!Dissolve)
            return;

        if (!initialized)
        {
            instanceMaterial = new Material(rend.sharedMaterial);
            rend.material = instanceMaterial;

            dissolveAmount = 0f;
            instanceMaterial.SetFloat(DissolveID, dissolveAmount);

            initialized = true;
        }

        dissolveAmount += Time.deltaTime / dissolveDuration;
        instanceMaterial.SetFloat(DissolveID, dissolveAmount);

        if (dissolveAmount >= 1f)
            Destroy(gameObject);
    }

    void OnDestroy()
    {
        if (instanceMaterial != null)
            Destroy(instanceMaterial);
    }
}
