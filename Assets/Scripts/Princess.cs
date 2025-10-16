using UnityEngine;

public class Princess : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D c)
    {
        if (c.gameObject.tag == "Player")
        {
            Debug.Log("Venceu ! Salvou a Princesa !!");
        }
    }
}
