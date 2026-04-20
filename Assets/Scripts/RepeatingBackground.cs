using UnityEngine;

public class RepeatingBackground : MonoBehaviour
{
    private float groundWidth;

    void Start()
    {
        groundWidth = GetComponent<SpriteRenderer>().bounds.size.x;
    }

    void Update()
    {
        if (transform.position.x <= -groundWidth)
        {
            transform.position += new Vector3(groundWidth * 2f, 0f, 0f);
        }
    }
}