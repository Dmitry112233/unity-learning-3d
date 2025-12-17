using UnityEditor;
using UnityEngine;

namespace Inventory
{
   public class GroundItem : MonoBehaviour, ISerializationCallbackReceiver
   {
      public ItemObject item;

      public void OnBeforeSerialize()
      {
         GetComponentInChildren<SpriteRenderer>().sprite = item.icon;
         EditorUtility.SetDirty(GetComponentInChildren<SpriteRenderer>());
      }

      public void OnAfterDeserialize()
      {
      }
   }
}