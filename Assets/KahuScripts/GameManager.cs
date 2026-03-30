using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public TextMeshProUGUI counterText;
    private int collectibleCount = 0;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        counterText.text = "STELLA GEMS 0";
    }

    public void AddCollectible()
    {
        collectibleCount++;
        counterText.text = "STELLA GEMS " + collectibleCount;
    }
}
