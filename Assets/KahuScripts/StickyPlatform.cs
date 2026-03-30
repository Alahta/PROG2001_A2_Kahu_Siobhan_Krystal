using UnityEngine;

public class StickyPlatform : MonoBehaviour
{
    private PlayerController player;
    private Vector3 lastPlatformPosition;

    void Start()
    {
        lastPlatformPosition = transform.position;
    }

    void FixedUpdate()
    {
        if (player != null)
        {
            player.platformDelta = transform.position - lastPlatformPosition;
        }

        lastPlatformPosition = transform.position;
    }

    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            player = other.gameObject.GetComponent<PlayerController>();
        }
    }

    void OnCollisionExit(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            player = null;
        }
    }
}