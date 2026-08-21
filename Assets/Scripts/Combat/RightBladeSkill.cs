namespace Tales9.Combat
{
    public sealed class RightBladeSkill : Skill
    {
        public RightBladeSkill()
        {
            DisplayName = "右刀";
            Cooldown = 0.9f;
            Range = 8f;
            SlashScale = 1.5f;
            SlashSide = 1;
        }

        protected override void Cast(CombatContext context)
        {
            context.Target.TakeDamage(50f);
            context.Target.Shake(0.3f);
        }
    }
}
