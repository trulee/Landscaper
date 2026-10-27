using UnityEngine;

public class DEMOPrettyGrassMode : MonoBehaviour
{
    public MeshRenderer meshRenderer;
    public Material darkGreen;
    void Start()
    {
        meshRenderer.material = darkGreen;
    }
}
