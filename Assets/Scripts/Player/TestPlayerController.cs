using UnityEngine;
using Tales9.Voxel;

namespace Tales9.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class TestPlayerController : MonoBehaviour
    {
        public float speed = 6f;
        public float sprintSpeed = 12f;
        public float jumpSpeed = 7f;
        public float gravity = 22f;
        public float respawnY = -20f;
        public Vector3 spawnPoint = new Vector3(8f, 40f, 8f);

        public bool autoStep = true;
        public float stepHeight = 0.6f;

        private CharacterController _cc;
        private Vector3 _velocity;
        private bool _stepping;

        private void Awake()
        {
            _cc = GetComponent<CharacterController>();
        }

        private void Update()
        {
            float h = Input.GetAxis("Horizontal");
            float v = Input.GetAxis("Vertical");

            Camera cam = Camera.main;
            Vector3 fwd = cam != null ? cam.transform.forward : transform.forward;
            Vector3 right = cam != null ? cam.transform.right : transform.right;
            fwd.y = 0f;
            right.y = 0f;
            fwd.Normalize();
            right.Normalize();

            Vector3 move = right * h + fwd * v;
            if (move.sqrMagnitude > 1f)
            {
                move.Normalize();
            }

            if (move.sqrMagnitude > 0.001f)
            {
                Quaternion look = Quaternion.LookRotation(move, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, look, 12f * Time.deltaTime);
            }

            bool sprinting = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
            float s = sprinting ? sprintSpeed : speed;
            _velocity.x = move.x * s;
            _velocity.z = move.z * s;

            if (_cc.isGrounded)
            {
                _velocity.y = -1f;
                if (Input.GetButtonDown("Jump"))
                {
                    _velocity.y = jumpSpeed;
                }
            }
            else
            {
                _velocity.y -= gravity * Time.deltaTime;
            }

            CollisionFlags flags = _cc.Move(_velocity * Time.deltaTime);

            if (autoStep && !_stepping && (flags & CollisionFlags.Sides) != 0)
            {
                TryAutoStep(move);
            }

            if (transform.position.y < respawnY)
            {
                _velocity = Vector3.zero;
                transform.position = spawnPoint;
            }
        }

        private void TryAutoStep(Vector3 move)
        {
            if (move.sqrMagnitude <= 0.001f || !_cc.isGrounded)
            {
                return;
            }

            float radius = _cc.radius;
            float probeRadius = radius * 0.8f;
            float probeOffset = radius + 0.6f;
            Vector3 pos = transform.position;
            Vector3 fwd = new Vector3(move.x, 0f, move.z).normalized;
            float feet = pos.y - _cc.height * 0.5f + _cc.skinWidth;
            Vector3 probe = pos + fwd * probeOffset;

            bool hasStep = Physics.CheckSphere(probe + Vector3.up * (feet - pos.y + stepHeight * 0.5f), probeRadius);
            bool headClear = !Physics.CheckCapsule(
                probe + Vector3.up * (stepHeight + 0.25f),
                probe + Vector3.up * (stepHeight + _cc.height * 0.75f),
                probeRadius);
            if (!hasStep || !headClear)
            {
                return;
            }

            float targetFeet = Mathf.Floor(feet * ChunkData.VoxelsPerUnit) / ChunkData.VoxelsPerUnit + ChunkData.VoxelUnit;
            float lift = Mathf.Max(0f, targetFeet - feet);

            _stepping = true;
            _cc.Move(Vector3.up * lift);
            _cc.Move(new Vector3(_velocity.x, 0f, _velocity.z) * Time.deltaTime);
            _stepping = false;
            _velocity.y = -1f;
        }
    }
}