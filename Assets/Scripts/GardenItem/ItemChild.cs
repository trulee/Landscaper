using UnityEngine;

public class ItemChild : MonoBehaviour, IClickable
{
    [SerializeField] private ItemParent _itemParent;
    [SerializeField] private MeshCollider colliderMesh;
    [SerializeField] private MeshFilter itemMesh;
    [SerializeField] private MeshRenderer _itemRenderer;

    // TODO placement mode for fence or path is on, disable this
    public void OnClick()
    {
        if (!_itemParent.GetItemData().IsFloor())
        {
            UIManager.Instance.OpenSelectedItemView(_itemParent);
        }
    }

    public void SetMesh(Mesh m)
    {
        if (m != null)
        {
            colliderMesh.sharedMesh = m;
            itemMesh.mesh = m;
        }
    }

    public void SetMaterial(Material m)
    {
        _itemRenderer.material = m;
    }

    public void SetPathHeight()
    {
        // Drop the y value a tiny bit
        itemMesh.transform.position = itemMesh.transform.position - (Vector3.up * .001f);
    }

}
