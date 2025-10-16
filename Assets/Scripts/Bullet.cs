using UnityEngine;

public class Bullet : MonoBehaviour
{
    public Mover m;

    public float MaxLifetimeSeconds = 5.0f;
    public int maxBounces = 1;
    private float lifetime = 0.0f;
    private int bounces = 0;

    public float damage = 5.0f;

    public void SetDirection(Vector3 direction, float speed) {
        m.direction = direction;
        m.moveSpeed = speed;
    }

    public void reflect(Vector3 normal)
    {
        m.direction = Vector3.Reflect(m.direction, normal);
        bounces++;
        if (bounces >= maxBounces)
        {
            Destroy(this.gameObject);
        }
    }

    public void reflectAndChange(Vector3 normal, GameObject other)
    { 
        reflect(normal);
        this.gameObject.tag = other.tag;
    }

    void Update()
    {
        lifetime += Time.deltaTime;
        if (lifetime >= MaxLifetimeSeconds)
        {
            Destroy(this.gameObject);
        }
    }
}
