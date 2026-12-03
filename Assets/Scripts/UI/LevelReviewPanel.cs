using UnityEngine;
using UnityEngine.UI;

public class LevelReviewPanel : MonoBehaviour
{
    [SerializeField] private Button _nextLevelButton; // Continues to next level

    void Start()
    {
        // Check win conditions
        bool isCriteriaMet = true;
        // LevelTransitionManager.Instance.LevelData.LevelStyles;
        // Update UI
        _nextLevelButton.enabled = isCriteriaMet;
    }

    // Update is called once per frame
    void Update()
    {

    }
}
