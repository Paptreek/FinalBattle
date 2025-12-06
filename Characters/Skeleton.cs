using FinalBattle.AttackActions;

public class Skeleton : Character
{
    public override string Name { get; } = "SKELETON";
    public override int Number { get; }
    public override int MaxHP { get; protected set; } = 5;
    public override List<AttackAction> AttackActions { get; } = [new BoneCrunch()];
    public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
    public override Weapon EquippedWeapon { get; set; }
    public override CharacterType CharacterType { get; } = CharacterType.Monster;
    public override AttackModifier AttackModifier { get; } = AttackModifier.None;
    public override DamageType DamageType { get; } = DamageType.Normal;
    public override StatusEffect StatusEffect { get; set; }

    public Skeleton(int number)
    {
        Number = number;
    }
}
