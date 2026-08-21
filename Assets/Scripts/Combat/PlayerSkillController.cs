using System.Collections;
using UnityEngine;
using Tales9.Items;
using Tales9.Nodes;

namespace Tales9.Combat
{
    public class PlayerSkillController : MonoBehaviour
    {
        public float aimRange = 30f;

        private Skill _leftBlade;
        private Skill _rightBlade;
        private Transform _caster;
        private int _clicks;

        private void Awake()
        {
            _caster = transform;
            _leftBlade = new LeftBladeSkill();
            _rightBlade = new RightBladeSkill();
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _leftBlade.Tick(dt);
            _rightBlade.Tick(dt);

            if (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1))
            {
                _clicks++;
            }

            if (Input.GetMouseButtonDown(0))
            {
                SpawnSlash(_leftBlade);
                _leftBlade.TryCast(BuildContext());
            }
            if (Input.GetMouseButtonDown(1))
            {
                SpawnSlash(_rightBlade);
                _rightBlade.TryCast(BuildContext());
            }
        }

        private void SpawnSlash(Skill skill)
        {
            float side = skill != null ? skill.SlashSide : 1f;
            float scale = skill != null ? skill.SlashScale : 1f;
            var go = GameObject.CreatePrimitive(PrimitiveType.Quad);
            go.name = "Slash";
            Destroy(go.GetComponent<Collider>());
            Vector3 pos = _caster.position + _caster.forward * 1.3f + Vector3.up * 1.1f + _caster.right * (side * 0.8f);
            go.transform.position = pos;
            go.transform.rotation = Quaternion.LookRotation(_caster.forward) * Quaternion.Euler(0f, 0f, -90f);
            float h = 1.6f * scale;
            float w = 1.4f * scale;
            go.transform.localScale = new Vector3(w, h, 1f);
            Material mat = MakeSlashMaterial(new Color(0.95f, 1f, 1f));
            go.GetComponent<Renderer>().sharedMaterial = mat;
            StartCoroutine(SlashAnim(go, w, h));
        }

        private static IEnumerator SlashAnim(GameObject go, float w, float h)
        {
            float t = 0f;
            const float dur = 0.16f;
            Vector3 baseScale = new Vector3(w, h, 1f);
            while (t < dur && go != null)
            {
                t += Time.deltaTime;
                float k = t / dur;
                float grow = Mathf.Sin(k * Mathf.PI) * w * 0.6f;
                go.transform.localScale = baseScale + new Vector3(grow, 0f, 0f);
                yield return null;
            }
            Destroy(go);
        }

        private static Material MakeSlashMaterial(Color color)
        {
            Shader shader = Shader.Find("Universal Render Pipeline/Unlit");
            if (shader == null) shader = Shader.Find("Unlit/Texture");
            var mat = new Material(shader);
            mat.SetTexture("_BaseMap", Texture2D.whiteTexture);
            mat.SetColor("_BaseColor", color);
            return mat;
        }

        private CombatContext BuildContext()
        {
            Vector3 origin = _caster.position + Vector3.up * 1.2f;
            Vector3 dir = _caster.forward;

            Node target = null;
            float dist = aimRange;
            float best = float.MaxValue;
            foreach (RaycastHit hit in Physics.RaycastAll(origin, dir, aimRange))
            {
                if (hit.collider.transform == _caster) continue;
                Node node = hit.collider.GetComponentInParent<Node>();
                if (node == null || !node.IsAlive) continue;
                if (hit.distance < best)
                {
                    best = hit.distance;
                    target = node;
                    dist = hit.distance;
                }
            }

            if (target == null)
            {
                FindNearbyTarget(ref target, ref dist);
            }

            return new CombatContext
            {
                Caster = _caster,
                Direction = dir,
                Distance = dist,
                Target = target
            };
        }

        private void FindNearbyTarget(ref Node target, ref float dist)
        {
            Vector3 center = _caster.position + Vector3.up * 1f;
            float radius = Mathf.Max(6f, _leftBlade.Range);
            foreach (Collider col in Physics.OverlapSphere(center, radius))
            {
                if (col.transform == _caster) continue;
                Node node = col.GetComponentInParent<Node>();
                if (node == null || !node.IsAlive) continue;
                Vector3 to = node.transform.position - _caster.position;
                to.y = 0f;
                if (Vector3.Dot(to.normalized, _caster.forward) < 0.4f) continue;
                float d = Vector3.Distance(_caster.position, node.transform.position);
                if (d < dist)
                {
                    dist = d;
                    target = node;
                }
            }
        }

        private void OnGUI()
        {
            GUILayout.BeginArea(new Rect(10f, 10f, 320f, 150f));
            GUILayout.Label("木头: " + PlayerInventory.Wood);
            GUILayout.Label(SkillLine("左刀(左键)", _leftBlade));
            GUILayout.Label(SkillLine("右刀(右键)", _rightBlade));
            GUILayout.Label("点击计数: " + _clicks);
            GUILayout.EndArea();
        }

        private static string SkillLine(string name, Skill skill)
        {
            if (skill == null) return name + ": -";
            return skill.IsReady ? name + ": 就绪" : name + ": 冷却 " + skill.CooldownRemaining.ToString("0.0");
        }
    }
}
