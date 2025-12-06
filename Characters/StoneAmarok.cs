using FinalBattle.AttackActions;

namespace FinalBattle.Characters
{
    public class StoneAmarok : Character
    {
        public override string Name { get; } = "STONE AMAROK";
        public override int Number { get; }
        public override int MaxHP { get; protected set; } = 4;
        public override List<AttackAction> AttackActions { get; } = [new Bite()];
        public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
        public override Weapon EquippedWeapon { get; set; }
        public override CharacterType CharacterType { get; } = CharacterType.Monster;
        public override AttackModifier AttackModifier { get; } = AttackModifier.StoneArmor;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override StatusEffect StatusEffect { get; set; }

        public StoneAmarok(int number)
        {
            Number = number;
        }
    }
}
