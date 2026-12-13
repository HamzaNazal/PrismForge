using UnityEngine;

public class PersistentStarfield : MonoBehaviour
{
    private static PersistentStarfield instance;

    void Awake()
    {
        // If a starfield already exists from a previous scene, destroy this duplicate
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        // Otherwise, keep this starfield alive across all future scenes
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}