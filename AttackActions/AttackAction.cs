namespace FinalBattle.AttackActions
{
    public abstract class AttackAction
    {
        public abstract string Name { get; }
        public abstract int AttackDamage { get; }
        public abstract DamageType DamageType { get; }
        public abstract int AttackRoll();

        public abstract void ExecuteAttack(Game game, Party attackingParty, List<Character> targetParty, Character character);

        public void ProcessDamage(Game game, Party party, List<Character> targetParty, Character character, string attackName, int damageAmount, AttackAction attack)
        {
            int choice = -1;
            List<int> validChoices = [];

            if (party.IsHuman)
            {
                Console.WriteLine($"\n[Available Targets]");
                Console.WriteLine($"-------------------");

                foreach (Character target in targetParty)
                {
                    validChoices.Add(target.Number);
                    Console.WriteLine($"{target.Number} = {target.Name}({target.Number})");
                }

                Console.WriteLine($"-------------------");
                Console.Write($"Choose your target: ");

                choice = ConsoleHelper.GetValidNumberChoice(validChoices.Max());
            }
            else
            {
                choice = targetParty.Count;
            }

            foreach (Character target in targetParty)
            {
                int attackRoll = AttackRoll();

                if (choice == target.Number && attackRoll == 1)
                {
                    Console.Write($"\n{character.Name}({character.Number}) used {attackName} against {target.Name}({target.Number}) and dealt ");
                    if (targetParty == game.HeroParty.PartyMembers)
                    {
                        ConsoleHelper.Write($"{damageAmount} ", ConsoleColor.Red);
                    }
                    else
                    {
                        ConsoleHelper.Write($"{damageAmount} ", ConsoleColor.Green);
                    }
                    Console.WriteLine($"damage!");

                    target.TakeDamage(damageAmount, attack);

                    if (target.CurrentHP <= 0)
                    {
                        party.KillCharacter(targetParty, target);
                        validChoices.Remove(target.Number);

                        if (target.CharacterType == CharacterType.Monster)
                        {
                            target.MoveEquippedWeaponToHeroInventory(game.HeroParty);
                        }

                        break;
                    }
                }
                else if (choice == target.Number && attackRoll == 0)
                {
                    Console.WriteLine($"\n{character.Name}({character.Number}) attempted to use {attackName} against {target.Name}({target.Number}) but MISSED!");
                }
            }
        }
    }
}

