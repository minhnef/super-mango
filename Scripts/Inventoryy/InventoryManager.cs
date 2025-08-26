using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class InventoryManager : MonoBehaviour
{
    public InventorySlot[] slots;



    public bool AddItem(Sprite icon, GameObject prefab)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.itemPrefab == null)
            {
                slot.SetItem(icon, prefab);
                return true;
            }
        }
        return false;
    }



    public bool CheckItemInSlot(string objectName)
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot.itemPrefab != null && objectName == ((slot.gameObject.name + "(Clone)").Trim()))
            {
                Debug.Log(objectName);
                Debug.Log(slot.itemPrefab.name);
                return true;
            }
            break;
        }
        return false;
    }
}
