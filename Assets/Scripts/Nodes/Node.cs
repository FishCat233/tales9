using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Tales9.Nodes
{
    public abstract class Node : MonoBehaviour
    {
        public float maxHealth = 100f;
        public float respawnTime = 30f;
        public float barHeight = 2f;
        public float barWidth = 1.4f;
        public float barThickness = 0.08f;

        public float CurrentHealth { get; protected set; }
        public bool IsAlive { get; private set; } = true;

        private readonly List<Renderer> _renderers = new List<Renderer>();
        private readonly List<Collider> _colliders = new List<Collider>();
        private Transform _barPivot;
        private Transform _barFill;
        private Material _barFillMat;
        private Vector3 _basePos;
        private float _shake;

        protected virtual void Start()
        {
            _basePos = transform.position;
            CurrentHealth = maxHealth;
            IsAlive = true;
            CollectVisuals();
            BuildHealthBar();
        }

        public void Shake(float strength)
        {
            if (!IsAlive) return;
            _shake = Mathf.Max(_shake, strength);
        }

        protected virtual void Update()
        {
            if (_shake > 0.01f)
            {
                transform.position = _basePos + Random.insideUnitSphere * _shake;
                _shake = Mathf.Lerp(_shake, 0f, 8f * Time.deltaTime);
            }
            else if (transform.position != _basePos)
            {
                transform.position = _basePos;
            }
        }

        private void CollectVisuals()
        {
            _renderers.Clear();
            _colliders.Clear();
            GetComponentsInChildren(true, _renderers);
            GetComponentsInChildren(true, _colliders);
        }

        public virtual void TakeDamage(float amount)
        {
            if (!IsAlive) return;
            CurrentHealth -= amount;
            OnDamaged(amount);
            if (CurrentHealth <= 0f)
            {
                CurrentHealth = 0f;
                Die();
            }
        }

        protected virtual void OnDamaged(float amount) { }

        protected virtual void Die()
        {
            IsAlive = false;
            SpawnDrops();
            SetVisible(false);
            StartCoroutine(RespawnRoutine());
        }

        private IEnumerator RespawnRoutine()
        {
            yield return new WaitForSeconds(respawnTime);
            if (this == null) yield break;
            CurrentHealth = maxHealth;
            IsAlive = true;
            SetVisible(true);
        }

        public void SetVisible(bool visible)
        {
            foreach (Renderer r in _renderers) if (r != null) r.enabled = visible;
            foreach (Collider c in _colliders) if (c != null) c.enabled = visible;
            if (_barPivot != null) _barPivot.gameObject.SetActive(visible);
        }

        private void BuildHealthBar()
        {
            var root = new GameObject("HealthBar");
            root.transform.SetParent(transform, false);
            root.transform.localPosition = new Vector3(0f, barHeight, 0f);
            root.transform.localScale = new Vector3(barWidth, barWidth * barThickness, 1f);
            _barPivot = root.transform;

            var bg = GameObject.CreatePrimitive(PrimitiveType.Quad);
            bg.name = "BG";
            Destroy(bg.GetComponent<Collider>());
            bg.transform.SetParent(_barPivot, false);
            SetQuadMat(bg, new Color(0f, 0f, 0f, 0.85f));

            var fill = GameObject.CreatePrimitive(PrimitiveType.Quad);
            fill.name = "Fill";
            Destroy(fill.GetComponent<Collider>());
            fill.transform.SetParent(_barPivot, false);
            fill.transform.localPosition = new Vector3(-0.5f, 0f, 0f);
            fill.transform.localScale = Vector3.one;
            _barFill = fill.transform;
            _barFillMat = SetQuadMat(fill, Color.green);
        }

        private static Material SetQuadMat(GameObject go, Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            var mat = new Material(shader);
            mat.SetTexture("_BaseMap", Texture2D.whiteTexture);
            mat.SetColor("_BaseColor", color);
            var r = go.GetComponent<Renderer>();
            if (r != null) r.sharedMaterial = mat;
            return mat;
        }

        protected virtual void LateUpdate()
        {
            if (_barPivot == null || !IsAlive) return;
            Camera cam = Camera.main;
            if (cam != null) _barPivot.rotation = cam.transform.rotation;
            float frac = Mathf.Clamp01(CurrentHealth / Mathf.Max(0.001f, maxHealth));
            _barFill.localScale = new Vector3(frac, 1f, 1f);
            _barFill.localPosition = new Vector3(-0.5f + frac * 0.5f, 0f, 0f);
            if (_barFillMat != null) _barFillMat.color = Color.Lerp(Color.red, Color.green, frac);
        }

        protected abstract void SpawnDrops();
    }
}
