using System.Collections.Generic;
using Inventory.UserInterface;
using TMPro;
using UnityEngine;
using UnityEngine.Analytics;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using EventTrigger = UnityEngine.EventSystems.EventTrigger;

namespace Inventory.UserInterface
{
    public abstract class UserInterface : MonoBehaviour
    {
        public InventoryObject inventory;
        public Dictionary<GameObject, InventorySlot> slotOnInterface = new Dictionary<GameObject, InventorySlot>();

        [SerializeField] private int dragItemSizeX = 80;
        [SerializeField] private int dragItemSizeY = 80;

        public abstract void CreateSlot();

        private void Start()
        {
            for (int i = 0; i < inventory.container.items.Length; i++)
            {
                inventory.container.items[i].parent = this;
            }

            CreateSlot();
        }

        private void Update()
        {
            slotOnInterface.UpdateSlotDisplay();
        }
        
        protected void OnEnter(GameObject obj)
        {
            MouseData.SlotHoveredOver = obj;
        }
        
        protected void OnExit(GameObject obj)
        {
            MouseData.SlotHoveredOver = null;
        }
        
        protected void OnDragStart(GameObject obj)
        {
            MouseData.TempItemBeginDragged = CreateTempItem(obj);
        }
        
        protected void OnDragged(GameObject obj)
        {
            if (MouseData.TempItemBeginDragged)
            {
                MouseData.TempItemBeginDragged.GetComponent<RectTransform>().position = Input.mousePosition;
            }
        }
        
        protected void OnDragEnd(GameObject obj)
        {
           Destroy(MouseData.TempItemBeginDragged);
           if (MouseData.SlotHoveredOver)
           {
               InventorySlot slot = slotOnInterface[MouseData.SlotHoveredOver];
               inventory.SwapItem(slotOnInterface[obj], slot);
           }
        }
        
        private GameObject CreateTempItem(GameObject obj)
        {
            GameObject tempItem = null;
            if (slotOnInterface[obj].item.Id >= 0)
            {
                tempItem = new GameObject();
                var rt = tempItem.AddComponent<RectTransform>();
                rt.sizeDelta = new Vector2(dragItemSizeX, dragItemSizeY);
                tempItem.transform.SetParent(transform.parent);
                var image = tempItem.AddComponent<Image>();
                image.sprite = slotOnInterface[obj].ItemObject.icon;
                image.raycastTarget = false;
            }

            return tempItem;
        }

        protected void AddEvent(GameObject obj, EventTriggerType type, UnityAction<BaseEventData> action)
        {
            EventTrigger trigger = obj.GetComponent<EventTrigger>();
            var eventTrigger = new EventTrigger.Entry();
            eventTrigger.eventID = type;
            eventTrigger.callback.AddListener(action);
            trigger.triggers.Add(eventTrigger);
        }
    }
}

public static class MouseData
{
    public static GameObject TempItemBeginDragged;
    public static GameObject SlotHoveredOver;
}

public static class ExtensionMethod
{
    public static void UpdateSlotDisplay(this Dictionary<GameObject, InventorySlot> slotOnInterface)
    {
        foreach (var slot in slotOnInterface)
        {

            var iconImage = slot.Key.transform.GetChild(0).GetComponentInChildren<Image>();
            var text = slot.Key.GetComponentInChildren<TextMeshProUGUI>();
            
            if (slot.Value.item.Id > 0)
            {
                iconImage.sprite = slot.Value.ItemObject.icon;
                iconImage.color = new Color(1, 1, 1, 1);
                text.text = slot.Value.amount == 1 ? "" : slot.Value.amount.ToString("N0");
            }
            else
            {
                iconImage.sprite = null;
                iconImage.color = new Color(1, 1, 1, 0);
                text.text = "";
            }
        }
    }
}