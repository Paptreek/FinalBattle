using FinalBattle.EquipActions;
using FinalBattle.Characters;

public class HeroParty : Party
{
    public readonly List<Character> PartyMembers = [];
    public override bool IsHuman { get; set; }
    public override string? Name { get; } // need to fix this warning
    public override List<ConsumableItem> Items { get; } = [ConsumableItem.HealthPotion];
    public override List<Weapon> Weapons { get; } = [Weapon.Sword];

    public HeroParty()
    {
        Console.Write("Enter your party name: ");
        Name = Console.ReadLine();
    }

    public bool HasMembers() => PartyMembers.Count > 0;

    public void CreateHeroParty(EquipAction equipAction)
    {
        PartyMembers.Add(new Hero());
        PartyMembers.Add(new VinFletcher(equipAction, this));
    }
}
