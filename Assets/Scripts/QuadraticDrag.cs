using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class QuadraticDrag : MonoBehaviour
{
    [SerializeField] private float airDensity = 1.225f;
    [SerializeField] private float dragCoefficient = 0.47f;

    private Rigidbody body;
    private float mass = 1f;
    private float radius = 0.1f;

    private void Awake()
    {
        body = GetComponent<Rigidbody>();
        mass = Mathf.Max(0.001f, body.mass);
    }

    public void SetPhysicalParams(float projectileMass, float projectileRadius)
    {
        mass = Mathf.Max(0.001f, projectileMass);
        radius = Mathf.Max(0.001f, projectileRadius);

        if (body == null) body = GetComponent<Rigidbody>();
        body.mass = mass;
    }

    public void SetAirParams(float density, float coefficient)
    {
        airDensity = Mathf.Max(0f, density);
        dragCoefficient = Mathf.Max(0f, coefficient);
    }

    private void FixedUpdate()
    {
        if (body == null || body.isKinematic)
            return;

        Vector3 velocity = body.linearVelocity;
        float speed = velocity.magnitude;
        if (speed < 0.0001f)
            return;

        float area = Mathf.PI * radius * radius;
        float forceMagnitude = 0.5f * airDensity * dragCoefficient * area * speed * speed;
        Vector3 dragForce = -velocity.normalized * forceMagnitude;

        body.AddForce(dragForce, ForceMode.Force);
    }
}
