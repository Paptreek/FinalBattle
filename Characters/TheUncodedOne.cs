using FinalBattle.AttackActions;

public class TheUncodedOne : Character
{
    public override string Name { get; } = "THE UNCODED ONE";
    public override int Number { get; }
    public override int MaxHP { get; protected set; } = 15;
    public override List<AttackAction> AttackActions { get; } = [new Unraveling()];
    public override List<ItemAction> ItemActions { get; } = [new HealthPotion()];
    public override Weapon EquippedWeapon { get; set; }
    public override CharacterType CharacterType { get; } = CharacterType.Monster;
    public override AttackModifier AttackModifier { get; } = AttackModifier.None;
    public override DamageType DamageType { get; } = DamageType.Decoding;
    public override StatusEffect StatusEffect { get; set; }


    public TheUncodedOne(int number)
    {
        Number = number;
    }
}