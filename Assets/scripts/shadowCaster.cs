using UnityEngine;

public class shadowCaster : MonoBehaviour
{
    [Header("shadow")]
    public Transform shadowPrefap;
    Transform shadow;

    public float shadowSizeMin;
    public float shadowSizeMax;
    public float maxShadowDistnace;
    Collider col;

    void Awake()
    {
        col = GetComponent<Collider>();
        shadow = Instantiate(shadowPrefap, transform);
    }
    void Update()
    {
        bool aboveGround = Physics.Raycast(transform.position, Vector3.down, out RaycastHit hit);
        shadow.gameObject.SetActive(aboveGround);
        if (aboveGround)
        {
            shadow.position = hit.point + hit.normal * 0.05f;
            Vector3 size = Vector3.one * Mathf.Lerp(shadowSizeMax, shadowSizeMin, Mathf.InverseLerp(col.bounds.size.y * 0.5f, maxShadowDistnace, hit.distance));
            shadow.localScale = new Vector3(size.x / transform.localScale.x, size.y / transform.localScale.y, size.z / transform.localScale.z);
            shadow.forward = -hit.normal;
        }
    }
}
