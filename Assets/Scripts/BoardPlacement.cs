using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;

public class BoardPlacement : MonoBehaviour
{
    public GameObject boardPrefab;
    private GameObject spawnedBoard;
    private ARRaycastManager raycastManager;
    private static List<ARRaycastHit> hits = new List<ARRaycastHit>();

    void Awake() {
        raycastManager = GetComponent<ARRaycastManager>();
        EnhancedTouchSupport.Enable();
    }

    void Update() {
        if (Touch.activeTouches.Count > 0) {
            Touch activeTouch = Touch.activeTouches[0];
            if (activeTouch.phase == UnityEngine.InputSystem.TouchPhase.Began) {
                if (raycastManager.Raycast(activeTouch.screenPosition, hits, TrackableType.PlaneWithinPolygon)) {
                    Pose hitPose = hits[0].pose;
                    if (spawnedBoard == null)
                        spawnedBoard = Instantiate(boardPrefab, hitPose.position, hitPose.rotation);
                    else
                        spawnedBoard.transform.SetPositionAndRotation(hitPose.position, hitPose.rotation);
                }
            }
        }
    }
}