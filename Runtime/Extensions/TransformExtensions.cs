using UnityEngine;

namespace Utilities.Extensions
{
    public static class TransformExtensions
    {
        /// <summary>Sets only the local X position.</summary>
        public static void SetLocalX(this Transform transform, float x)
        {
            var position = transform.localPosition;
            position.x = x;
            transform.localPosition = position;
        }

        /// <summary>Sets only the local Y position.</summary>
        public static void SetLocalY(this Transform transform, float y)
        {
            var position = transform.localPosition;
            position.y = y;
            transform.localPosition = position;
        }

        /// <summary>Sets only the local Z position.</summary>
        public static void SetLocalZ(this Transform transform, float z)
        {
            var position = transform.localPosition;
            position.z = z;
            transform.localPosition = position;
        }
    }
}
