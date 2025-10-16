using UnityEngine;

public class Health : MonoBehaviour
{

    public PointDrop p;
    public GameObject detailSprite;

    public float health = 10.0f;

    public bool isPlayer = false;
    public bool isInvulnerable = false;

    public float t = -1.0f;

    // Update is called once per frame
    void Update()
    {
        checkDeath();

        if (isInvulnerable)
        {
            t -= Time.deltaTime;
            if (t < 0)
            {
                isInvulnerable = false;
                detailSprite.SetActive(false);
            }
        }
    }

    public void ApplyDamage(float dmg)
    {
        if (isInvulnerable)
            return;

        health -= dmg;
        checkDeath();
    }

    public void IsInvulnerableDuration(float duration)
    {
        t = duration;
        isInvulnerable = true;
        detailSprite.SetActive(true);
    }

    private void checkDeath()
    {
        if (health <= 0.0)
        {
            Destroy(this.gameObject);
	
	    if (p != null) {
            	p.applyPoints();
	    }
            if (isPlayer) {
                Debug.Log("Player died! Game Over!");
            }
        }
    }


}
