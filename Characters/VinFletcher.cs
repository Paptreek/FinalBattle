using FinalBattle.AttackActions;
using FinalBattle.EquipActions;

namespace FinalBattle.Characters
{
    public class VinFletcher : Character
    {
        public override string Name { get; } = "VIN FLETCHER";
        public override int Number { get; } = 2;
        public override int MaxHP { get; protected set; } = 15;
        public override List<AttackAction> AttackActions { get; } = [new Punch()];
        public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
        public override Weapon EquippedWeapon { get; set; }
        public override CharacterType CharacterType { get; } = CharacterType.Hero;
        public override AttackModifier AttackModifier { get; } = AttackModifier.None;
        public override DamageType DamageType { get; } = DamageType.Normal;
        public override StatusEffect StatusEffect { get; set; }

        public VinFletcher(EquipAction equipAction, Party currentParty)
        {
            equipAction.EquipWeapon(this, currentParty, Weapon.VinsBow, false);
        }
    }
}
