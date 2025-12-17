using System;
using Inventory;
using Inventory.UserInterface;
using UnityEngine;

namespace Player
{
   public class PlayerInventory : MonoBehaviour
   {
      public InventoryObject inventoryObject;

      private void OnTriggerEnter(Collider other)
      {
         var groundItem = other.GetComponent<GroundItem>();
         if (groundItem != null)
         {
            Item item = new Item(groundItem.item);

            if (inventoryObject.AddItem(item, 1))
            {
               Destroy(other.gameObject);
            }
         }
      }

      private void OnApplicationQuit()
      {
         inventoryObject.container.Clear();
      }
   }
}
