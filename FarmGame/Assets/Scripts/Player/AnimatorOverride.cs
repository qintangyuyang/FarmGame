using System.Collections;
using System.Collections.Generic;
using MFarm.Inventory;
using UnityEngine;

public class AnimatorOverride : MonoBehaviour
{
    private Animator[] animators;
    public SpriteRenderer holdItem;
    [Header("各个分布动画列表")]
    public List<AnimatorType> animatorTypes;

    private Dictionary<string, Animator> animatorNameDict = new Dictionary<string, Animator>();
    void Awake()
    {
        animators = GetComponentsInChildren<Animator>();
        foreach (var anim in animators)
        {
            //用 GameObject 名字做 key，重名会被 Add 抛异常，这里做去重保护
            if (!animatorNameDict.ContainsKey(anim.name))
                animatorNameDict.Add(anim.name, anim);
        }
    }

    void OnEnable()
    {
        EventHandler.ItemSelectEvent += OnItemSelectedEvent;
        EventHandler.BeforeSceneUnloadEvent += OnBeforeSceneUnloadEvent;
        EventHandler.HarvestAtPlayerPosition += OnHarvestAtPlayerPosition;
    }

    void OnDisable()
    {
        EventHandler.ItemSelectEvent -= OnItemSelectedEvent;
        EventHandler.BeforeSceneUnloadEvent -= OnBeforeSceneUnloadEvent;
        EventHandler.HarvestAtPlayerPosition -= OnHarvestAtPlayerPosition;
    }

    private void OnHarvestAtPlayerPosition(int id)
    {
        Sprite itemSprite = InventoryManager.Instance.GetItemDetails(id).itemOnWorldSprite;
        if (holdItem.enabled == false)
        {
            StartCoroutine(ShowItem(itemSprite));
        }

    }

    private IEnumerator ShowItem(Sprite itemSprite)
    {
        holdItem.sprite = itemSprite;
        holdItem.enabled = true;
        yield return new WaitForSeconds(1f);
        holdItem.enabled = false;
    }

    private void OnBeforeSceneUnloadEvent()
    {
        holdItem.enabled = false;
        SwitchAnimator(PartType.None);
    }

    private void OnItemSelectedEvent(ItemDetails itemDetails, bool isSelected)
    {
        //TODO:不同工具返回不同的动画在这里补全
        PartType currentType = itemDetails.itemType switch
        {
            ItemType.Seed => PartType.Carry,
            ItemType.Commodity => PartType.Carry,
            ItemType.HoeTool => PartType.Hoe,
            ItemType.WaterTool => PartType.Water,
            ItemType.CollectTool => PartType.Collect,
            ItemType.ChopTool => PartType.Chop,
            ItemType.BreakTool => PartType.Break,
            ItemType.ReapTool => PartType.Reap,
            _ => PartType.None
        };

        if (isSelected == false)
        {
            currentType = PartType.None;
            holdItem.enabled = false;
        }
        else
        {
            if (currentType == PartType.Carry)
            {
                holdItem.sprite = itemDetails.itemOnWorldSprite;
                holdItem.enabled = true;
            }
            else
            {
                holdItem.enabled = false;
            }
        }

        SwitchAnimator(currentType);
    }

    private void SwitchAnimator(PartType partType)
    {
        //1.先把所有部件复位成默认(None)，避免残留上一个物品/工具的控制器
        foreach (var item in animatorTypes)
        {
            if (item.partType == PartType.None)
                ApplyOverride(item);
        }

        //2.再套用当前工具的专属覆盖（没有对应条目就只保留默认，不会串味）
        if (partType == PartType.None) return;
        foreach (var item in animatorTypes)
        {
            if (item.partType == partType)
                ApplyOverride(item);
        }
    }

    /// <summary>
    /// 安全地给某个部件套用覆盖控制器，找不到部件时给出提示而不是抛异常
    /// </summary>
    private void ApplyOverride(AnimatorType item)
    {
        string partName = item.partName.ToString();

        if (animatorNameDict.TryGetValue(partName, out Animator anim) && anim != null)
        {
            anim.runtimeAnimatorController = item.animatorOverrideController;
        }
        else
        {
            Debug.LogWarning($"[AnimatorOverride] Player 下找不到名为「{partName}」且带 Animator 的子物体，部件动画无法切换。", this);
        }
    }

}
