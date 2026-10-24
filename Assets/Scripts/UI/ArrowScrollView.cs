using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;

// Helper on the parent Scroll View game object
public class ArrowScrollView : MonoBehaviour
{
    public float ScrollSpeed;

    [SerializeField] ScrollRect scrollRect;

    public void ScrollLeft()
    {
        scrollRect.horizontalNormalizedPosition -= ScrollSpeed;
    }

    public void ScrollRight()
    {
        scrollRect.horizontalNormalizedPosition += ScrollSpeed;

    }


}
