using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance;

    public int TotalPoints { get; private set; }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        TotalPoints = PlayerPrefs.GetInt("TotalPoints", 0);
    }

    public void AddPoints(int amount)
    {
        TotalPoints += amount;
        PlayerPrefs.SetInt("TotalPoints", TotalPoints);
        PlayerPrefs.Save();
    }
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
