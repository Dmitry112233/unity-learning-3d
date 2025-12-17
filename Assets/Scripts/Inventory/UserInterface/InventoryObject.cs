using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace Inventory.UserInterface
{
    [CreateAssetMenu(fileName = "New Inventory", menuName = "Inventory/Item/New Inventory")]
    public class InventoryObject : ScriptableObject
    {
        public ItemDataBaseObject database;
        public Inventory container;
        public bool onInventoryChanged;
        public string savePath;

        public bool AddItem(Item item, int amount)
        {
            InventorySlot slot = FindItemOnInventorySlot(item);
            if (!database.items[item.Id].isStackable || slot == null)
            {
                SetEmptySlot(item, amount);
                return true;
            }

            slot.AddAmount(amount);
            return true;
        }

        private InventorySlot FindItemOnInventorySlot(Item item)
        {
            for (int i = 0; i < container.items.Length; i++)
            {
                if (container.items[i].item.Id == item.Id) return container.items[i];
            }

            return null;
        }

        public void SwapItem(InventorySlot oldSlot, InventorySlot newSlot)
        {
            InventorySlot temp = new InventorySlot(newSlot.item, newSlot.amount);
            newSlot.UpdateSlot(oldSlot.item, oldSlot.amount);
            oldSlot.UpdateSlot(temp.item, temp.amount);
        }

        public void RemoveItem(Item item)
        {
            for (int i = 0; i < container.items.Length; i++)
            {
                if (container.items[i].item == item)
                {
                    container.items[i].UpdateSlot(null, 0);
                }
            }
        }
        
        [ContextMenu("Inventory Save")]
        public void InventorySave()
        {
            string saveData = JsonUtility.ToJson(this, true);
            BinaryFormatter bf = new BinaryFormatter();
            FileStream stream = File.Create(string.Concat(Application.persistentDataPath, savePath));
            bf.Serialize(stream, saveData);
            stream.Close();
        }
        
        [ContextMenu("Load Inventory")]
        public void InventoryLoad()
        {
            if (File.Exists(string.Concat(Application.persistentDataPath, savePath)))
            {
                BinaryFormatter bf = new BinaryFormatter();
                FileStream stream = File.Open(string.Concat(Application.persistentDataPath, savePath), FileMode.Open);
                JsonUtility.FromJsonOverwrite(bf.Deserialize(stream).ToString(), this);
                
                Inventory newContainer = (Inventory)bf.Deserialize(stream);
                for (int i = 0; i < container.items.Length; i++)
                {
                    container.items[i].UpdateSlot(newContainer.items[i].item, newContainer.items[i].amount);
                };
                stream.Close();
            }
        }

        [ContextMenu("Clear Inventory")]
        public void Clear()
        {
            container = new Inventory();
        }

        private InventorySlot SetEmptySlot(Item item, int amount)
        {
            for (int i = 0; i < container.items.Length; i++)
            {
                if (container.items[i].item.Id == -1)
                {
                    container.items[i].UpdateSlot(item, amount);
                    return container.items[i];
                }
            }

            return null;
        }
    }

    [System.Serializable]
    public class Inventory
    {
        public InventorySlot[] items = new InventorySlot[20];

        public void Clear()
        {
            for (int i = 0; i < items.Length; i++)
            {
                items[i].UpdateSlot(new Item(), 0);
            }
        }
    }

    [System.Serializable]
    public class InventorySlot
    {
        public ItemType[] allowedTypes = new ItemType[0];
        public UserInterface parent;
        public Item item;
        public int amount;

        public ItemObject ItemObject
        {
            get
            {
                if (item.Id >= 0)
                {
                    return parent.inventory.database.items[item.Id];
                }

                return null;
            }
        }

        public InventorySlot()
        {
            item = null;
            amount = 0;
        }

        public InventorySlot(Item item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }

        public void UpdateSlot(Item item, int amount)
        {
            this.item = item;
            this.amount = amount;
        }

        public void RemoveItem()
        {
            item = new Item();
            amount = 0;
        }

        public void AddAmount(int value)
        {
            amount += value;
        }

        public bool CanPlaceInSlot(ItemObject itemObject)
        {
            if (allowedTypes.Length <= 0 || !itemObject || itemObject.data.Id < 0) return true;

            for (int i = 0; i < allowedTypes.Length; i++)
            {
                if (itemObject.type == allowedTypes[i]) return true;
            }

            return false;
        }
    }
}