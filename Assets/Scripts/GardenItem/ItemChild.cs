using UnityEngine;

public class ItemChild : MonoBehaviour, IClickable
{
    [SerializeField] private ItemParent _itemParent;
    [SerializeField] private MeshCollider colliderMesh;
    [SerializeField] private MeshFilter itemMesh;
    [SerializeField] private MeshRenderer _itemRenderer;
    public void OnClick()
    {
        _itemParent.SelectItem();
    }

    public void SetMesh(Mesh m)
    {
        colliderMesh.sharedMesh = m;
        itemMesh.mesh = m;
    }

    public void SetMaterial(Material m)
    {
        _itemRenderer.material = m;
    }

}
