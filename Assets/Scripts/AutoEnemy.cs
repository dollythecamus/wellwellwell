using UnityEngine;

public class AutoEnemy : MonoBehaviour
{

    public Mover m;
    public Shooter s;
    public Transform player;

    public float fireCycle = 1.0f;
    float fc = 0.0f; 
    
    public float moveCycle = 2.0f;
    float mc = 0.0f;

    public float jumpCycle = 2.0f;
    float jc = 0.0f;

    public float JumpHeight = 600.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        mc += Random.Range(0.0f, moveCycle);
        fc += Random.Range(0.0f, fireCycle);
        jc += Random.Range(0.0f, fireCycle);

        m.direction.x = Random.Range(-1.0f, 1.0f);
        m.direction = m.direction.normalized;
    }

    // Update is called once per frame
    void Update()
    {
        mc += Time.deltaTime;
        fc += Time.deltaTime;
        jc += Time.deltaTime;

        int player_relative = 1;
        if (player != null)
        {
            if (player.position.x - transform.position.x < 0)
            {
                player_relative = -1;
            }
        }

        if (m != null)
        {
            m.direction.x = (float)player_relative;
        }

        if (mc >= moveCycle) {
            // changed cycle
            m.direction = -m.direction;
            mc = 0.0f;
        }

        if (jc >= jumpCycle)
        {
            m.rb.AddForce(Vector3.up * JumpHeight);
            jc = 0.0f;
        }

        if (fc >= fireCycle) {
            s.fire(Vector3.right * (float)player_relative);
            fc = 0.0f;
        }
    }
}
