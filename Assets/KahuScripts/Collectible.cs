using UnityEngine;

public class Collectible : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            GameManager.Instance.AddCollectible();
            GetComponent<Collider>().enabled = false;
            transform.localScale *= 1.4f;
            Destroy(gameObject, 0.1f);
        }
    }
}