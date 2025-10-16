using UnityEngine;

public class Shooter : MonoBehaviour
{

    public GameObject projectile;

    public float shootSpeed = 20.0f;

    public void fire(Vector3 direction) {
        GameObject i = Instantiate(projectile);
        
        Bullet b = i.GetComponent<Bullet>();
        if (b != null) {
            b.SetDirection(direction, shootSpeed);
            b.tag = gameObject.tag;
        }

        i.transform.position = transform.position + direction * 1.1f; ;
    }
}
