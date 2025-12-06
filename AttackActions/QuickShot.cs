namespace FinalBattle.AttackActions
{
    public class QuickShot : AttackAction
    {
        public override string Name { get; } = "QUICK SHOT";
        public override int AttackDamage { get; } = 3;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override int AttackRoll() => Random.Shared.Next(2);

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}
