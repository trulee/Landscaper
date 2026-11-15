using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemData", menuName = "Scriptable Objects/ItemData")]
public class ItemData : ScriptableObject
{
    public string DisplayName; // Name shown in game
    public string ItemID;
    public int LengthX; // longest side is always X
    public int LengthZ;
    public GameObject ItemPrefab; // An ItemParent prefab that is designed to work with the grid
    public Sprite Sprite;
    public Mesh mesh; // The actual item mesh
    public List<Material> Materials;
    public bool CanOverlap; // true if this object can share grid space with other items. Doesn't get added to grid
    public bool IsArch; // Arches only occupy their first and last square 
    public ItemCategory Category; // The type of item this is
    public List<Climate> SafeClimates;
    public List<Style> Styles;

    public Vector3 GetLocalRotationAxis()
    {
        if (LengthX == LengthZ)
        {
            return new Vector3(LengthX / 2f, 0, LengthX / 2f);
        }

        return new Vector3(.5f, 0, .5f);
    }

    public int GetLengthX()
    {
        return LengthX;
    }

    public int GetLengthZ()
    {
        return LengthZ;
    }

    public bool IsStyle(Style s)
    {
        return Styles.Contains(s);
    }

    public bool FitsClimate(Climate c)
    {
        return SafeClimates.Contains(c);
    }

    public bool IsItem()
    {
        return Category == ItemCategory.Plant || Category == ItemCategory.Decor;
    }

    public bool IsFloor()
    {
        return Category == ItemCategory.Path || Category == ItemCategory.Water;
    }

    public bool IsWall()
    {
        return Category == ItemCategory.Wall;
    }

    public bool IsWater()
    {
        return Category == ItemCategory.Water;
    }

}
