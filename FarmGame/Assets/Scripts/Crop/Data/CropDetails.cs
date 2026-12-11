using UnityEngine;

[System.Serializable]
public class CropDetails
{
    public int seedItemID;
    [Header("不同阶段需要的天数")]
    public int[] growthDays;
    public int TotalGrowthDays
    {
        get
        {
            int totalDays = 0;
            foreach (var days in growthDays)
            {
                totalDays += days;
            }
            return totalDays;
        }
    }
    [Header("不同生长阶段物品Prefab")]
    public GameObject[] growthPrefabs;
    [Header("不同阶段的图片")]
    public Sprite[] growthSprites;
    [Header("可种植的季节")]
    public Season[] seasons;

    [Space]
    [Header("收割工具")]
    public int[] harvestToolItemId;
    [Header("每种工具使用次数")]
    public int[] requireActionCount;
    [Header("转换新物品id")]
    public int transferItemId;

    [Space]
    [Header("收割果实信息")]
    public int[] producedItemId;
    public int[] producedMinAmount;
    public int[] producedMaxAmount;
    public Vector2 spawnRadius;

    [Header("再次生长时间")]
    public int daysToRegrow;
    public int regrowTimes;

    [Header("Options")]
    public bool generateAtPlayerPosition;
    public bool hasAnimation;
    public bool hasParticalEffect;
    //TODO:其他
    public ParticaleEffectType effectType;
    public Vector3 effectPos;

    /// <summary>
    /// 检测当前工具是否可用
    /// </summary>
    /// <param name="toolId">工具id</param>
    /// <returns></returns>
    public bool CheckToolAvailable(int toolId)
    {
        foreach (var tool in harvestToolItemId)
        {
            if (tool == toolId)
                return true;
        }
        return false;
    }

    /// <summary>
    /// 获取工具需要使用的次数
    /// </summary>
    /// <param name="toolId">工具ID</param>
    /// <returns></returns>
    public int GetTotalRequireCount(int toolId)
    {
        for (int i = 0; i < harvestToolItemId.Length; i++)
        {
            if (harvestToolItemId[i] == toolId)
                return requireActionCount[i];
        }
        return -1;
    }
}
