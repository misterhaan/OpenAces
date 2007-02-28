using System;
using System.Drawing;  // Size
using System.Runtime.InteropServices;  // DllImport

namespace au.application.GameDeck {
  public class CardPainter : IDisposable {
    #region Constants
    private const int HILITE_MASK = 0;
    private const short DECKX = 67;
    private const short DECKO = 68;
    #endregion  // Constants

    #region Data Members
    private Size _cardSize;
    #endregion  // Data Members

    #region Constructors
    /// <summary>
    /// Initialize playing card drawing library
    /// </summary>
    public CardPainter() {
      int width = 0;
      int height = 0;
      if(!cdtInit(ref width, ref height))
        throw new Exception(Properties.Resources.InitExceptionMessage);
      _cardSize = new Size(width, height);
    }
    #endregion  // Constructors

    #region Properties
    /// <summary>
    /// Gets the size of card images.
    /// </summary>
    public Size CardSize {
      get {return _cardSize;}
    }
    #endregion  // Properties

    /// <summary>
    /// Draws the image of a playing card on the specified graphics object.
    /// </summary>
    /// <param name="g">Graphics object the card should be drawn on.</param>
    /// <param name="x">Position of the left side of the card image.</param>
    /// <param name="y">Position of the top of the card image.</param>
    /// <param name="card">Which card to draw.</param>
    /// <param name="color">Background color of the card.</param>
    /// <returns>True if successful.</returns>
    public bool Draw(Graphics g, short x, short y, Card card, Color color) {
      IntPtr hdc = g.GetHdc();
      bool success = cdtDraw(hdc, x, y, CardValue(card), (short)card.Mode, card.Mode == Mode.Hilite ? HILITE_MASK : ColorValue(color));
      g.ReleaseHdc(hdc);
      return success;
    }

    /// <summary>
    /// Draws the rotated image of a playing card on the specified graphics object.
    /// </summary>
    /// <param name="g">Graphics object the card should be drawn on.</param>
    /// <param name="x">Position of the left side of the card image.</param>
    /// <param name="y">Position of the top of the card image.</param>
    /// <param name="card">Which card to draw.</param>
    /// <param name="color">Background color of the card.</param>
    /// <param name="rotation">Which direction the card should be rotated.</param>
    /// <returns>True if successful.</returns>
    public bool Draw(Graphics g, short x, short y, Card card, Color color, Rotation rotation) {
      if(rotation == Rotation.None)
        return Draw(g, x, y, card, color);
      Bitmap tempImage = new Bitmap(_cardSize.Width, _cardSize.Height);
      Graphics tempGraphics = Graphics.FromImage(tempImage);
      IntPtr hdc = tempGraphics.GetHdc();
      bool success = cdtDraw(hdc, x, y, CardValue(card), (short)card.Mode, card.Mode == Mode.Hilite ? HILITE_MASK : ColorValue(color));
      tempGraphics.ReleaseHdc(hdc);
      if(!success)
        return false;
      Point[] rotatePoints;
      switch(rotation) {
        case Rotation.Left:
          rotatePoints = new Point[] {
            new Point(x + _cardSize.Height, y),
            new Point(x + _cardSize.Height, y + _cardSize.Width),
            new Point(x, y)
          };
          break;
        case Rotation.Right:
          rotatePoints = new Point[] {
            new Point(x, y + _cardSize.Width),
            new Point(x, y),
            new Point(x + _cardSize.Height, y + _cardSize.Width)
          };
          break;
        case Rotation.Flip:
          rotatePoints = new Point[] {
            new Point(x + _cardSize.Width, y + _cardSize.Height),
            new Point(x, y + _cardSize.Height),
            new Point(x + _cardSize.Width, y)
          };
          break;
        default:
          rotatePoints = new Point[] {
            new Point(x, y),
            new Point(x + _cardSize.Width, y),
            new Point(x, y + _cardSize.Height)
          };
          break;
      }
      g.DrawImage(tempImage, rotatePoints);
      return true;
    }

    /// <summary>
    /// Draws the scaled image of a playing card on the specified graphics object.
    /// </summary>
    /// <param name="g">Graphics object the card should be drawn on.</param>
    /// <param name="x">Position of the left side of the card image.</param>
    /// <param name="y">Position of the top of the card image.</param>
    /// <param name="width">Desired width of card.</param>
    /// <param name="height">Desired height of card.</param>
    /// <param name="card">Which card to draw.</param>
    /// <param name="color">Background color of the card.</param>
    /// <returns>True if successful.</returns>
    public bool Draw(Graphics g, short x, short y, short width, short height, Card card, Color color) {
      IntPtr hdc = g.GetHdc();
      bool success = cdtDrawExt(hdc, x, y, width, height, CardValue(card), (short)card.Mode, card.Mode == Mode.Hilite ? HILITE_MASK : ColorValue(color));
      g.ReleaseHdc(hdc);
      return success;
    }

    /// <summary>
    /// Finds the value of a card for cdtDraw.
    /// </summary>
    /// <param name="card">Card to find the value of.</param>
    /// <returns>Value of card.</returns>
    private short CardValue(Card card) {
      switch(card.Mode) {
        case Mode.FaceUp:
        case Mode.Hilite:
          return (short)((short)card.Suit | (short)((short)card.Rank << 2));
        case Mode.FaceDown:
          return (short)card.Back;
        case Mode.Ghost:
        case Mode.Remove:
          return 0;  // no value for Ghost or remove mode
        case Mode.DeckO:
          return DECKO;
        case Mode.DeckX:
        default:
          return DECKX;
      }
    }

    /// <summary>
    /// Converts a Color object into 0xBBGGRR formatted int for cdtDraw
    /// </summary>
    /// <param name="color">Color object to convert</param>
    /// <returns></returns>
    private int ColorValue(Color color) {
      return color.B << 16 | color.G << 8 | color.R;
    }

    #region cards.dll interop
    [DllImport("cards.dll")]
    private static extern bool cdtInit(ref int width, ref int height);

    [DllImport("cards.dll")]
    private static extern void cdtTerm();

    [DllImport("cards.dll")]
    private static extern bool cdtDraw(IntPtr hdc, short x, short y, short card, short mode, int color);

    [DllImport("cards.dll")]
    private static extern bool cdtDrawExt(IntPtr hdc, short x, short y, short dx, short dy, short card, short mode, int color);
    #endregion  // cards.dll interop

    #region IDisposable Members
    /// <summary>
    /// Cleans up resources.
    /// </summary>
    public void Dispose() {
      cdtTerm();
    }
    #endregion  // IDisposable Members
  }
}
