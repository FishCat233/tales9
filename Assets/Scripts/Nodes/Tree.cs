using UnityEngine;
using Tales9.Items;

namespace Tales9.Nodes
{
    public class Tree : Node
    {
        public MaterialType dropMaterial = MaterialType.Wood;
        public int dropCount = 3;
        public float trunkHeight = 3f;
        public float trunkRadius = 0.3f;
        public float canopyRadius = 1.2f;

        private Material _trunkMat;
        private Material _leafMat;
        private Material _pickupMat;

        public void Setup(float health, float respawn, MaterialType drop, int dropCount,
            Material trunk, Material leaf, Material pickup)
        {
            maxHealth = health;
            respawnTime = respawn;
            dropMaterial = drop;
            this.dropCount = dropCount;
            _trunkMat = trunk;
            _leafMat = leaf;
            _pickupMat = pickup;
            barHeight = trunkHeight + canopyRadius + 0.8f;
        }

        protected override void Start()
        {
            BuildVisuals();
            base.Start();
        }

        private void BuildVisuals()
        {
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(trunk.GetComponent<Collider>());
            trunk.name = "Trunk";
            trunk.transform.SetParent(transform, false);
            trunk.transform.localPosition = new Vector3(0f, trunkHeight * 0.5f, 0f);
            trunk.transform.localScale = new Vector3(trunkRadius * 2f, trunkHeight * 0.5f, trunkRadius * 2f);
            Apply(trunk, _trunkMat);

            var canopy = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(canopy.GetComponent<Collider>());
            canopy.name = "Canopy";
            canopy.transform.SetParent(transform, false);
            canopy.transform.localPosition = new Vector3(0f, trunkHeight + canopyRadius * 0.2f, 0f);
            float d = canopyRadius * 2f;
            canopy.transform.localScale = new Vector3(d, d, d);
            Apply(canopy, _leafMat);

            var top = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(top.GetComponent<Collider>());
            top.name = "CanopyTop";
            top.transform.SetParent(transform, false);
            top.transform.localPosition = new Vector3(0f, trunkHeight + canopyRadius * 1.1f, 0f);
            float td = canopyRadius * 1.2f;
            top.transform.localScale = new Vector3(td, td, td);
            Apply(top, _leafMat);

            var col = gameObject.AddComponent<CapsuleCollider>();
            float total = trunkHeight + canopyRadius * 2f;
            col.center = new Vector3(0f, total * 0.5f, 0f);
            col.height = total;
            col.radius = canopyRadius;
        }

        private static void Apply(GameObject go, Material mat)
        {
            var r = go.GetComponent<Renderer>();
            if (r != null && mat != null) r.sharedMaterial = mat;
        }

        protected override void SpawnDrops()
        {
            for (int i = 0; i < dropCount; i++)
            {
                var go = new GameObject("WoodPickup");
                Vector3 pos = transform.position;
                pos.x += Random.Range(-0.6f, 0.6f);
                pos.z += Random.Range(-0.6f, 0.6f);
                pos.y += 0.5f;
                go.transform.position = pos;

                var p = go.AddComponent<MaterialPickup>();
                p.type = dropMaterial;
                p.amount = 1;
                p.material = _pickupMat;
            }
        }
    }
}
