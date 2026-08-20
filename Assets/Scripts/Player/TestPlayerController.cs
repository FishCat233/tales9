using UnityEngine;

namespace Tales9.Player
{
    [RequireComponent(typeof(CharacterController))]
    public class TestPlayerController : MonoBehaviour
    {
        public float speed = 6f;
        public float jumpSpeed = 7f;
        public float gravity = 22f;
        public float respawnY = -20f;
        public Vector3 spawnPoint = new Vector3(8f, 40f, 8f);

        private CharacterController _cc;
        private Vector3 _velocity;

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

            _velocity.x = move.x * speed;
            _velocity.z = move.z * speed;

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

            _cc.Move(_velocity * Time.deltaTime);

            if (transform.position.y < respawnY)
            {
                _velocity = Vector3.zero;
                transform.position = spawnPoint;
            }
        }
    }
}