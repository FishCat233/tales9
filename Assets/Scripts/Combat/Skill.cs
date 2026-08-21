using UnityEngine;

namespace Tales9.Combat
{
    public abstract class Skill
    {
        public string DisplayName { get; protected set; }
        public float Cooldown { get; protected set; } = 0.5f;
        public float Range { get; protected set; } = 4f;
        public float SlashScale { get; protected set; } = 1f;
        public int SlashSide { get; protected set; } = 1;
        public float CooldownRemaining { get; protected set; }

        public bool IsReady => CooldownRemaining <= 0f;

        public void Tick(float deltaTime)
        {
            if (CooldownRemaining > 0f)
            {
                CooldownRemaining = Mathf.Max(0f, CooldownRemaining - deltaTime);
            }
        }

        public bool TryCast(CombatContext context)
        {
            if (!IsReady) return false;
            if (!CanCast(context)) return false;
            Cast(context);
            CooldownRemaining = Cooldown;
            return true;
        }

        protected virtual bool CanCast(CombatContext context)
        {
            return context != null && context.Target != null && context.Distance <= Range;
        }

        protected abstract void Cast(CombatContext context);
    }
}
