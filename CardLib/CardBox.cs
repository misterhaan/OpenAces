using System;
using System.ComponentModel;  // Browsable, Description, Category
using System.Drawing;  // ToolboxBitmap
using System.Windows.Forms;  // UserControl

namespace au.application.GameDeck {
  [ToolboxBitmap(typeof(CardBox), "Properties.Resources.Card.png")]
  public partial class CardBox : UserControl {
    #region Data Members
    private CardPainter _painter = null;
    private bool _ownPainter = false;
    private Card _card;
    private Rotation _rotation = Rotation.None;
    #endregion  // Data Members

    #region Constructors
    /// <summary>
    /// Creates a default card image.
    /// </summary>
    public CardBox() {
      InitializeComponent();
      _card = new Card();
    }

    /// <summary>
    /// Creates a card image from the given card.
    /// </summary>
    /// <param name="card">Card to display.</param>
    public CardBox(Card card) {
      InitializeComponent();
      _card = card;
    }

    /// <summary>
    /// Creates a card image of the given suit and rank.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    public CardBox(Suit suit, Rank rank) {
      InitializeComponent();
      _card = new Card(suit, rank);
    }

    /// <summary>
    /// Creates a card image of the given card back.
    /// </summary>
    /// <param name="back">Card back design.</param>
    public CardBox(Back back) {
      InitializeComponent();
      _card = new Card(back);
    }

    /// <summary>
    /// Creates a card image of the given suit and rank with the given card back.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    public CardBox(Suit suit, Rank rank, Back back) {
      InitializeComponent();
      _card = new Card(suit, rank, back);
    }

    /// <summary>
    /// Creates a card image of the given suit and rank with the given card back in the given mode.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    /// <param name="mode">Mode of the card.</param>
    public CardBox(Suit suit, Rank rank, Back back, Mode mode) {
      InitializeComponent();
      _card = new Card(suit, rank, back, mode);
    }

    /// <summary>
    /// Creates a default card image.
    /// </summary>
    /// <param name="painter">CardPainter object to use for drawing the card.</param>
    public CardBox(CardPainter painter) : this() { SetCardPainter(painter); }
    /// <summary>
    /// Creates a card image of the given card back.
    /// </summary>
    /// <param name="back">Card back design.</param>
    /// <param name="painter">CardPainter object to use for drawing the card.</param>
    public CardBox(Back back, CardPainter painter) : this(back) { SetCardPainter(painter); }
    /// <summary>
    /// Creates a card image of the given suit and rank.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="painter">CardPainter object to use for drawing the card.</param>
    public CardBox(Suit suit, Rank rank, CardPainter painter) : this(suit, rank) { SetCardPainter(painter); }
    /// <summary>
    /// Creates a card image of the given suit and rank with the given card back.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    /// <param name="painter">CardPainter object to use for drawing the card.</param>
    public CardBox(Suit suit, Rank rank, Back back, CardPainter painter) : this(suit , rank, back) { SetCardPainter(painter); }
    /// <summary>
    /// Creates a card image of the given suit and rank with the given card back in the given mode.
    /// </summary>
    /// <param name="suit">Suit of the card.</param>
    /// <param name="rank">Rank of the card.</param>
    /// <param name="back">Card back design.</param>
    /// <param name="mode">Mode of the card.</param>
    /// <param name="painter">CardPainter object to use for drawing the card.</param>
    public CardBox(Suit suit, Rank rank, Back back, Mode mode, CardPainter painter) : this(suit, rank, back, mode) { SetCardPainter(painter); }
    #endregion  // Constructor

    #region Properties
    /// <summary>
    /// The suit of the card.
    /// </summary>
    [Description("The suit of the card."), Category("Card")]
    public Suit Suit {
      get { return _card.Suit; }
      set { _card.Suit = value; }
    }

    /// <summary>
    /// The rank of the card.
    /// </summary>
    [Description("The rank of the card."), Category("Card")]
    public Rank Rank {
      get { return _card.Rank; }
      set { _card.Rank = value; }
    }

    /// <summary>
    /// The back design of the card.
    /// </summary>
    [Description("The back design of the card."), Category("Card")]
    public Back Back {
      get { return _card.Back; }
      set { _card.Back = value; }
    }

    /// <summary>
    /// The mode of the card.
    /// </summary>
    [Description("The mode of the card."), Category("Card")]
    public Mode Mode {
      get { return _card.Mode; }
      set { _card.Mode = value; }
    }

    /// <summary>
    /// The rotation of the card.
    /// </summary>
    [Description("The rotation of the card."), Category("Card")]
    public Rotation Rotation {
      get { return _rotation; }
      set {
        _rotation = value;
        if(_painter != null)
          SetSize();
      }
    }
    #endregion  // Properties

    #region Methods
    /// <summary>
    /// Sets the card painter object which will draw the card.
    /// </summary>
    /// <param name="painter">Card painter object to draw the card.</param>
    public void SetCardPainter(CardPainter painter) {
      if(_ownPainter && _painter != null)
        _painter.Dispose();
      _painter = painter;
      _ownPainter = false;
      SetSize();
    }
    #endregion  // Methods

    #region Private Methods
    /// <summary>
    /// Sets the size of the control to the size of a card image.
    /// </summary>
    private void SetSize() {
      MaximumSize = new Size(0, 0);
      MinimumSize = new Size(0, 0);
      if(_rotation == Rotation.Left || _rotation == Rotation.Right) {
        MaximumSize = new Size(_painter.CardSize.Height, _painter.CardSize.Width);
        MinimumSize = new Size(_painter.CardSize.Height, _painter.CardSize.Width);
        Size = new Size(_painter.CardSize.Height, _painter.CardSize.Width);
      } else {
        MaximumSize = new Size(_painter.CardSize.Width, _painter.CardSize.Height);
        MinimumSize = new Size(_painter.CardSize.Width, _painter.CardSize.Height);
        Size = new Size(_painter.CardSize.Width, _painter.CardSize.Height);
      }
    }
    #endregion  // Private Methods

    #region Event Handlers
    /// <summary>
    /// Draw the image of the card.
    /// </summary>
    private void CardBox_Paint(object sender, PaintEventArgs e) {
      if(_painter == null) {
        _painter = new CardPainter();
        _ownPainter = true;
      }
      _painter.Draw(e.Graphics, 0, 0, _card, BackColor, _rotation);
    }
    #endregion  // Event Handlers
  }
}
