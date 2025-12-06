public class HealthPotion : ItemAction
{
    public override string Name { get; } = "HEALTH POTION";

    public override void ExecuteItem(Character character, Party party)
    {
        if (party.Items.Contains(ConsumableItem.HealthPotion))
        {
            character.CurrentHP += Math.Clamp(10, 0, character.MaxHP - character.CurrentHP);
            Console.WriteLine($"{character.Name} used {Name} and is now at {character.CurrentHP} HP!");
            Console.WriteLine();
            party.Items.Remove(ConsumableItem.HealthPotion);

            if (character.StatusEffect == StatusEffect.Diseased)
            {
                Console.WriteLine($"{character.Name} has been cured of their disease!\n");
                character.StatusEffect = StatusEffect.None;
            }
        }
        else
        {
            Console.WriteLine($"No {Name} available!");
        }
    }

    public void ComputerPlayerExecuteItem(Character character, Party party)
    {
        character.CurrentHP += Math.Clamp(10, 0, character.MaxHP - character.CurrentHP);
        Console.WriteLine($"\n{character.Name} used {Name} and is now at {character.CurrentHP} HP!");
        Console.WriteLine();
        party.Items.Remove(ConsumableItem.HealthPotion);

        if (character.StatusEffect == StatusEffect.Diseased)
        {
            Console.WriteLine($"{character.Name} has been cured of their disease!");
            character.StatusEffect = StatusEffect.None;
        }
    }
}