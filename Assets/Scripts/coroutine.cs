using UnityEngine;
using System.Collections;

public class coroutine : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SetRed(1.0f));
    }

    // Update is called once per frame
    void Update()
    {
    }

    IEnumerator SetRed(float alpha)
    {
        for (float i = alpha; i > 0f; i -= 0.1f)
        {
            Color c = GetComponent<SpriteRenderer>().material.color;
            c.r = i;
            GetComponent<SpriteRenderer>().material.color = c;
            yield return new WaitForSeconds(0.5f);
        }
    } 
}
