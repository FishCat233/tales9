using UnityEngine;

namespace Tales9.Player
{
    public class ThirdPersonCameraController : MonoBehaviour
    {
        public Transform target;
        public float distance = 8f;
        public float height = 2f;
        public float sensitivity = 3f;
        public float minPitch = -40f;
        public float maxPitch = 60f;
        public float maxPitchRig = 1.5f;

        private float _yaw;
        private float _pitch = 20f;

        private const string PlayerTag = "Player";

        private void LateUpdate()
        {
            if (target == null)
            {
                GameObject go = GameObject.FindGameObjectWithTag(PlayerTag);
                if (go != null)
                {
                    target = go.transform;
                }
            }
            if (target == null)
            {
                return;
            }

            _yaw += Input.GetAxis("Mouse X") * sensitivity;
            _pitch -= Input.GetAxis("Mouse Y") * sensitivity;
            _pitch = Mathf.Clamp(_pitch, minPitch, maxPitch);

            Quaternion rotation = Quaternion.Euler(_pitch, _yaw, 0f);
            Vector3 lookTarget = target.position + Vector3.up * maxPitchRig;
            Vector3 desired = lookTarget + rotation * Vector3.back * distance;

            Vector3 pos = CollideDistance(lookTarget, desired);

            transform.position = pos;
            transform.rotation = Quaternion.LookRotation(lookTarget - pos, Vector3.up);
        }

        private static Vector3 CollideDistance(Vector3 from, Vector3 desired)
        {
            Vector3 dir = desired - from;
            float dist = dir.magnitude;
            if (dist < 0.01f)
            {
                return desired;
            }
            if (Physics.Raycast(from, dir.normalized, out RaycastHit hit, dist))
            {
                return hit.point + dir.normalized * 0.3f;
            }
            return desired;
        }
    }
}