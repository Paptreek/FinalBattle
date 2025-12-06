using FinalBattle.AttackActions;

namespace FinalBattle.Characters
{
    public class Goblin : Character
    {
        public override string Name { get; } = "GOBLIN";
        public override int Number { get; }
        public override int MaxHP { get; protected set; } = 6;
        public override List<AttackAction> AttackActions { get; } = [new DiseasedClaw()];
        public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
        public override Weapon EquippedWeapon { get; set; }
        public override CharacterType CharacterType { get; } = CharacterType.Monster;
        public override AttackModifier AttackModifier { get; } = AttackModifier.None;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override StatusEffect StatusEffect { get; set; }

        public Goblin(int number)
        {
            Number = number;
        }
    }
}
