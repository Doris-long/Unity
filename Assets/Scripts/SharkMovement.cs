using UnityEngine;

public class SharkMovement : MonoBehaviour
{
    public float speed = 4f;
    public float despawnX = 25f;
    private int direction = 1;

    public void Initialize(int dir, float newSpeed, float boundaryX = 25f)
    {
        direction = dir;
        speed = newSpeed;
        despawnX = boundaryX;

        Vector3 scale = transform.localScale;
        scale.x = Mathf.Abs(scale.x) * (direction == -1 ? -1f : 1f);
        transform.localScale = scale;
    }

    void Update()
    {
        transform.Translate(Vector3.right * speed * direction * Time.deltaTime);

        if (transform.position.x > despawnX || transform.position.x < -despawnX)
        {
            Destroy(gameObject);
        }
    }
}