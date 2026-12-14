using UnityEngine;

[RequireComponent(typeof(Collider))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifetime = 12f;
    private HitCounter hitCounter;
    private bool hasHit;

    public void SetHitCounter(HitCounter counter)
    {
        hitCounter = counter;
    }

    private void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasHit) return;

        FlyingTarget target = collision.collider.GetComponentInParent<FlyingTarget>();
        if (target != null)
        {
            hasHit = true;
            target.RegisterHit();
            if (hitCounter != null) hitCounter.RegisterHit();
        }

        // Снаряд исчезает при первом столкновении с мишенью или другим объектом.
        Destroy(gameObject);
    }
}
