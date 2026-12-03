namespace Repository.Enums.Types;

[Obsolete("Transitional enum matching seeded Category IDs (1..25) until BusinessLogic and Application migrate to dynamic Category IDs.")]
public enum CategoryType : ulong
{
    Strategy = 1,
    CrimeAndMistery = 2,
    Family = 3,
    Children = 4,
    TwoPlayers = 5,
    TravelSized = 6,
    Party = 7,
    Cooperative = 8,
    TTRPG = 9,
    BoardGame = 10,
    TradingCardGame = 11,
    Wargame = 12,
    Puzzle = 13,
    Accessory = 14,
    PaintingSupplies = 15,
    Miniatures = 16,
    Terrain = 17,
    Fantasy = 18,
    SciFi = 19,
    Horror = 20,
    Mystery = 21,
    Romance = 22,
    Adventure = 23,
    Historical = 24,
    Other = 25
}
