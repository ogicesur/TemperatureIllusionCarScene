using UnityEngine;

[DisallowMultipleComponent]
public class KeepPositionZero : MonoBehaviour
{
    [Tooltip("✓: transform.localPosition = Vector3.zero\n✗: transform.position = Vector3.zero")]
    public bool useLocalPosition = true;

    void LateUpdate()
    {
        if (useLocalPosition)
            transform.localPosition = Vector3.zero;
        else
            transform.position = Vector3.zero;
    }
}
