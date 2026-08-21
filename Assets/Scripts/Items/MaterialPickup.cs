using UnityEngine;

namespace Tales9.Items
{
    public class MaterialPickup : MonoBehaviour
    {
        public MaterialType type = MaterialType.Wood;
        public int amount = 1;
        public Material material;

        private void Awake()
        {
            var visual = GameObject.CreatePrimitive(PrimitiveType.Cube);
            Destroy(visual.GetComponent<Collider>());
            visual.name = "Visual";
            visual.transform.SetParent(transform, false);
            visual.transform.localScale = Vector3.one * 0.45f;

            var rb = gameObject.AddComponent<Rigidbody>();
            rb.isKinematic = true;

            var col = gameObject.AddComponent<SphereCollider>();
            col.isTrigger = true;
            col.radius = 0.5f;

            if (material != null)
            {
                var r = visual.GetComponent<Renderer>();
                if (r != null) r.sharedMaterial = material;
            }
        }

        private void Update()
        {
            transform.Rotate(0f, 60f * Time.deltaTime, 0f, Space.World);
        }

        private void OnTriggerEnter(Collider other)
        {
            if (!other.CompareTag("Player")) return;
            PlayerInventory.AddMaterial(type, amount);
            Destroy(gameObject);
        }
    }
}
