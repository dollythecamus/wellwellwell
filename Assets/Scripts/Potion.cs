using UnityEngine;

public class Potion : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.gameObject.tag == "Player")
        {
            Health p_health = c.gameObject.GetComponent<Health>();
            p_health.IsInvulnerableDuration(10.0f);

            Destroy(this.gameObject);
        }
    }
}
