using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControl : MonoBehaviour
{
    public Mover m;
    public Health health;

    bool Jumped = false;  

    public float JumpHeight = 50f;

    InputAction shootAction;

    void Start() {
        shootAction = InputSystem.actions.FindAction("Attack");
    }

    // Update is called once per frame
    void Update()
    {
        // Apply Mover logic, move horizontally
        if (m != null) {
            m.direction.x = Input.GetAxis("Horizontal");

            if (Input.GetKeyDown(KeyCode.Space) && !Jumped )
            {
                m.rb.AddForce(Vector3.up * JumpHeight);
                Jumped = true;
            }
        }
    }

    void OnCollisionEnter2D(Collision2D c )
    {
        if (Jumped)
            Jumped = false;

        if (c.gameObject.tag == "Potion")
        {
            health.IsInvulnerableDuration(10.0f);
            Destroy(c.gameObject);
        }
    } 
}
