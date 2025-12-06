using FinalBattle.EquipActions;
using FinalBattle.Characters;

public class MonsterParty : Party
{
    public readonly List<Character> PartyMembers = [];
    public override bool IsHuman { get; set; }
    public override string Name { get; } = "THE UNCODED ONE'S ARMY";
    public override List<ConsumableItem> Items { get; } = [];
    public override List<Weapon> Weapons { get; } = [];

    public bool HasMembers() => PartyMembers.Count > 0;

    public void CreateFirstMonsterParty(EquipAction equipAction)
    {
        Items.Add(ConsumableItem.HealthPotion);

        PartyMembers.Add(new Skeleton(1));

        foreach (Character character in PartyMembers)
        {
            equipAction.EquipWeapon(character, this, Weapon.Dagger, false);
        }
    }

    public void CreateSecondMonsterParty(Game game)
    {
        Items.Add(ConsumableItem.HealthPotion);
        Weapons.Add(Weapon.Dagger);
        //Weapons.Add(Weapon.Dagger);

        PartyMembers.Add(new Skeleton(1));
        PartyMembers.Add(new Goblin(2));
        PartyMembers.Add(new Skeleton(3));
        PartyMembers.Add(new Goblin(4));
    }

    public void CreateThirdMonsterParty(Game game)
    {
        Items.Add(ConsumableItem.HealthPotion);
        PartyMembers.Add(new StoneAmarok(1));
        PartyMembers.Add(new StoneAmarok(2));
    }

    public void CreateFinalMonsterParty(Game game)
    {
        Items.Add(ConsumableItem.HealthPotion);
        PartyMembers.Add(new TheUncodedOne(1));
    }

    public void MoveInventoryToHeroParty(HeroParty heroParty)
    {
        if (Items.Count > 0)
        {
            foreach (ConsumableItem item in Items)
            {
                heroParty.Items.Add(item);
                ConsoleHelper.WriteLine($"{Name} dropped {item}. It was added to {heroParty.Name} inventory!", ConsoleColor.Green);
            }
        }

        Items.Clear();

        if (Weapons.Count > 0)
        {
            foreach (Weapon weapon in Weapons)
            {
                heroParty.Weapons.Add(weapon);
                Console.WriteLine($"{Name} dropped {weapon}. It was added to {heroParty.Name} inventory!", ConsoleColor.Green);
            }
        }

        Weapons.Clear();
    }
}
