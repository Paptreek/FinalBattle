using FinalBattle.EquipActions;

public class Game
{
    public HeroParty HeroParty { get; } = new();
    public MonsterParty MonsterParty { get; } = new();
    public Menu Menu { get; } = new();
    public Character? CurrentCharacter { get; set; }
    public EquipAction EquipAction { get; } = new();
    private readonly GameStatus _gameStatus = new();
    public int Round { get; set; }

    public void CreateInitialParties()
    {
        HeroParty.CreateHeroParty(EquipAction);
        MonsterParty.CreateFirstMonsterParty(EquipAction);
    }

    public bool SetBothPartiesHuman()
    {
        HeroParty.IsHuman = true;
        MonsterParty.IsHuman = true;

        return HeroParty.IsHuman && MonsterParty.IsHuman;
    }

    public void RunBattle(string battleName)
    {
        Round++;

        foreach (Character character in HeroParty.PartyMembers)
        {
            CurrentCharacter = character;

            if (MonsterParty.PartyMembers.Count > 0)
            {
                _gameStatus.PrintTurnInformation(battleName, this);
                Menu.GetPlayerActionChoice(this, HeroParty, MonsterParty.PartyMembers, character);
                character.ApplyApplicableStatusEffects(character);
                _gameStatus.ClearConsoleBetweenRounds();
            }

        }

        foreach (Character character in MonsterParty.PartyMembers)
        {
            CurrentCharacter = character;
            _gameStatus.PrintTurnInformation(battleName, this);
            Menu.GetPlayerActionChoice(this, MonsterParty, HeroParty.PartyMembers, character);
            _gameStatus.ClearConsoleBetweenRounds();
        }
    }
}
