using UnityEngine;

public class CannonController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform muzzle;
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private LineRenderer trajectoryLine;
    [SerializeField] private HitCounter hitCounter;

    [Header("Cannon controls")]
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float rotateSpeed = 60f;
    [SerializeField] private float projectileSpeed = 35f;

    [Header("Random projectile parameters")]
    [SerializeField] private Vector2 massRange = new Vector2(2f, 6f);
    [SerializeField] private Vector2 radiusRange = new Vector2(0.1f, 0.2f);

    [Header("Trajectory preview")]
    [SerializeField] private int trajectorySteps = 100;
    [SerializeField] private float trajectoryTimeStep = 0.05f;
    [SerializeField] private float airDensity = 1.225f;
    [SerializeField] private float dragCoefficient = 0.47f;

    private float nextMass;
    private float nextRadius;

    private void Start()
    {
        ChooseNextProjectileParameters();
        UpdateTrajectory();
    }

    private void Update()
    {
        MoveCannon();
        RotateCannon();

        if (Input.GetKeyDown(KeyCode.Space))
            Fire();

        UpdateTrajectory();
    }

    private void MoveCannon()
    {
        float horizontal = 0f;
        float forward = 0f;

        if (Input.GetKey(KeyCode.A)) horizontal -= 1f;
        if (Input.GetKey(KeyCode.D)) horizontal += 1f;
        if (Input.GetKey(KeyCode.W)) forward += 1f;
        if (Input.GetKey(KeyCode.S)) forward -= 1f;

        Vector3 movement = new Vector3(horizontal, 0f, forward);
        if (movement.sqrMagnitude > 1f) movement.Normalize();

        transform.position += movement * moveSpeed * Time.deltaTime;
    }

    private void RotateCannon()
    {
        float direction = 0f;
        if (Input.GetKey(KeyCode.Q)) direction -= 1f;
        if (Input.GetKey(KeyCode.E)) direction += 1f;

        transform.Rotate(Vector3.up, direction * rotateSpeed * Time.deltaTime, Space.World);
    }

    private void ChooseNextProjectileParameters()
    {
        nextMass = Random.Range(
            Mathf.Min(massRange.x, massRange.y),
            Mathf.Max(massRange.x, massRange.y));

        nextRadius = Random.Range(
            Mathf.Min(radiusRange.x, radiusRange.y),
            Mathf.Max(radiusRange.x, radiusRange.y));
    }

    private void Fire()
    {
        if (muzzle == null || projectilePrefab == null)
        {
            Debug.LogError("CannonController: назначьте Muzzle и Projectile Prefab в Inspector.");
            return;
        }

        GameObject projectileObject = Instantiate(
            projectilePrefab, muzzle.position, muzzle.rotation);

        projectileObject.transform.localScale = Vector3.one * (2f * nextRadius);

        Rigidbody rb = projectileObject.GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("У Projectile Prefab отсутствует Rigidbody.");
            Destroy(projectileObject);
            return;
        }

        rb.mass = nextMass;
        rb.useGravity = true;
        rb.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
        rb.linearVelocity = muzzle.forward.normalized * projectileSpeed;

        QuadraticDrag drag = projectileObject.GetComponent<QuadraticDrag>();
        if (drag == null) drag = projectileObject.AddComponent<QuadraticDrag>();
        drag.SetPhysicalParams(nextMass, nextRadius);
        drag.SetAirParams(airDensity, dragCoefficient);

        Projectile projectile = projectileObject.GetComponent<Projectile>();
        if (projectile == null) projectile = projectileObject.AddComponent<Projectile>();
        projectile.SetHitCounter(hitCounter);

        if (hitCounter != null) hitCounter.RegisterShot();

        ChooseNextProjectileParameters();
        UpdateTrajectory();
    }

    private void UpdateTrajectory()
    {
        if (trajectoryLine == null || muzzle == null)
            return;

        int count = Mathf.Max(2, trajectorySteps);
        trajectoryLine.positionCount = count;

        Vector3 position = muzzle.position;
        Vector3 velocity = muzzle.forward.normalized * projectileSpeed;
        float mass = Mathf.Max(0.001f, nextMass);
        float radius = Mathf.Max(0.001f, nextRadius);
        float area = Mathf.PI * radius * radius;

        for (int i = 0; i < count; i++)
        {
            trajectoryLine.SetPosition(i, position);

            Vector3 gravity = Physics.gravity;
            float speed = velocity.magnitude;
            Vector3 dragAcceleration = Vector3.zero;

            if (speed > 0.0001f)
            {
                float dragForce = 0.5f * airDensity * dragCoefficient * area * speed * speed;
                dragAcceleration = -velocity.normalized * (dragForce / mass);
            }

            velocity += (gravity + dragAcceleration) * trajectoryTimeStep;
            position += velocity * trajectoryTimeStep;
        }
    }
}
