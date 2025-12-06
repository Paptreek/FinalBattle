using FinalBattle.AttackActions;
using FinalBattle.EquipActions;

public abstract class Character
{
    protected Random _random = new();
    protected Menu _menu = new();

    public abstract string Name { get; }
    public abstract int Number { get; }
    public abstract int MaxHP { get; protected set; }
    public abstract List<AttackAction> AttackActions { get; }
    public abstract List<ItemAction> ItemActions { get; }
    public abstract Weapon EquippedWeapon { get; set; }
    public abstract CharacterType CharacterType { get; }
    public abstract AttackModifier AttackModifier { get; }
    public abstract DamageType DamageType { get; }
    public abstract StatusEffect StatusEffect { get; set; }
    public bool HasWeaponEquipped { get; set; }
    public int CurrentHP { get; set; }

    public Character()
    {
        CurrentHP = MaxHP;
    }

    public void ExecuteAttackAction(Game game, Party attackingParty, List<Character> targetCharacters)
    {
        if (attackingParty.IsHuman)
        {
            _menu.GetPlayerAttackChoice(this).ExecuteAttack(game, attackingParty, targetCharacters, this);
            Console.WriteLine();
        }
        else
        {
            if (targetCharacters.Count > 0)
            {
                _menu.GenerateRandomAttack(this).ExecuteAttack(game, attackingParty, targetCharacters, this);
                Console.WriteLine();
            }
        }
    }

    public void ExecuteItemAction(Party currentParty, Character character)
    {
        if (currentParty.IsHuman)
        {
            _menu.GetPlayerItemChoice(this, currentParty).ExecuteItem(this, currentParty);
        }
    }

    public void ExecuteWeaponEquipAction(EquipAction equipAction, Party currentParty)
    {
        equipAction.EquipWeapon(this, currentParty, _menu.GetPlayerWeaponChoice(this, currentParty), true);
    }

    public void TakeDamage(int damage, AttackAction attack)
    {
        if (AttackModifier == AttackModifier.ObjectSight && attack.DamageType == DamageType.Decoding)
        {
            if (damage >= 2)
            {
                CurrentHP -= damage - 2;
            }
            else if (damage == 1)
            {
                CurrentHP -= damage - 1;
            }
            
            Console.WriteLine($"{Name}'s OBJECT SIGHT reduced the damage by 2!");
        }
        else if (AttackModifier == AttackModifier.StoneArmor)
        {
            CurrentHP -= damage - 1;
            Console.WriteLine($"{Name}'s STONE ARMOR reduced the damage by 1!");
        }
        else
        {
            CurrentHP -= damage;
        }

        if (attack.DamageType == DamageType.Diseased && StatusEffect != StatusEffect.Diseased)
        {
            int chanceToApplyDisease = _random.Next(2);

            if (chanceToApplyDisease == 1)
            {
                StatusEffect = StatusEffect.Diseased;
                ConsoleHelper.WriteLine($"\n{Name} is now diseased! {Name} will lose 1 HP each turn. Disease can be cured with a Health Potion.", ConsoleColor.DarkYellow);
            }
        }
    }

    public void MoveEquippedWeaponToHeroInventory(HeroParty heroParty)
    {
        if (HasWeaponEquipped)
        {
            heroParty.Weapons.Add(EquippedWeapon);
            ConsoleHelper.WriteLine($"\n{Name} dropped {EquippedWeapon.ToString().ToUpper()}. It has been added to {heroParty.Name} inventory!", ConsoleColor.Green);
        }
    }

    public void ApplyApplicableStatusEffects(Character character)
    {
        if (StatusEffect == StatusEffect.Diseased)
        {
            CurrentHP -= 1;
            ConsoleHelper.WriteLine($"{character.Name} lost 1 HP from disease.\n", ConsoleColor.DarkYellow);
        }
    }
}
