using UnityEngine;

public class FingerCollision : MonoBehaviour
{
    private GrabController controller;
    private bool isThumb;

    public void Initialize(GrabController ctrl, bool thumb)
    {
        controller = ctrl;
        isThumb = thumb;
    }

    void OnTriggerEnter(Collider other)
    {
        controller.FingerEnter(isThumb, other);
    }

    void OnTriggerExit(Collider other)
    {
        controller.FingerExit(isThumb, other);
    }
}
