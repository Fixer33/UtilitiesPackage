using UnityEngine;

namespace Utilities
{
    public class Billboard : MonoBehaviour
    {
        private enum FacingMode
        {
            FaceCameraPosition,
            MatchCameraForward
        }
        
        [SerializeField, Tooltip("Face the camera's position, or align with the camera's forward direction.")]
        private FacingMode _facingMode = FacingMode.FaceCameraPosition;

        [SerializeField, Tooltip("Keep the object's world-space X rotation from when this axis is locked.")]
        private bool _lockXAxis;

        [SerializeField, Tooltip("Keep the object's world-space Y rotation from when this axis is locked.")]
        private bool _lockYAxis;

        [SerializeField, Tooltip("Keep the object's world-space Z rotation from when this axis is locked.")]
        private bool _lockZAxis;

        private Camera _cachedMainCamera;
        private Vector3 _lockedWorldEulerAngles;
        private bool _wasXAxisLocked;
        private bool _wasYAxisLocked;
        private bool _wasZAxisLocked;

        private void OnEnable()
        {
            _lockedWorldEulerAngles = transform.eulerAngles;
            _wasXAxisLocked = _lockXAxis;
            _wasYAxisLocked = _lockYAxis;
            _wasZAxisLocked = _lockZAxis;
        }

        private void LateUpdate()
        {
            Camera cameraToFace = ResolveCamera();
            if (cameraToFace == null)
                return;

            Vector3 currentEulerAngles = transform.eulerAngles;
            CaptureNewlyLockedAxes(currentEulerAngles);

            Quaternion targetRotation;
            if (_facingMode == FacingMode.MatchCameraForward)
            {
                targetRotation = cameraToFace.transform.rotation;
            }
            else
            {
                Vector3 directionToCamera = cameraToFace.transform.position - transform.position;
                if (directionToCamera.sqrMagnitude <= 0.000001f)
                    return;

                targetRotation = Quaternion.LookRotation(directionToCamera, Vector3.up);
            }

            Vector3 targetEulerAngles = targetRotation.eulerAngles;
            if (_lockXAxis)
                targetEulerAngles.x = _lockedWorldEulerAngles.x;
            if (_lockYAxis)
                targetEulerAngles.y = _lockedWorldEulerAngles.y;
            if (_lockZAxis)
                targetEulerAngles.z = _lockedWorldEulerAngles.z;

            transform.rotation = Quaternion.Euler(targetEulerAngles);
        }

        private Camera ResolveCamera()
        {
            if (_cachedMainCamera == null)
                _cachedMainCamera = Camera.main;

            if (_cachedMainCamera == null)
                _cachedMainCamera = FindAnyObjectByType<Camera>();

            return _cachedMainCamera;
        }

        private void CaptureNewlyLockedAxes(Vector3 currentEulerAngles)
        {
            if (_lockXAxis && !_wasXAxisLocked)
                _lockedWorldEulerAngles.x = currentEulerAngles.x;
            if (_lockYAxis && !_wasYAxisLocked)
                _lockedWorldEulerAngles.y = currentEulerAngles.y;
            if (_lockZAxis && !_wasZAxisLocked)
                _lockedWorldEulerAngles.z = currentEulerAngles.z;

            _wasXAxisLocked = _lockXAxis;
            _wasYAxisLocked = _lockYAxis;
            _wasZAxisLocked = _lockZAxis;
        }
    }
}
