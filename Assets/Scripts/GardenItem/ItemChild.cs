using UnityEngine;

public class ItemChild : MonoBehaviour, IClickable
{
    [SerializeField] private ItemParent _itemParent;
    [SerializeField] private MeshCollider colliderMesh;
    [SerializeField] private MeshFilter itemMesh;
    public void OnClick()
    {
        _itemParent.SelectItem();
    }

    public void SetMesh(Mesh m)
    {
        colliderMesh.sharedMesh = m;
        itemMesh.mesh = m;
    }
}
