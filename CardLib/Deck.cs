using System;
using System.Collections.Generic;

namespace au.application.GameDeck {
  public class Deck {
    #region Data Members
    private List<Card> _cards;
    private Back _back;
    private Random _rnd;
    #endregion  // Data Members

    #region Constructors
    /// <summary>
    /// Initialize a new 52-card deck, in a default order.
    /// </summary>
    public Deck(Back back) {
      _rnd = new Random((int)DateTime.Now.Ticks);
      _back = back;
      Reset();
    }
    #endregion  // Constructors

    #region Properties
    /// <summary>
    /// Gets the number of cards currently in the deck.
    /// </summary>
    public int Count {
      get { return _cards.Count; }
    }
    #endregion  // Properties

    #region Methods
    /// <summary>
    /// Reset the deck to the default order.
    /// </summary>
    public void Reset() {
      _cards = new List<Card>();
      for(Suit s = Suit.Clubs; s <= Suit.Spades; s++)
        for(Rank r = Rank.Ace; r <= Rank.King; r++)
          _cards.Add(new Card(s, r, _back, Mode.FaceDown));
    }

    /// <summary>
    /// Simulate an actual shuffling multiple times.
    /// </summary>
    /// <param name="times">Number of times to shuffle.</param>
    public void Shuffle(int times) {
      for(int time = 0; time < times; time++)
        Shuffle();
    }

    /// <summary>
    /// Simulate an actual shuffling once.
    /// </summary>
    public void Shuffle() {
      int count = _cards.Count;
      if(count < 2)
        return;
      int cut;
      if(count >= 6) {
        int mid = count / 2;
        int low = mid - 2;
        int high = mid + 3;  // high is exclusive, so add an extra
        cut = _rnd.Next(low, high);
      } else
        cut = count / 2;
      List<Card> left = new List<Card>();
      for(int i = 0; i < cut; i++) {
        left.Add(_cards[0]);
        _cards.RemoveAt(0);
      }
      List<Card> right = _cards;
      _cards = new List<Card>();
      for(int i = 0; i < count; i++) {
        if(_rnd.Next(0, 2) == 0 && left.Count > 0) {
          _cards.Add(left[0]);
          left.RemoveAt(0);
        } else {
          _cards.Add(right[0]);
          right.RemoveAt(0);
        }
      }
    }

    /// <summary>
    /// Removes and returns the card from the top of the deck.
    /// </summary>
    /// <returns>The card from the top of the deck.</returns>
    public Card Deal() {
      if(_cards.Count < 1)
        return null;
      Card card = _cards[0];
      _cards.RemoveAt(0);
      return card;
    }

    /// <summary>
    /// Removes and returns the card from the top of the deck, changing its mode.
    /// </summary>
    /// <param name="mode">The mode the card should be in once it's dealt from the deck.</param>
    /// <returns>The card from the top of the deck.</returns>
    public Card Deal(Mode mode) {
      Card card = Deal();
      card.Mode = mode;
      return card;
    }

    /// <summary>
    /// Adds a card to the bottom of the deck.
    /// </summary>
    /// <param name="card">Card to add back to the deck.</param>
    public void Add(Card card) {
      _cards.Add(card);
    }
    #endregion  // Methods
  }
}
