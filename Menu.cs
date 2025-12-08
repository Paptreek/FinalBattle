using FinalBattle.AttackActions;
using FinalBattle.EquipActions;

public class Menu
{
    private HealthPotion _healthPotion = new();
    private EquipAction _equipAction = new();
    private readonly Random _random = new();

    public void CreateGame(Game game)
    {
        game.CreateInitialParties();

        Console.WriteLine($"Game Types:\n");
        Console.WriteLine($"1 - Player vs Computer");
        Console.WriteLine($"2 - Computer vs Computer");
        Console.WriteLine($"3 - Player vs Player");
        Console.Write($"\nYour Choice: ");

        int? choice = ConsoleHelper.GetValidNumberChoice(3);

        bool gameType = choice switch
        {
            1 => game.HeroParty.IsHuman = true,
            2 => game.HeroParty.IsHuman = false,
            3 => game.SetBothPartiesHuman(),
            _ => game.HeroParty.IsHuman = true,
        };

        Console.Clear();
    }

    public void GetPlayerActionChoice(Game game, Party currentParty, List<Character> targetParty, Character character)
    {
        int? choice;
        int chanceToUsePotion = _random.Next(4);
        int chanceToEquipGear = _random.Next(2);

        if (currentParty.IsHuman)
        {
            ConsoleHelper.WriteLine($"\nIt is {character.Name}'s turn!", ConsoleColor.Cyan);

            ConsoleHelper.WriteLine($"\n[Available Actions]", ConsoleColor.White);
            Console.WriteLine($"-------------------");
            Console.WriteLine($"1 - Attack");

            if (currentParty.Items.Count > 0)
            {
                Console.WriteLine($"2 - Use Item");
            }
            if (currentParty.Weapons.Count > 0)
            {
                Console.WriteLine($"3 - Equip Weapon");
            }

            Console.WriteLine($"4 - Skip Turn");
            Console.WriteLine($"-------------------");
            Console.Write($"Choose an action: ");

            choice = ConsoleHelper.GetValidNumberChoice(4);

            Console.WriteLine();

            switch (choice)
            {
                case 1:
                    character.ExecuteAttackAction(game, currentParty, targetParty);
                    break;
                case 2:
                    character.ExecuteItemAction(currentParty, character);
                    break;
                case 3:
                    character.ExecuteWeaponEquipAction(_equipAction, currentParty);
                    break;
                case 4:
                    PrintSkipTurn(character);
                    break;
            };
        }
        else
        {
            if (targetParty.Count > 0)
            {
                if (character.CurrentHP < character.MaxHP / 2 && currentParty.Items.Contains(ConsumableItem.HealthPotion) && chanceToUsePotion == 3)
                {
                    _healthPotion.ComputerPlayerExecuteItem(character, currentParty);
                }
                else if (currentParty.Weapons.Count > 0 && !character.HasWeaponEquipped && chanceToEquipGear == 1)
                {
                    _equipAction.EquipWeapon(character, currentParty, currentParty.Weapons[0], true);
                }
                else
                {
                    character.ExecuteAttackAction(game, currentParty, targetParty);
                }
            }
        }
    }

    // ATTACK MENUS

    public AttackAction GetPlayerAttackChoice(Character character)
    {
        ConsoleHelper.WriteLine($"[Attack Choices]", ConsoleColor.White);
        Console.WriteLine($"----------------");

        for (int i = 0; i < character.AttackActions.Count; i++)
        {
            Console.WriteLine($"{i + 1} = {character.AttackActions[i].Name}");
        }

        Console.WriteLine($"----------------");
        Console.Write($"Choose an attack: ");

        int choice = ConsoleHelper.GetValidNumberChoice(character.AttackActions.Count);
        return character.AttackActions[choice - 1];
    }

    public AttackAction GenerateRandomAttack(Character character)
    {
        int choice = _random.Next(character.AttackActions.Count);
        return character.AttackActions[character.AttackActions.Count - 1]; // use this to have AI pick most recently added attack
        //return character.AttackActions[choice]; // use this to randomize which attack AI uses
    }

    // ITEM MENUS

    public ItemAction GetPlayerItemChoice(Character character, Party party)
    {
        ConsoleHelper.WriteLine($"[Item Choices]", ConsoleColor.White);
        Console.WriteLine($"--------------");

        for (int i = 0; i < character.ItemActions.Count; i++)
        {
            Console.WriteLine($"{i + 1} = {character.ItemActions[i].Name} [QTY: {party.Items.Count}]");
        }

        Console.WriteLine($"--------------");
        Console.Write($"Choose an item: ");

        int choice = ConsoleHelper.GetValidNumberChoice(character.ItemActions.Count);

        Console.WriteLine();

        return character.ItemActions[choice - 1];
    }

    // GEAR MENUS

    public Weapon GetPlayerWeaponChoice(Character character, Party party)
    {
        ConsoleHelper.WriteLine($"[Weapon Choices]", ConsoleColor.White);
        Console.WriteLine($"----------------");

        for (int i = 0; i < party.Weapons.Count; i++)
        {
            Console.WriteLine($"{i + 1} = {party.Weapons[i].ToString().ToUpper()}");
        }

        Console.WriteLine($"----------------");
        Console.Write($"Choose a weapon: ");

        int choice = ConsoleHelper.GetValidNumberChoice(party.Weapons.Count);

        return party.Weapons[choice - 1];
    }

    // OTHER

    public void PrintSkipTurn(Character character)
    {
        Console.WriteLine($"{character.Name} is taking a rest.\n");
    }
}