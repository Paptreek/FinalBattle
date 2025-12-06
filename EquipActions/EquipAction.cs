using FinalBattle.AttackActions;

namespace FinalBattle.EquipActions
{
    public class EquipAction
    {
        public void EquipWeapon(Character character, Party currentParty, Weapon weapon, bool printsMessage)
        {
            if (character.HasWeaponEquipped)
            {
                currentParty.Weapons.Add(character.EquippedWeapon);
                character.AttackActions.Remove(character.AttackActions[1]);
            }

            character.HasWeaponEquipped = true;

            if (printsMessage)
            {
                Console.WriteLine($"\n{character.Name} equipped {weapon.ToString().ToUpper()}!\n");
            }

            character.EquippedWeapon = weapon;

            if (weapon == Weapon.Dagger)
                character.AttackActions.Add(new Stab());
            if (weapon == Weapon.Sword)
                character.AttackActions.Add(new Slash());
            if (weapon == Weapon.VinsBow)
                character.AttackActions.Add(new QuickShot());

            currentParty.Weapons.Remove(weapon);
        }
    }
}
