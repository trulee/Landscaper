using UnityEngine;

public class ItemChild : MonoBehaviour, IClickable
{
    [SerializeField] private ItemParent _itemParent;
    public void OnClick()
    {
        _itemParent.SelectItem();
    }
}
