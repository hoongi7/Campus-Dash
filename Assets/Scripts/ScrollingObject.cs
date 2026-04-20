using UnityEngine;

public class ScrollingObject : MonoBehaviour
{
    public float speed = 1.5f;

    void Update()
    {
        if (GameController.instance != null && GameController.instance.gameOver)
            return;

        transform.Translate(Vector2.left * speed * Time.deltaTime);
    }
}