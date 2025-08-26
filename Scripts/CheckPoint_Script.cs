using UnityEngine;

public class CheckPoint_Script : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public InventorySlot[] savedInventory;

    private bool isChecked = false;
    public Transform savePosition;
    
    //PlayerPrefs PlayerPrefs;
    
    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (isChecked == false)
            {
                isChecked = true;
                spriteRenderer.color = new Color(1f, 0f, 0f);
                savedInventory = collision.GetComponent<CarryObject>().inventoryManager.slots;
                savePosition = this.transform;
            }
        }
    }
}
