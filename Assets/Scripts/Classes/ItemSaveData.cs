using System;

[Serializable]
public class ItemSaveData
{
    public string ItemID;
    public float PositionX;
    public float PositionY;
    public float PositionZ;
    public float RotationY;

    public ItemSaveData(ItemParent item)
    {
        ItemID = item.GetItemData().ItemID;
        PositionX = item.transform.position.x;
        PositionY = item.transform.position.y;
        PositionZ = item.transform.position.z;
        RotationY = item.GetRotation();
    }
}