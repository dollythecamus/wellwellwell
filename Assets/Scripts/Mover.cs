using UnityEngine;

public class Mover : MonoBehaviour
{
    public float moveSpeed = 10.0f;
    public float friction = 1.1f;

    public Vector3 direction = Vector3.zero;
    public Vector3 velocity = Vector3.zero;

    public Rigidbody2D rb;

    // Update is called once per frame
    void Update()
    {
        velocity = Vector3.MoveTowards(velocity, direction * moveSpeed, moveSpeed) / friction;
        transform.position += velocity * Time.deltaTime;
    }
}
