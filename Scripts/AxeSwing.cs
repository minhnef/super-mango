using UnityEngine;

public class AxeSwing : MonoBehaviour
{
    public float swingSpeed = 2f;
    public float maxSwingAngle = 45f;
    public float knockbackForce = 30f;

    [SerializeField]
    private Transform hitPoint;
    [SerializeField]
    private Vector2 left = new Vector2(-2, 1);
    [SerializeField] 
    private Vector2 right = new Vector2(2,1);
    private void Update()
    {
        float currentAngle = maxSwingAngle * Mathf.Sin(swingSpeed * Time.time);
        transform.rotation = Quaternion.Euler(0f, 0f, currentAngle);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            Debug.Log(collision.name + " trung riu!");
            Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
            if (rb != null)
            {
                Vector2 knockbackDir = (collision.transform.position.x < hitPoint.position.x)
                    ? left
                    : right;

                Vector2 knockback = (knockbackDir + Vector2.up).normalized * knockbackForce;

                rb.linearVelocity = Vector2.zero;
                rb.AddForce(knockback, ForceMode2D.Impulse);
            }
        }
    }
}
