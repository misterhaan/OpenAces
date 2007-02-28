using System;
using System.Collections.Generic;  // Stack<>
using System.Windows.Forms;  // UserControl
using au.application.GameDeck;  // Deck

namespace au.cardgames.Demon {
  public partial class GameTable : UserControl {
    private const int DEMON_PILE_COUNT = 13;
    
    private Deck _deck = null;
    private Back _back = Back.Mineral;
    private Stack<Card> _demonPile;


    public GameTable() {
      InitializeComponent();
    }

    public Back CardBack {
      get { return _back; }
      set { _back = value; }
    }

    public void Deal() {
      if(_deck == null)
        _deck = new Deck(_back);
      _deck.Shuffle(7);
      
      _demonPile = new Stack<Card>();
      for(int i = 0; i < DEMON_PILE_COUNT; i++)
        _demonPile.Push(_deck.Deal(Mode.FaceDown));

    }
  }
}