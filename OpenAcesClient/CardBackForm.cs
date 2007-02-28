using System;
using System.Windows.Forms;

namespace au.application.GameDeck {
  public partial class CardBackForm : Form {
    #region Data Members
    private CardPainter _painter;
    private bool _ownPainter = false;
    private Back _back = Back.Mineral;
    #endregion  // Data Members

    #region Constructors
    /// <summary>
    /// Creates a new card back selection window.
    /// </summary>
    /// <param name="currentBack">The card back currently in use, in case the window is closed.</param>
    /// <param name="painter">CardPainter object for drawing card backs.</param>
    public CardBackForm(Back currentBack, CardPainter painter) {
      InitializeComponent();
      _painter = painter;
      _ownPainter = false;
      _back = currentBack;
      SetPainters();
    }

    /// <summary>
    /// Creates a new card back selection window.
    /// </summary>
    /// <param name="currentBack">The card back currently in use, in case the window is closed.</param>
    public CardBackForm(Back currentBack) {
      InitializeComponent();
      _painter = new CardPainter();
      _ownPainter = true;
      _back = currentBack;
      SetPainters();
    }

    /// <summary>
    /// Creates a new card back selection window.
    /// </summary>
    /// <param name="painter">CardPainter object for drawing card backs.</param>
    public CardBackForm(CardPainter painter) {
      InitializeComponent();
      _painter = painter;
      _ownPainter = false;
      SetPainters();
    }

    /// <summary>
    /// Creates a new card back selection window.
    /// </summary>
    public CardBackForm() {
      InitializeComponent();
      _painter = new CardPainter();
      _ownPainter = true;
      SetPainters();
    }
    #endregion  // Constructors

    #region Properties
    /// <summary>
    /// Gets the selected card back design.
    /// </summary>
    public Back Back {
      get { return _back; }
    }
    #endregion  // Properties

    #region Private Methods
    /// <summary>
    /// Sets the CardPainter on all the card backs.
    /// </summary>
    private void SetPainters() {
      foreach(Control c in Controls)
        if(c is CardBox) {
          CardBox cb = (CardBox)c;
          cb.SetCardPainter(_painter);
        }
    }
    #endregion  // Private Methods

    #region Event Handlers
    /// <summary>
    /// When a card back is clicked, set it as the selected back and close the form.
    /// </summary>
    /// <param name="sender">Should be a CardBox control.</param>
    private void CardBack_Click(object sender, EventArgs e) {
      CardBox cb = sender as CardBox;
      if(cb != null) {
        _back = cb.Back;
        DialogResult = DialogResult.OK;
        Close();
      }
    }
    #endregion  // Event Handlers
  }
}