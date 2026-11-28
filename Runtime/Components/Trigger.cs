using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utilities
{
    public class Trigger : MonoBehaviour
    {
        public List<Rigidbody> RigidbodiesInside => _rigidbodiesInside;

        public event Action<Collider> Entered;
        public event Action<Collider> Exited;

        public Predicate<Rigidbody> RigidbodyCondition = null;
        public Predicate<Collider> EnterCondition = null;
        public Predicate<Collider> ExitCondition = null;
        
        private List<Rigidbody> _rigidbodiesInside = new();
        private Collider[] _volumeColliders;

        private void Awake()
        {
            _volumeColliders = GetComponentsInChildren<Collider>(true);
        }

        /// <summary>
        /// Returns whether a world-space point is inside any enabled trigger collider on this volume.
        /// </summary>
        public bool ContainsPoint(Vector3 point)
        {
            if (_volumeColliders == null)
                _volumeColliders = GetComponentsInChildren<Collider>(true);

            for (int i = 0; i < _volumeColliders.Length; i++)
            {
                Collider volumeCollider = _volumeColliders[i];
                if (volumeCollider == null || volumeCollider.enabled == false ||
                    volumeCollider.gameObject.activeInHierarchy == false || volumeCollider.isTrigger == false)
                    continue;

                Vector3 closestPoint = volumeCollider.ClosestPoint(point);
                if ((closestPoint - point).sqrMagnitude <= 0.000001f)
                    return true;
            }

            return false;
        }
        
        private void OnTriggerEnter(Collider other)
        {
            if (other.attachedRigidbody && _rigidbodiesInside.Contains(other.attachedRigidbody) == false)
            {
                if (RigidbodyCondition == null || RigidbodyCondition.Invoke(other.attachedRigidbody))
                    _rigidbodiesInside.Add(other.attachedRigidbody);
            }
            
            if (EnterCondition != null && EnterCondition.Invoke(other) == false)
                return;
            
            Entered?.Invoke(other);
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.attachedRigidbody && _rigidbodiesInside.Contains(other.attachedRigidbody))
                _rigidbodiesInside.Remove(other.attachedRigidbody);
            
            if (ExitCondition != null && ExitCondition.Invoke(other) == false)
                return;
            
            Exited?.Invoke(other);
        }
    }
}