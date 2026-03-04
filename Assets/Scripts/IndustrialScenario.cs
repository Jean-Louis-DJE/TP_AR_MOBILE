using UnityEngine;
using UnityEngine.XR.ARFoundation;
using TMPro;

public class IndustrialScenario : MonoBehaviour
{
    public ARTrackedImageManager imageManager;
    private GameObject currentZone;

    void Update() {
        if (currentZone == null) {
            currentZone = GameObject.FindWithTag("SafetyZone_Root");
        }
    }

    // AR Foundation 6.0 utilise des Listeners pour les Trackables
    void OnEnable() {
        if (imageManager != null)
            imageManager.trackablesChanged.AddListener(OnTrackablesChanged);
    }

    void OnDisable() {
        if (imageManager != null)
            imageManager.trackablesChanged.RemoveListener(OnTrackablesChanged);
    }

    void OnTrackablesChanged(ARTrackablesChangedEventArgs<ARTrackedImage> args) {
        // 'updated' contient les images qui ont bougé ou changé d'état
        foreach (var image in args.updated) {
            UpdateMaintenanceStatus(image);
        }
        
        // Optionnel : gérer l'apparition initiale
        foreach (var image in args.added) {
            UpdateMaintenanceStatus(image);
        }
    }

    void UpdateMaintenanceStatus(ARTrackedImage image) {
        if (currentZone == null) return;

        float dist = Vector3.Distance(image.transform.position, currentZone.transform.position);
        var statusText = image.GetComponentInChildren<TextMeshProUGUI>();

        if (statusText != null) {
            if (dist < 0.6f) { 
                statusText.text = "SÉCURITÉ : OK\nMaintenance Autorisée";
                statusText.color = Color.green;
            } else {
                statusText.text = "ALERTE : HORS ZONE\nApprochez le périmètre";
                statusText.color = Color.red;
            }
        }
    }
}