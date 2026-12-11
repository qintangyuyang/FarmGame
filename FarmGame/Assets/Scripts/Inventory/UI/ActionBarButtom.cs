using System.Collections;
using System.Collections.Generic;
using MFarm.Inventory;
using UnityEngine;

namespace Mfarm.Inventory
{
    [RequireComponent(typeof(SlotUI))]
    public class ActionBarButtom : MonoBehaviour
    {
        public KeyCode key;
        private SlotUI slotUI;

        void Awake()
        {
            slotUI = GetComponent<SlotUI>();
        }

        void Update()
        {
            if (Input.GetKeyDown(key))
            {
                if (slotUI.itemDetails != null)
                {
                    slotUI.isSelected = !slotUI.isSelected;
                    if (slotUI.isSelected)
                        slotUI.inventoryUI.UpdateSlotHightlight(slotUI.slotIndex);
                    else
                        slotUI.inventoryUI.UpdateSlotHightlight(-1);

                    EventHandler.CallItemSelectEvent(slotUI.itemDetails, slotUI.isSelected);
                }
            }
        }
    }
}
