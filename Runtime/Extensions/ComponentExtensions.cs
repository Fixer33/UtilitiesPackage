using UnityEngine;

namespace Utilities.Extensions
{
    public static class ComponentExtensions
    {
        /// <summary>Sets the controller height and keeps its bottom where it was (center at half the height).</summary>
        public static void SetHeight(this CharacterController characterController, float height)
        {
            characterController.height = height;
            characterController.center = characterController.center.WithY(height / 2);
        }

        /// <summary>Index of the highest layer set in the mask (for a single-layer mask: its layer). -1 when the mask is empty.</summary>
        public static int ToLayer(this LayerMask layerMask)
        {
            int layerNumber = 0;
            int layer = layerMask.value;
            while (layer > 0)
            {
                layer >>= 1;
                layerNumber++;
            }
            return layerNumber - 1;
        }
    }
}
