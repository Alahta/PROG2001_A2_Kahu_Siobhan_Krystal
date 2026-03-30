using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Vector3 moveDirection = new Vector3(0f, 0f, 4f);
    public float speed = 1f;

    private Vector3 startPosition;
    private Vector3 endPosition;
    private float t = 0f;
    private bool movingToEnd = true;

    void Start()
    {
        startPosition = transform.position;
        endPosition = transform.position + moveDirection;
    }

    void Update()
    {
        t += Time.deltaTime * speed;

        if (movingToEnd)
        {
            transform.position = Vector3.Lerp(startPosition, endPosition, t);
            if (t >= 1f) { t = 0f; movingToEnd = false; }
        }
        else
        {
            transform.position = Vector3.Lerp(endPosition, startPosition, t);
            if (t >= 1f) { t = 0f; movingToEnd = true; }
        }
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.cyan;
        Vector3 end = transform.position + moveDirection;
        Gizmos.DrawSphere(transform.position, 0.3f);
        Gizmos.DrawSphere(end, 0.3f);
        Gizmos.DrawLine(transform.position, end);
    }
}