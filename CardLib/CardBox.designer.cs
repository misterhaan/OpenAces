namespace au.application.GameDeck {
  partial class CardBox {
    /// <summary> 
    /// Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary> 
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing) {
      if(disposing && (components != null)) {
        components.Dispose();
      }
      if(_ownPainter && _painter != null)
        _painter.Dispose();
      base.Dispose(disposing);
    }

    #region Component Designer generated code

    /// <summary> 
    /// Required method for Designer support - do not modify 
    /// the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent() {
      this.SuspendLayout();
      // 
      // CardBox
      // 
      this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
      this.MaximumSize = new System.Drawing.Size(71, 96);
      this.MinimumSize = new System.Drawing.Size(71, 96);
      this.Name = "CardBox";
      this.Size = new System.Drawing.Size(71, 96);
      this.Paint += new System.Windows.Forms.PaintEventHandler(this.CardBox_Paint);
      this.ResumeLayout(false);

    }

    #endregion
  }
}
