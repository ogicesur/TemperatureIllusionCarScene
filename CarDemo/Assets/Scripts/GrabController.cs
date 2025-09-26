using UnityEngine;
using System.Collections.Generic;

public class GrabController : MonoBehaviour
{
    [Header("Finger Colliders")]
    public Collider thumbTrigger;
    public Collider indexTrigger;

    [Header("Draggable Layer")]
    public LayerMask draggableLayer;

    [Header("Z-axis Limits (local)")]
    public float minZ = -0.09f;
    public float maxZ =  0.09f;

    [Header("Current Temperature")]
    [Tooltip("Temperature (integer) mapped from Z in range -0.09...0.09 to 16-30 °C")]
    public int currentTemperature;

    private Transform grabbedTransform;
    private float     startZ;
    private Vector3   startMidPoint;
    private readonly List<Collider> thumbHits = new List<Collider>();
    private readonly List<Collider> indexHits = new List<Collider>();

    void Start()
    {
        var thumbCollision = thumbTrigger.gameObject.AddComponent<FingerCollision>();
        thumbCollision.Initialize(this, true);
        var indexCollision = indexTrigger.gameObject.AddComponent<FingerCollision>();
        indexCollision.Initialize(this, false);
    }

    public void FingerEnter(bool isThumb, Collider other)
    {
        if ((draggableLayer.value & (1 << other.gameObject.layer)) == 0) return;
        var list = isThumb ? thumbHits : indexHits;
        if (!list.Contains(other)) list.Add(other);
        TryStartGrab();
    }

    public void FingerExit(bool isThumb, Collider other)
    {
        var list = isThumb ? thumbHits : indexHits;
        if (list.Remove(other) && grabbedTransform == other.transform)
        {
            EndGrab();
        }
    }

    private void TryStartGrab()
    {
        if (grabbedTransform != null) return;
        foreach (var t in thumbHits)
            if (indexHits.Contains(t))
            {
                grabbedTransform = t.transform;
                startZ = grabbedTransform.localPosition.z;
                startMidPoint = (thumbTrigger.transform.position + indexTrigger.transform.position) * 0.5f;
                break;
            }
    }

    private void EndGrab()
    {
        grabbedTransform = null;
    }

    void Update()
    {
        if (grabbedTransform != null)
        {
            Vector3 mid = (thumbTrigger.transform.position + indexTrigger.transform.position) * 0.5f;
            float deltaZ = mid.z - startMidPoint.z;
            float newZ = Mathf.Clamp(startZ - deltaZ, minZ, maxZ);

            Vector3 lp = grabbedTransform.localPosition;
            grabbedTransform.localPosition = new Vector3(lp.x, lp.y, newZ);

            float t = Mathf.InverseLerp(minZ, maxZ, newZ);
            currentTemperature = Mathf.RoundToInt(Mathf.Lerp(16f, 30f, t));
        }
    }
}
