using UnityEngine;

[ExecuteAlways]  // so you can tweak and see gizmos in the Editor
public class IngredientSpawner : MonoBehaviour
{
    [Header("Root object containing all your road/building/prop tiles")]
    public Transform mapRoot;

    [Header("Tag on your placed ingredient objects")]
    public string ingredientTag = "Ingredient";

    [Header("Which layers count as ground?")]
    public LayerMask groundLayer;

    [Header("Which layers count as building volumes?")]
    public LayerMask buildingLayer;

    private Vector2 areaMin;
    private Vector2 areaMax;

    void Awake()
    {
        if (mapRoot == null)
        {
            Debug.LogError("IngredientSpawner: assign mapRoot in the Inspector");
            enabled = false;
            return;
        }

        ComputeMapBounds();
        RandomizeAll();
    }

    void ComputeMapBounds()
    {
        // start min/max at the extremes
        Vector3 min = new Vector3(float.MaxValue, 0f, float.MaxValue);
        Vector3 max = new Vector3(-float.MaxValue, 0f, -float.MaxValue);

        // only include Renderers on your ground layer
        foreach (Renderer r in mapRoot.GetComponentsInChildren<Renderer>())
        {
            int layerBit = 1 << r.gameObject.layer;
            if ((groundLayer.value & layerBit) == 0)
                continue;

            min = Vector3.Min(min, r.bounds.min);
            max = Vector3.Max(max, r.bounds.max);
        }

        areaMin = new Vector2(min.x, min.z);
        areaMax = new Vector2(max.x, max.z);
    }

    void RandomizeAll()
    {
        var ingredients = GameObject.FindGameObjectsWithTag(ingredientTag);
        int combinedMask = groundLayer.value | buildingLayer.value;

        foreach (var go in ingredients)
        {
            // try up to 10 times to find a valid ground hit
            for (int tries = 0; tries < 10; tries++)
            {
                float x = Random.Range(areaMin.x, areaMax.x);
                float z = Random.Range(areaMin.y, areaMax.y);
                Vector3 rayStart = new Vector3(x, 100f, z);

                // raycast down against both ground & buildings
                RaycastHit[] hits = Physics.RaycastAll(rayStart, Vector3.down, 200f, combinedMask);
                if (hits.Length == 0) 
                    continue;

                // find the closest hit
                System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
                var first = hits[0];
                int hitLayerBit = 1 << first.collider.gameObject.layer;

                // only accept it if the very first thing we hit is ground
                if ((groundLayer.value & hitLayerBit) != 0)
                {
                    Vector3 spawnPos = first.point + Vector3.up * 1.2f;
                    go.transform.position = spawnPos;
                    go.transform.rotation = Quaternion.Euler(0f, Random.Range(0f, 360f), 0f);
                    break;
                }
                // otherwise we hit a building first → retry
            }
        }
    }
}
