using UnityEngine;

public class speedometer : MonoBehaviour
{
    Transform pointer;
    public float maxValue;
    public float value;

    void Awake()
    {
        pointer = transform.GetChild(0);
    }

    void Update()
    {
        if (maxValue == 0) return;  
        pointer.rotation = Quaternion.Euler(0, 0, Mathf.Lerp(90f, -90f, value / maxValue));
    }
}
