using UnityEngine;

public class CarryObject : MonoBehaviour
{
    [Header("Cài đặt chính")]
    public Transform carryPoint;
    public float pickUpRange = 1.5f;
    public KeyCode interactKey = KeyCode.E;

    [Header("Quản lý Inventory")]
    public InventoryManager inventoryManager;

    private GameObject carriedObject = null;

    private void Start()
    {
        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<InventoryManager>();
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(interactKey))
        {
            if (carriedObject == null)
            {
                TryPickUp();
            }
            else
            {
                DropObject();
            }
        }

        for (int i = 0; i < 6; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                GetItemFromInventory(i);
            }
        }
    }

    private void TryPickUp()
    {
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, pickUpRange);

        foreach (var hit in hits)
        {
            if (hit.CompareTag("Carryable"))
            {
                ItemPickup pickup = hit.GetComponent<ItemPickup>();
                if (pickup != null && pickup.icon != null && pickup.itemPrefab != null)
                {
                    bool added = inventoryManager.CheckItemInSlot(pickup.name);
                    if (added == false)
                    {
                        inventoryManager.AddItem(pickup.icon, pickup.itemPrefab);
                        hit.gameObject.SetActive(false); // hoặc Destroy(hit.gameObject);
                        Debug.Log($"Đã nhặt: {pickup.name}");
                    }
                    else
                    {
                        Debug.Log("Inventory đầy.");
                    }
                }
                else
                {
                    Debug.LogWarning("ItemPickup bị thiếu thông tin.");
                }

                return;
            }
        }
    }

    private void DropObject()
    {
        if (carriedObject != null)
        {
            carriedObject.transform.SetParent(null);

            Collider2D col = carriedObject.GetComponent<Collider2D>();
            if (col != null)
            {
                col.isTrigger = false;
            }

            Rigidbody2D rb = carriedObject.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                rb.simulated = true;
            }

            carriedObject = null;
        }
    }

    private void GetItemFromInventory(int index)
    {
        if (inventoryManager == null || index < 0 || index >= inventoryManager.slots.Length)
        {
            Debug.LogWarning("Slot không hợp lệ.");
            return;
        }

        InventorySlot slot = inventoryManager.slots[index];
        if (slot == null || slot.itemPrefab == null)
        {
            Debug.LogWarning("Slot trống hoặc prefab bị thiếu.");
            return;
        }

        if (carriedObject != null)
        {
            Destroy(carriedObject);
        }

        carriedObject = Instantiate(slot.itemPrefab, carryPoint.position, Quaternion.identity, carryPoint);
        carriedObject.SetActive(true);
        carriedObject.transform.localPosition = Vector3.zero;


        Rigidbody2D rb = carriedObject.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.simulated = false;
        }

        Debug.Log($"Trang bị item từ slot {index + 1}.");
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, pickUpRange);
    }
}
