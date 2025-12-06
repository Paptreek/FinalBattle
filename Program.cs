Game game = new();

game.Menu.CreateGame(game);

// first battle

while (game.HeroParty.HasMembers()
    && game.MonsterParty.HasMembers())
{
    game.RunBattle("Battle 1");
}

// second battle

if (game.HeroParty.HasMembers())
{
    game.MonsterParty.MoveInventoryToHeroParty(game.HeroParty);
    Console.WriteLine();
    GameStatus.PrintBattleVictoryMessage("first");

    game.Round = 0;

    game.MonsterParty.CreateSecondMonsterParty(game);

    while (game.HeroParty.HasMembers()
    && game.MonsterParty.HasMembers())
    {
        game.RunBattle("Battle 2");
    }
}
else
{
    GameStatus.PrintGameLossMessage();
}

// third battle

if (game.HeroParty.HasMembers())
{
    game.MonsterParty.MoveInventoryToHeroParty(game.HeroParty);
    Console.WriteLine();
    GameStatus.PrintBattleVictoryMessage("second");

    game.Round = 0;

    game.MonsterParty.CreateThirdMonsterParty(game);

    while (game.HeroParty.HasMembers()
    && game.MonsterParty.HasMembers())
    {
        game.RunBattle("Battle 3");
    }
}
else
{
    GameStatus.PrintGameLossMessage();
}

// final battle

if (game.HeroParty.HasMembers())
{
    game.MonsterParty.MoveInventoryToHeroParty(game.HeroParty);
    Console.WriteLine();
    GameStatus.PrintBattleVictoryMessage("third");

    game.Round = 0;

    game.MonsterParty.CreateFinalMonsterParty(game);

    while (game.HeroParty.HasMembers()
    && game.MonsterParty.HasMembers())
    {
        game.RunBattle("Boss Battle");
    }
}
else
{
    GameStatus.PrintGameLossMessage();
}

if (game.HeroParty.HasMembers())
{
    Console.Write($"The heroes win! The Uncoded One has been defeated!");
    Console.ReadKey(true);
}
else
{
    GameStatus.PrintGameLossMessage();
}