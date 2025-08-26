using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    public Image iconImage;
    public GameObject itemPrefab;

    public void SetItem(Sprite icon, GameObject prefab)
    {
        this.iconImage.sprite = icon;
        this.iconImage.enabled = true;
        this.itemPrefab = prefab;
        this.itemPrefab.SetActive(true);
        
    }

    public void ClearSlot()
    {
        this.iconImage.sprite = null;
        this.iconImage.enabled = false;
        this.itemPrefab = null;
    }
}
