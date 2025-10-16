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
            Health h = col.gameObject.GetComponent<Health>();
            bool invul = false;

            bool isSame = col.gameObject.tag == b.gameObject.tag;
            if (h != null) {
                invul = h.isInvulnerable;
            }

            // reflect only if invulnerable
            if (invul || col.gameObject.tag == "Cenario")
            {
                b.reflectAndChange(col.GetContact(0).normal, col.gameObject);
            }

            // destroy bullet if it hits same team, doesn't deal damage
            if (isSame)
            {
                Destroy(b.gameObject);
            }
        }

        // Apply logic to health, if it gets shot
        if (h != null) {
            
            Bullet b0 = col.gameObject.GetComponent<Bullet>();

            bool isSame = col.gameObject.tag == h.gameObject.tag;

            // if the colliding object really is a bullet
            // and knows if the bullet belongs to the enemy or the player. it doesn't hurt the enemy if another enemy shot the bullet
            if (b0 != null && ! isSame ) {
                h.ApplyDamage(b0.damage);
            }
        }


    }
}
