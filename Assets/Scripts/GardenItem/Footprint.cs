using UnityEngine;

public class Footprint : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    public void SetMaterial(Material m)
    {
        meshRenderer.material = m;
    }

    public void ShowAsValid()
    {
        SetMaterial(UIManager.Instance.PreviewMaterialValid);
    }

    public void ShowAsInvalid()
    {
        SetMaterial(UIManager.Instance.PreviewMaterialInvalid);

    }
}
