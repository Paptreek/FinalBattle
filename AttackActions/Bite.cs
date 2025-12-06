namespace FinalBattle.AttackActions
{
    public class Bite : AttackAction
    {
        public override string Name { get; } = "BITE";
        public override int AttackDamage => 1;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}
