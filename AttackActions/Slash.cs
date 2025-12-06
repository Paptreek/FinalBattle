namespace FinalBattle.AttackActions
{
    public class Slash : AttackAction
    {
        public override string Name { get; } = "SLASH";
        public override int AttackDamage { get; } = 2;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}
