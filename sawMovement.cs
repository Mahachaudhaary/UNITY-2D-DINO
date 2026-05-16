using UnityEngine;

public class sawMovement : MonoBehaviour
{
    public Vector2 pos1;
    public Vector2 pos2;

    public Vector2 posDiff = new Vector2(6f, 0f);

    public float speed = 0.5f;

    void Start()
    {
        pos1 = transform.position;
        pos2 = pos1 + posDiff;
    }

    void Update()
    {
        transform.position = Vector2.Lerp(
            pos1,
            pos2,
            Mathf.PingPong(Time.time * speed, 1.0f)
        );

        transform.Rotate(0, 0, 3f);
    }
}