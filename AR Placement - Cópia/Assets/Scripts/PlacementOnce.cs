using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.Interaction.Toolkit.AR;

public class PlacementOnce : MonoBehaviour
{
    public ARPlacementInteractable placementInteractable;
    public ARPlaneManager planeManager;


    public ToggleHouseManipulation manipulationToggle;


    private bool hasPlaced = false;

    void OnEnable()
    {
        placementInteractable.objectPlaced.AddListener(OnPlaced);
    }

    void OnDisable()
    {
        placementInteractable.objectPlaced.RemoveListener(OnPlaced);
    }

    void OnPlaced(ARObjectPlacementEventArgs args)
    {
        if (hasPlaced) return;
        hasPlaced = true;

        placementInteractable.placementPrefab = null;

        // Stop plane detection...
        if (planeManager != null)
        {
            planeManager.enabled = false;
            foreach (var plane in planeManager.trackables)
                plane.gameObject.SetActive(false);
        }

        // Assign placed house to the toggle controller
        manipulationToggle.houseObject = args.placementObject;

        // (Optional) Hide placement visuals like reticles here if needed
        //reticle.setactive false
    }
}
