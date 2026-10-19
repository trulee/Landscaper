using UnityEngine;

public class KeepAllScenes : MonoBehaviour
{
    private void Awake()
    {
        // Keeps the entire GameObject this script is attached to alive across scenes
        DontDestroyOnLoad(gameObject);
    }
}
