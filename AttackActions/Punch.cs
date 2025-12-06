namespace FinalBattle.AttackActions
{
    public class Punch : AttackAction
    {
        public override string Name { get; } = "PUNCH";
        public override int AttackDamage { get; } = 1;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}