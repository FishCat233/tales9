namespace Tales9.Combat
{
    public sealed class LeftBladeSkill : Skill
    {
        public LeftBladeSkill()
        {
            DisplayName = "左刀";
            Cooldown = 0.3f;
            Range = 7f;
            SlashScale = 0.7f;
            SlashSide = -1;
        }

        protected override void Cast(CombatContext context)
        {
            context.Target.TakeDamage(18f);
        }
    }
}
