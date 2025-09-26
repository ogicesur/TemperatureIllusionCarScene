using UnityEngine;
using System.Collections.Generic;

public class ModeController : MonoBehaviour
{
    [Header("Mode Settings")]
    public FeedbackMode targetMode = FeedbackMode.AudioVisual;

    [Header("Button Visual")]
    public Material inactiveMaterial;
    public Material activeMaterial;
    [Tooltip("Button renderer (auto-found if empty)")]
    public Renderer buttonRenderer;

    [Header("Target ThermostatButton")]
    [Tooltip("Target ThermostatButton (auto-found if empty)")]
    public ThermostatButton thermostatButton;

    private static ModeController activeController = null;
    private static List<ModeController> allControllers = new List<ModeController>();
    private static ThermostatButton sharedThermostatButton = null;

    private bool isActive = false;

    void Awake()
    {
        if (buttonRenderer == null)
            buttonRenderer = GetComponent<Renderer>();
    }

    void Start()
    {
        if (!allControllers.Contains(this))
            allControllers.Add(this);

        if (thermostatButton == null)
            thermostatButton = FindObjectOfType<ThermostatButton>();
        
        if (sharedThermostatButton == null)
            sharedThermostatButton = thermostatButton;

        if (activeController == null && targetMode == FeedbackMode.AudioVisual)
        {
            SetActiveMode(this);
        }
        else
        {
            SetControllerActive(false);
        }
    }

    void OnDestroy()
    {
        allControllers.Remove(this);
        if (activeController == this)
            activeController = null;
    }

    public static void SetActiveMode(ModeController newActiveController)
    {
        foreach (var controller in allControllers)
        {
            controller.SetControllerActive(false);
        }

        activeController = newActiveController;
        if (newActiveController != null)
        {
            newActiveController.SetControllerActive(true);
            
            if (sharedThermostatButton != null)
            {
                sharedThermostatButton.SetFeedbackMode(newActiveController.targetMode);
            }
        }
    }

    private void SetControllerActive(bool active)
    {
        isActive = active;
        
        if (buttonRenderer != null)
        {
            if (active && activeMaterial != null)
            {
                buttonRenderer.material = activeMaterial;
            }
            else if (!active && inactiveMaterial != null)
            {
                buttonRenderer.material = inactiveMaterial;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("FingerTip")) return;

        SetActiveMode(this);
    }

    public bool IsActive()
    {
        return isActive;
    }

    public static FeedbackMode GetCurrentMode()
    {
        if (activeController != null)
            return activeController.targetMode;
        return FeedbackMode.AudioVisual;
    }
} 