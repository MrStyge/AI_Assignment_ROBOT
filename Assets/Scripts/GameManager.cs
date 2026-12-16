using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public GameObject player; 

    public void Awake()
    {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return; 
        }
        Instance = this; 
    }
    
}
