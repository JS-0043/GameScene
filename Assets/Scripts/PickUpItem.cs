using UnityEngine;

[RequireComponent(typeof(Collider))]
public class PickUpItem : MonoBehaviour
{
    [Header("Just for logging/inventory purposes")]
    public string itemName = "Item";

    private void Reset()
    {
        Collider col = GetComponent<Collider>();
        col.isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) 
            return;
        
        AudioManager.Instance.PlayPickupSfx();

        Debug.Log($"Picked up {itemName}!");

        if (ScoreBoardManager.Instance != null)
            ScoreBoardManager.Instance.IncrementScore();
            
        if (ItemChecklistUI.Instance != null)
            ItemChecklistUI.Instance.MarkItem(itemName);
        gameObject.SetActive(false);
    }
}
