using TMPro;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.UI;

public class ToggleTab : MonoBehaviour
{
    [SerializeField] private GameObject labelText;
    [SerializeField] private Image tabIcon;
    // public Toggle toggle;
    public TabGroupResizable _groupParent;
    private bool growing = false;
    private bool shrinking = false;
    private float width = 0;
    private float maxWidth = 250;

    void Start()
    {
        _groupParent = GetComponent<Toggle>().group.GetComponent<TabGroupResizable>();
    }

    public void SetTextVisibility(bool IsEnabled)
    {
        if (IsEnabled)
        {
            growing = true;
        }
        else
        {
            shrinking = true;
        }

    }


    public bool IsOn()
    {
        return GetComponent<Toggle>().isOn;
    }

    void Update()
    {

        if (growing || shrinking)
        {
            _groupParent.ResetLayout();
            if ((growing && width >= maxWidth) ||
                (shrinking && width <= 0))
            {
                growing = false;
                shrinking = false;
                // Canvas.ForceUpdateCanvases();
                return;
            }

            if (growing)
            {
                width = Mathf.Min(width + 2, maxWidth);

            }
            else if (shrinking)
            {
                width = Mathf.Max(width - 2, 0);
            }

            labelText.GetComponent<RectTransform>().SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, width);

        }
    }

}
