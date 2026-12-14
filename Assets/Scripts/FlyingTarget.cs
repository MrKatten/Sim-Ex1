using UnityEngine;

[RequireComponent(typeof(Collider))]
public class FlyingTarget : MonoBehaviour
{
    [SerializeField] private float lifetime = 15f;

    private Vector3 velocity;
    private float radius = 0.5f;
    private bool initialized;

    public void Initialize(Vector3 horizontalVelocity, float targetRadius)
    {
        velocity = new Vector3(horizontalVelocity.x, 0f, horizontalVelocity.z);
        radius = Mathf.Max(0.01f, targetRadius);
        initialized = true;

        Rigidbody rb = GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.useGravity = false;
            rb.isKinematic = true;
        }

        // Для сферы базового радиуса 0.5 масштаб 2r даёт нужный радиус.
        transform.localScale = Vector3.one * (2f * radius);
        Destroy(gameObject, lifetime);
    }

    private void Update()
    {
        if (!initialized) return;
        transform.position += velocity * Time.deltaTime;
    }

    public void RegisterHit()
    {
        Destroy(gameObject);
    }
}
