using UnityEngine;

namespace Inventory
{
   [CreateAssetMenu(fileName = "Item Database", menuName = "Inventory/Item/Item Database")]
   public class ItemDataBaseObject : ScriptableObject, ISerializationCallbackReceiver
   {
      public ItemObject[] items;

      public void UpdateId()
      {
         for (int i = 0; i < items.Length; i++)
         {
            if (items != null && items[i].data.Id != i)
            {
               items[i].data = items[i].CreateItem();
            }
         }
      }

      public void OnBeforeSerialize()
      {
      }

      public void OnAfterDeserialize()
      {
         UpdateId();
      }
   }
}
