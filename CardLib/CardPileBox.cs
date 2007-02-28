using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace au.application.GameDeck {
  public partial class CardPileBox : UserControl {
    private Point _offsetFaceDown;
    private Point _offsetFaceUp;

    public CardPileBox() {
      InitializeComponent();
      _offsetFaceDown = new Point(0, 0);
      _offsetFaceUp = new Point(0, 0);
    }

    public Point OffsetFaceDown {
      get { return _offsetFaceDown; }
      set { _offsetFaceDown = value; }
    }

    public Point OffsetFaceUp {
      get { return _offsetFaceUp; }
      set { _offsetFaceUp = value; }
    }
  }
}
