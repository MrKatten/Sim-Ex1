using UnityEngine;

public class TargetSpawner : MonoBehaviour
{
    [Header("Prefab and amount")]
    [SerializeField] private GameObject targetPrefab;
    [SerializeField] private int maxTargets = 4;
    [SerializeField] private float spawnInterval = 2f;

    [Header("Spawn area")]
    [SerializeField] private Vector3 areaCenter = new Vector3(0f, 8f, 25f);
    [SerializeField] private Vector3 areaSize = new Vector3(20f, 5f, 10f);

    [Header("Random target parameters")]
    [SerializeField] private Vector2 massRange = new Vector2(1f, 5f);
    [SerializeField] private Vector2 radiusRange = new Vector2(0.4f, 1f);
    [SerializeField] private Vector2 speedRange = new Vector2(2f, 5f);

    private float timer;

    private void Update()
    {
        timer += Time.deltaTime;
        if (timer >= spawnInterval)
        {
            timer = 0f;
            TrySpawnTarget();
        }
    }

    private void TrySpawnTarget()
    {
        if (targetPrefab == null)
        {
            Debug.LogError("TargetSpawner: назначьте Target Prefab в Inspector.");
            enabled = false;
            return;
        }

        // Считаем только живые мишени.
        FlyingTarget[] existingTargets = FindObjectsByType<FlyingTarget>(
            FindObjectsSortMode.None);

        if (existingTargets.Length >= maxTargets)
            return;

        Vector3 half = areaSize * 0.5f;
        Vector3 position = areaCenter + new Vector3(
            Random.Range(-half.x, half.x),
            Random.Range(-half.y, half.y),
            Random.Range(-half.z, half.z));

        float mass = Random.Range(Mathf.Min(massRange.x, massRange.y),
                                  Mathf.Max(massRange.x, massRange.y));
        float radius = Random.Range(Mathf.Min(radiusRange.x, radiusRange.y),
                                    Mathf.Max(radiusRange.x, radiusRange.y));
        float speed = Random.Range(Mathf.Min(speedRange.x, speedRange.y),
                                   Mathf.Max(speedRange.x, speedRange.y));

        GameObject obj = Instantiate(targetPrefab, position, Quaternion.Euler(0f, 180f, 0f));
        obj.transform.localScale = Vector3.one * (2f * radius);

        Rigidbody rb = obj.GetComponent<Rigidbody>();
        if (rb == null) rb = obj.AddComponent<Rigidbody>();
        rb.mass = mass;
        rb.useGravity = false;
        rb.isKinematic = true;

        FlyingTarget target = obj.GetComponent<FlyingTarget>();
        if (target == null) target = obj.AddComponent<FlyingTarget>();

        Vector3 direction = Random.value < 0.5f ? Vector3.right : Vector3.left;
        target.Initialize(direction * speed, radius);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(areaCenter, areaSize);
    }
}
