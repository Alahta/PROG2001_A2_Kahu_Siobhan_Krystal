using UnityEngine;

public class DoorController : MonoBehaviour
{
    private Animator animator;
    private int playerCount = 0;

    void Start()
    {
        animator = GetComponentInParent<Animator>();

        if (animator == null)
            Debug.LogError("DoorController: No Animator found!");
        else
            Debug.Log("DoorController: Animator found successfully.");
    }

    void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player"))
        {
            playerCount++;
            animator.SetBool("isOpen", true);
            Debug.Log("Player detected - opening door.");
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerCount--;
            if (playerCount <= 0)
            {
                playerCount = 0;
                animator.SetBool("isOpen", false);
                Debug.Log("Player left - closing door.");
            }
        }
    }
}