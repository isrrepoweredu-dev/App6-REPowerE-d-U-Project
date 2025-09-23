using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.AR;
public class ToggleHouseManipulation : MonoBehaviour
{
    // Reference to the UI toggle in your canvas
    public Toggle manipulationToggle;

    // Reference to the toggle background (used to manually change color)
    public Image toggleBackground;

    // Internal reference to the spawned house object
    private GameObject _houseObject;

    // AR manipulation components
    private ARTranslationInteractable translation;
    private ARRotationInteractable rotation;
    private ARScaleInteractable scale;

    // The visual indicator (optional) to show the house is being manipulated
    private Transform selectionVisualization;


    void Start()
    {
        // Listen for changes to the UI toggle
        manipulationToggle.onValueChanged.AddListener(SetManipulationEnabled);

        // Apply color on start
        UpdateToggleColor(manipulationToggle.isOn);
    }

    // Called by another script after the house is placed
    public GameObject houseObject
    {
        get => _houseObject;
        set
        {
            _houseObject = value;

            // Get AR manipulation components from the house
            translation = _houseObject.GetComponent<ARTranslationInteractable>();
            rotation = _houseObject.GetComponent<ARRotationInteractable>();
            scale = _houseObject.GetComponent<ARScaleInteractable>();
            

            // Find SelectionVisualization even if inactive
            selectionVisualization = _houseObject
                .GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(t => t.name == "Selection Visualization");

            // Apply the current toggle state immediately
            SetManipulationEnabled(manipulationToggle.isOn);
        }
    }

    // Toggles interaction and updates visual
    void SetManipulationEnabled(bool enabled)
    {
        if (translation) translation.enabled = enabled;
        if (rotation) rotation.enabled = enabled;
        if (scale) scale.enabled = enabled;

        if (selectionVisualization)
            selectionVisualization.gameObject.SetActive(enabled);

        //Disable selection behavior to prevent Unity from re-enabling the visuals
        var selection = _houseObject.GetComponent<ARSelectionInteractable>();
        if (selection) selection.enabled = enabled;

        UpdateToggleColor(enabled);
    }

    // Manually change the toggle background color
    void UpdateToggleColor(bool enabled)
    {
        if (!toggleBackground) return;

        toggleBackground.color = enabled ? Color.green : Color.red;
    }

    void OnDestroy()
    {
        // Remove listener on destruction to avoid memory leaks
        manipulationToggle.onValueChanged.RemoveListener(SetManipulationEnabled);
    }
}
