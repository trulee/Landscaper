using UnityEngine;
using UnityEngine.UI;

public class TabGroupResizable : MonoBehaviour
{
    public void OnClickToggle(ToggleTab tab)
    {
        tab.SetTextVisibility(tab.IsOn());
    }

    public void ResetLayout()
    {
        // Force an immediate recalculation of the specific layout group
        LayoutRebuilder.ForceRebuildLayoutImmediate(GetComponent<RectTransform>());
    }

}
