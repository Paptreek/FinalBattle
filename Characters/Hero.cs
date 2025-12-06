using FinalBattle.AttackActions;

public class Hero : Character
{
    public override string? Name { get; } // need to find a way to fix this warning
    public override int Number { get; } = 1;
    public override int MaxHP { get; protected set; } = 25;
    public override List<AttackAction> AttackActions { get; } = [new Punch()];
    public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
    public override Weapon EquippedWeapon { get; set; }
    public override CharacterType CharacterType { get; } = CharacterType.Hero;
    public override AttackModifier AttackModifier { get; } = AttackModifier.ObjectSight;
    public override DamageType DamageType { get; } = DamageType.Normal;
    public override StatusEffect StatusEffect { get; set; }

    public Hero()
    {
        Console.Write($"Enter the Hero's name: ");
        Name = Console.ReadLine();
        Console.WriteLine();
    }
}
