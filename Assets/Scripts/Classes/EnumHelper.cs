using System;

[Serializable]
public enum Climate
{
    Temperate,
    Tropical,
    Desert
}

[Serializable]
public enum Style
{
    Farmhouse,
    Modern,
}

[Serializable]
public enum ItemCategory // Not decided on this yet
{
    Plant,
    Decor,
    Path,
    Water,
    Wall, // hedges and fences
}

[Serializable]
public enum ItemSubcategory // Not decided on this yet
{

}

// For placement and deletion of objects in the scene
[Serializable]
public enum PlacementMode
{
    None,
    Item,
    Path,
    Fence
}