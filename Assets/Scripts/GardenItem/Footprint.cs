using UnityEngine;

public class Footprint : MonoBehaviour
{
    [SerializeField] private MeshRenderer meshRenderer;
    public void SetMaterial(Material m)
    {
        meshRenderer.material = m;
    }
}
