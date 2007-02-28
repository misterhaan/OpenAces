using System;

namespace au.application.GameDeck {
  public enum Rotation {
    None = 0,
    Left = 1,
    Right = 2,
    Flip = 3
  }

  public enum Suit : short {
    Clubs = 0,
    Diamonds = 1,
    Hearts = 2,
    Spades = 3
  }

  public enum Rank : short {
    Ace = 0,
    Two = 1,
    Three = 2,
    Four = 3,
    Five = 4,
    Six = 5,
    Seven = 6,
    Eight = 7,
    Nine = 8,
    Ten = 9,
    Jack = 10,
    Queen = 11,
    King = 12
  }

  public enum Back : short {
    None = 0,
    Sky = 54,
    Mineral = 55,
    Fish = 56,
    Frog = 57,
    Moonflower = 58,
    Island = 59,
    Squares = 60,
    Magenta = 61,
    Dunes = 62,
    Space = 63,
    Lines = 64,
    Cars = 65
  }

  public enum Mode : short {
    FaceUp = 0,
    FaceDown = 1,
    Hilite = 2,
    Ghost = 3,
    Remove = 4,
    InvisibleGhost = 5,
    DeckX = 6,
    DeckO = 7
  }
}