using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class ItemDetails
{
    /// <summary>物品id</summary>
    public int itemId;

    /// <summary>物品名字</summary>
    public string itemName;

    /// <summary>物品类型</summary>
    public ItemType itemType;

    /// <summary>物品icon</summary>
    public Sprite itemIcon;

    /// <summary>在世界地图上产生时显示的图片</summary>
    public Sprite itemOnWorldSprite;

    /// <summary>item详情</summary>
    public string itemDescription;

    /// <summary>使用范围</summary>
    public int itemUseRadius;

    /// <summary>是否能被拾取</summary>
    public bool canPickedup;

    /// <summary>是否能被扔下</summary>
    public bool canDropped;

    /// <summary>是否能被携带</summary>
    public bool canCarried;

    /// <summary>物品价值</summary>
    public int itemPrice;

    /// <summary>售卖时折扣的百分比</summary>
    [Range(0, 1)]
    public float sellPercentage;
}

[System.Serializable]
public struct InventoryItem
{
    public int itemID;
    public int itemAmount;
}

[System.Serializable]
public class AnimatorType
{
    public PartType partType;
    public PartName partName;
    public AnimatorOverrideController animatorOverrideController;
}

[System.Serializable]
public class SerializableVector3
{
    public float x, y, z;

    public SerializableVector3(Vector3 pos)
    {
        this.x = pos.x;
        this.y = pos.y;
        this.z = pos.z;
    }

    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }

    public Vector2Int ToVector2Int()
    {
        return new Vector2Int((int)x, (int)y);
    }
}

[System.Serializable]
public class SceneItem
{
    public int itemId;
    public SerializableVector3 position;
}

[System.Serializable]
public class TileProperty
{
    public Vector2Int tileCoordinate;
    public GridType gridType;
    public bool boolTypeValue;
}

[System.Serializable]
public class TileDetails
{
    public int gridX, gridY;
    public bool canDig;
    public bool canDropItem;
    public bool canPlaceFurniture;
    public bool isNPCObstacle;
    public int daysSinceDug = -1;
    public int daysSinceWatered = -1;
    public int seedItemID = -1;
    public int growthDays = -1;
    public int daysSinceLastHarvest = -1;
}
[System.Serializable]
public class NPCPosition
{
    public Transform npc;
    public string startScene;
    public Vector3 position;
}
[System.Serializable]
public class SceneRoute
{
    public string fromSceneName;
    public string gotoSceneName;
    public List<ScenePath> scenePathList;
}
//场景路径
[System.Serializable]
public class ScenePath
{
    public string sceneName;
    public Vector2Int fromGridCell;
    public Vector2Int gotoGridCell;
}