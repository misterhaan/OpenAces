using System;

namespace au.application.GameDeck {
  public class Card {
    #region Data Members
    private Suit _suit;
    private Rank _rank;
    private Back _back;
    private Mode _mode;
    #endregion  // Data Members

    #region Constructors
    /// <summary>
    /// Create a new card with default settings.
    /// </summary>
    public Card() {
      _mode = Mode.DeckX;
    }

    /// <summary>
    /// Create a new face-up card with the specified suit and rank.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    public Card(Suit suit, Rank rank) {
      _mode = Mode.FaceUp;
      _suit = suit;
      _rank = rank;
    }

    /// <summary>
    /// Create a new face-down card with the specified back.
    /// </summary>
    /// <param name="back">Card back design.</param>
    public Card(Back back) {
      _mode = Mode.FaceDown;
      _back = back;
    }

    /// <summary>
    /// Create a new face-up card with the specified suit, rank, and back.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    public Card(Suit suit, Rank rank, Back back) {
      _mode = Mode.FaceDown;
      _back = back;
      _suit = suit;
      _rank = rank;
    }

    /// <summary>
    /// Create a new card with the specified suit, rank, back, and mode.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    /// <param name="mode">Mode of the card.</param>
    public Card(Suit suit, Rank rank, Back back, Mode mode) {
      _mode = mode;
      _back = back;
      _suit = suit;
      _rank = rank;
    }
    #endregion  // Constructor

    #region Properties
    /// <summary>
    /// Gets or sets the suit of the card.
    /// </summary>
    public Suit Suit {
      get { return _suit; }
      set { _suit = value; }
    }

    /// <summary>
    /// Gets or sets the rank of the card.
    /// </summary>
    public Rank Rank {
      get { return _rank; }
      set { _rank = value; }
    }

    /// <summary>
    /// Gets or sets the back design of the card.
    /// </summary>
    public Back Back {
      get { return _back; }
      set { _back = value; }
    }

    /// <summary>
    /// Gets or sets the mode of the card.
    /// </summary>
    public Mode Mode {
      get { return _mode; }
      set { _mode = value; }
    }
    #endregion  // Properties
  }
}
