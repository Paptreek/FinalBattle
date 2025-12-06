public abstract class Party
{
    public abstract bool IsHuman { get; set; }
    public abstract string Name { get; }
    public abstract List<ConsumableItem> Items { get; }
    public abstract List<Weapon> Weapons { get; }

    public void KillCharacter(List<Character> party, Character character)
    {
        if (character.CurrentHP <= 0)
        {
            party.Remove(character);
            Console.WriteLine($"\n{character.Name} has been defeated!");
        }
    }
}
