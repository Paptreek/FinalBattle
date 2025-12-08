namespace FinalBattle.AttackActions
{
    public class Slash : AttackAction
    {
        private readonly Random _damage = new();
        public override string Name { get; } = "SLASH";
        public override int AttackDamage => _damage.Next(1, 3);
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}
