namespace FinalBattle.AttackActions
{
    public class Unraveling : AttackAction
    {

        private Random _random = new();
        public override string Name { get; } = "UNRAVEL";
        public override int AttackDamage => _random.Next(0, 7);
        public override DamageType DamageType { get; } = DamageType.Decoding;
        public override int AttackRoll() => 1;

        public override void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character)
        {
            ProcessDamage(game, attackingParty, targetParty, character, Name, AttackDamage, this);
        }
    }
}