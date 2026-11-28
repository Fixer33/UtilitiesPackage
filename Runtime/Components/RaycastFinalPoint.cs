using System;
using UnityEngine;

namespace Utilities
{
    public class RaycastFinalPoint : MonoBehaviour
    {
        [SerializeField] private float _range = 3000;
        [SerializeField] private LayerMask _layerMask;
        [SerializeField] private Transform _raycastOrigin;
        [SerializeField] private Transform _finalPoint;
        
        private void Update()
        {
            var ray = new Ray(_raycastOrigin.position, _raycastOrigin.forward);
            if (Physics.Raycast(ray, out var hitInfo, _range, _layerMask) == false)
            {
                _finalPoint.position = _raycastOrigin.position + _raycastOrigin.forward * _range;
            }
            else
            {
                _finalPoint.position = hitInfo.point;
            }
            
        }

        private void OnValidate()
        {
            _finalPoint ??= transform;
        }
    }
}