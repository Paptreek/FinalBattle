namespace FinalBattle.AttackActions
{
    public class DiseasedClaw : AttackAction
    {
        public override string Name { get; } = "DISEASED CLAW";
        public override int AttackDamage => 1;
        public override DamageType DamageType { get; } = DamageType.Diseased;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}
