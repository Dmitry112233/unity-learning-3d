using UnityEngine;

namespace Inventory
{
    public enum ItemType
    {
        Food,
        Shield,
        Weapon,
        Sword
    }

    [CreateAssetMenu(fileName = "Item Object", menuName = "Inventory/Item/Item Object")]
    public class ItemObject : ScriptableObject
    {
        public string itemName;
        [TextArea(10,10)] public string description;
        public Sprite icon;
        public ItemType type;
        public bool isStackable;
        public Item data = new Item();

        public Item CreateItem()
        {
            Item newItem = new Item(this);
            return newItem;
        }
    }

    [System.Serializable]
    public class Item
    {
        public int Id;
        public string Name;
        public bool bIsStackable;

        public Item()
        {
            Name = "";
            Id = -1;
        }

        public Item(ItemObject itemObject)
        {
            Name = itemObject.itemName;
            Id = itemObject.data.Id;
        }
    }
}