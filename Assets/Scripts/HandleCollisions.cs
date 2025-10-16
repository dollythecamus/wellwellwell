using UnityEngine;

public class HandleCollisions : MonoBehaviour
{  
    public Bullet b;
    public Health h;

    void OnCollisionEnter2D(Collision2D col)
    {
        // Apply logic to bullets
        if (b != null)
        {
            b.reflect(col.GetContact(0).normal);
        }

        // Apply logic to health, if it gets shot
        if (h != null) {
            
            Bullet b0 = col.gameObject.GetComponent<Bullet>();

            if (b0 != null) {
                h.ApplyDamage(b0.damage);
            }
        }


    }
}
