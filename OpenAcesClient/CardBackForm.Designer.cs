namespace au.application.GameDeck {
  partial class CardBackForm {
    /// <summary>
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if(_ownPainter && _painter != null)
        _painter.Dispose();
      if(disposing && (components != null)) {
        components.Dispose();
      }
      base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    /// Required method for Designer support - do not modify
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this._crdCars = new au.application.GameDeck.CardBox();
      this._crdLines = new au.application.GameDeck.CardBox();
      this._crdSpace = new au.application.GameDeck.CardBox();
      this._crdDunes = new au.application.GameDeck.CardBox();
      this._crdMagenta = new au.application.GameDeck.CardBox();
      this._crdSquares = new au.application.GameDeck.CardBox();
      this._crdIsland = new au.application.GameDeck.CardBox();
      this._crdMoonflower = new au.application.GameDeck.CardBox();
      this._crdFrog = new au.application.GameDeck.CardBox();
      this._crdFish = new au.application.GameDeck.CardBox();
      this._crdMineral = new au.application.GameDeck.CardBox();
      this._crdSky = new au.application.GameDeck.CardBox();
      this.SuspendLayout();
      // 
      // _crdCars
      // 
      this._crdCars.Back = au.application.GameDeck.Back.Cars;
      this._crdCars.BackColor = System.Drawing.SystemColors.Control;
      this._crdCars.Location = new System.Drawing.Point(243, 216);
      this._crdCars.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdCars.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdCars.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdCars.Name = "_crdCars";
      this._crdCars.Rank = au.application.GameDeck.Rank.Ace;
      this._crdCars.Rotation = au.application.GameDeck.Rotation.None;
      this._crdCars.Size = new System.Drawing.Size(71, 96);
      this._crdCars.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdCars.TabIndex = 12;
      // 
      // _crdLines
      // 
      this._crdLines.Back = au.application.GameDeck.Back.Lines;
      this._crdLines.BackColor = System.Drawing.SystemColors.Control;
      this._crdLines.Location = new System.Drawing.Point(166, 216);
      this._crdLines.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdLines.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdLines.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdLines.Name = "_crdLines";
      this._crdLines.Rank = au.application.GameDeck.Rank.Ace;
      this._crdLines.Rotation = au.application.GameDeck.Rotation.None;
      this._crdLines.Size = new System.Drawing.Size(71, 96);
      this._crdLines.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdLines.TabIndex = 11;
      // 
      // _crdSpace
      // 
      this._crdSpace.Back = au.application.GameDeck.Back.Space;
      this._crdSpace.BackColor = System.Drawing.SystemColors.Control;
      this._crdSpace.Location = new System.Drawing.Point(89, 216);
      this._crdSpace.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdSpace.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdSpace.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdSpace.Name = "_crdSpace";
      this._crdSpace.Rank = au.application.GameDeck.Rank.Ace;
      this._crdSpace.Rotation = au.application.GameDeck.Rotation.None;
      this._crdSpace.Size = new System.Drawing.Size(71, 96);
      this._crdSpace.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdSpace.TabIndex = 10;
      // 
      // _crdDunes
      // 
      this._crdDunes.Back = au.application.GameDeck.Back.Dunes;
      this._crdDunes.BackColor = System.Drawing.SystemColors.Control;
      this._crdDunes.Location = new System.Drawing.Point(12, 216);
      this._crdDunes.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdDunes.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdDunes.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdDunes.Name = "_crdDunes";
      this._crdDunes.Rank = au.application.GameDeck.Rank.Ace;
      this._crdDunes.Rotation = au.application.GameDeck.Rotation.None;
      this._crdDunes.Size = new System.Drawing.Size(71, 96);
      this._crdDunes.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdDunes.TabIndex = 9;
      // 
      // _crdMagenta
      // 
      this._crdMagenta.Back = au.application.GameDeck.Back.Magenta;
      this._crdMagenta.BackColor = System.Drawing.SystemColors.Control;
      this._crdMagenta.Location = new System.Drawing.Point(243, 114);
      this._crdMagenta.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdMagenta.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdMagenta.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdMagenta.Name = "_crdMagenta";
      this._crdMagenta.Rank = au.application.GameDeck.Rank.Ace;
      this._crdMagenta.Rotation = au.application.GameDeck.Rotation.None;
      this._crdMagenta.Size = new System.Drawing.Size(71, 96);
      this._crdMagenta.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdMagenta.TabIndex = 8;
      // 
      // _crdSquares
      // 
      this._crdSquares.Back = au.application.GameDeck.Back.Squares;
      this._crdSquares.BackColor = System.Drawing.SystemColors.Control;
      this._crdSquares.Location = new System.Drawing.Point(166, 114);
      this._crdSquares.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdSquares.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdSquares.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdSquares.Name = "_crdSquares";
      this._crdSquares.Rank = au.application.GameDeck.Rank.Ace;
      this._crdSquares.Rotation = au.application.GameDeck.Rotation.None;
      this._crdSquares.Size = new System.Drawing.Size(71, 96);
      this._crdSquares.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdSquares.TabIndex = 7;
      // 
      // _crdIsland
      // 
      this._crdIsland.Back = au.application.GameDeck.Back.Island;
      this._crdIsland.BackColor = System.Drawing.SystemColors.Control;
      this._crdIsland.Location = new System.Drawing.Point(89, 114);
      this._crdIsland.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdIsland.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdIsland.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdIsland.Name = "_crdIsland";
      this._crdIsland.Rank = au.application.GameDeck.Rank.Ace;
      this._crdIsland.Rotation = au.application.GameDeck.Rotation.None;
      this._crdIsland.Size = new System.Drawing.Size(71, 96);
      this._crdIsland.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdIsland.TabIndex = 6;
      // 
      // _crdMoonflower
      // 
      this._crdMoonflower.Back = au.application.GameDeck.Back.Moonflower;
      this._crdMoonflower.BackColor = System.Drawing.SystemColors.Control;
      this._crdMoonflower.Location = new System.Drawing.Point(12, 114);
      this._crdMoonflower.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdMoonflower.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdMoonflower.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdMoonflower.Name = "_crdMoonflower";
      this._crdMoonflower.Rank = au.application.GameDeck.Rank.Ace;
      this._crdMoonflower.Rotation = au.application.GameDeck.Rotation.None;
      this._crdMoonflower.Size = new System.Drawing.Size(71, 96);
      this._crdMoonflower.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdMoonflower.TabIndex = 5;
      // 
      // _crdFrog
      // 
      this._crdFrog.Back = au.application.GameDeck.Back.Frog;
      this._crdFrog.BackColor = System.Drawing.SystemColors.Control;
      this._crdFrog.Location = new System.Drawing.Point(243, 12);
      this._crdFrog.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdFrog.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdFrog.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdFrog.Name = "_crdFrog";
      this._crdFrog.Rank = au.application.GameDeck.Rank.Ace;
      this._crdFrog.Rotation = au.application.GameDeck.Rotation.None;
      this._crdFrog.Size = new System.Drawing.Size(71, 96);
      this._crdFrog.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdFrog.TabIndex = 4;
      // 
      // _crdFish
      // 
      this._crdFish.Back = au.application.GameDeck.Back.Fish;
      this._crdFish.BackColor = System.Drawing.SystemColors.Control;
      this._crdFish.Location = new System.Drawing.Point(166, 12);
      this._crdFish.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdFish.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdFish.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdFish.Name = "_crdFish";
      this._crdFish.Rank = au.application.GameDeck.Rank.Ace;
      this._crdFish.Rotation = au.application.GameDeck.Rotation.None;
      this._crdFish.Size = new System.Drawing.Size(71, 96);
      this._crdFish.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdFish.TabIndex = 3;
      // 
      // _crdMineral
      // 
      this._crdMineral.Back = au.application.GameDeck.Back.Mineral;
      this._crdMineral.BackColor = System.Drawing.SystemColors.Control;
      this._crdMineral.Location = new System.Drawing.Point(89, 12);
      this._crdMineral.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdMineral.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdMineral.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdMineral.Name = "_crdMineral";
      this._crdMineral.Rank = au.application.GameDeck.Rank.Ace;
      this._crdMineral.Rotation = au.application.GameDeck.Rotation.None;
      this._crdMineral.Size = new System.Drawing.Size(71, 96);
      this._crdMineral.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdMineral.TabIndex = 2;
      // 
      // _crdSky
      // 
      this._crdSky.Back = au.application.GameDeck.Back.Sky;
      this._crdSky.BackColor = System.Drawing.SystemColors.Control;
      this._crdSky.Location = new System.Drawing.Point(12, 12);
      this._crdSky.MaximumSize = new System.Drawing.Size(71, 96);
      this._crdSky.MinimumSize = new System.Drawing.Size(71, 96);
      this._crdSky.Mode = au.application.GameDeck.Mode.FaceDown;
      this._crdSky.Name = "_crdSky";
      this._crdSky.Rank = au.application.GameDeck.Rank.Ace;
      this._crdSky.Rotation = au.application.GameDeck.Rotation.None;
      this._crdSky.Size = new System.Drawing.Size(71, 96);
      this._crdSky.Suit = au.application.GameDeck.Suit.Clubs;
      this._crdSky.TabIndex = 1;
      // 
      // CardBackForm
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.ClientSize = new System.Drawing.Size(326, 324);
      this.Controls.Add(this._crdCars);
      this.Controls.Add(this._crdLines);
      this.Controls.Add(this._crdSpace);
      this.Controls.Add(this._crdDunes);
      this.Controls.Add(this._crdMagenta);
      this.Controls.Add(this._crdSquares);
      this.Controls.Add(this._crdIsland);
      this.Controls.Add(this._crdMoonflower);
      this.Controls.Add(this._crdFrog);
      this.Controls.Add(this._crdFish);
      this.Controls.Add(this._crdMineral);
      this.Controls.Add(this._crdSky);
      this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
      this.MaximizeBox = false;
      this.MinimizeBox = false;
      this.Name = "CardBackForm";
      this.Text = "Select a Card Back";
      this.ResumeLayout(false);

    }

    #endregion

    private CardBox _crdSky;
    private CardBox _crdMineral;
    private CardBox _crdFish;
    private CardBox _crdFrog;
    private CardBox _crdMoonflower;
    private CardBox _crdIsland;
    private CardBox _crdSquares;
    private CardBox _crdMagenta;
    private CardBox _crdDunes;
    private CardBox _crdSpace;
    private CardBox _crdLines;
    private CardBox _crdCars;

  }
}