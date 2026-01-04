using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class NearestIngredientArrowDynamic : MonoBehaviour
{
    [Header("Scene References")]
    public Transform       player;        // your character
    public Transform       arrow3D;       // the 3D arrow (child of this Canvas)
    public TextMeshProUGUI distanceText;  // the world-space text object

    [Header("Canvas Settings")]
    [Tooltip("How far above the player for 3rd-person HUD")]
    public Vector3 tpHoverOffset = new Vector3(0, 2f, 0);
    [Tooltip("How far in front of the camera for 1st-person HUD")]
    public float  fpCanvasForward = 2f;
    public float  fpCanvasUp      = 1.5f;

    [Header("Arrow Rotation")]
    public float  rotationSpeed       = 5f;
    public Vector3 meshForwardCorrection;

    Camera        mainCam;
    CameraControl camControl;
    List<Transform> ingredients = new List<Transform>();
    Vector3       baseCanvasScale;

    void Awake()
    {
        mainCam    = Camera.main;
        camControl = mainCam.GetComponent<CameraControl>();

        // find everything tagged "Ingredient"
        foreach (var go in GameObject.FindGameObjectsWithTag("Ingredient"))
            ingredients.Add(go.transform);

        // remember whatever scale you set in the editor
        baseCanvasScale = transform.localScale;
    }

    void Update()
    {
        // prune destroyed/inactive
        ingredients.RemoveAll(t => t == null || !t.gameObject.activeInHierarchy);
        if (ingredients.Count == 0)
        {
            gameObject.SetActive(false);
            return;
        }
        gameObject.SetActive(true);

        // pick the closest ingredient
        Transform closest = null;
        float bestSqr = float.MaxValue;
        foreach (var ing in ingredients)
        {
            float sq = (ing.position - player.position).sqrMagnitude;
            if (sq < bestSqr)
            {
                bestSqr = sq;
                closest = ing;
            }
        }
        if (closest == null) return;

        // 1) reposition the Canvas absolutely
        if (camControl.IsThird)
        {
            // 3rd-person: hover above the player
            transform.position = player.position + tpHoverOffset;
            // face it toward the camera so arrow/text orient nicely:
            transform.rotation = Quaternion.LookRotation(
                transform.position - mainCam.transform.position,
                Vector3.up
            );
        }
        else
        {
            // 1st-person: float in front of the camera
            var C = mainCam.transform;
            transform.position = C.position
                               + C.forward * fpCanvasForward
                               + C.up      * fpCanvasUp;
            transform.rotation = C.rotation;
        }

        // restore your chosen scale each frame
        transform.localScale = baseCanvasScale;

        // 2) rotate the arrow to point at the closest
        Vector3 dir = (closest.position - arrow3D.position).normalized;
        Quaternion fix = Quaternion.Euler(meshForwardCorrection);
        var targetRot = Quaternion.LookRotation(dir, Vector3.up) * fix;
        arrow3D.rotation = Quaternion.Slerp(
            arrow3D.rotation, targetRot, rotationSpeed * Time.deltaTime
        );

        // 3) update the distance text, hovering just above the arrow
        distanceText.text = $"{Mathf.Sqrt(bestSqr):0} m";
        distanceText.rectTransform.position = arrow3D.position + Vector3.up * 0.75f;
    }
}
