namespace BooksAndIngestSimulator
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.orderBookGrid = new System.Windows.Forms.DataGridView();
            this.tradeBookGrid = new System.Windows.Forms.DataGridView();
            this.orderBookLabel = new System.Windows.Forms.Label();
            this.tradeBookLabel = new System.Windows.Forms.Label();
            this.orderBookIdFilterTextBox = new System.Windows.Forms.TextBox();
            this.orderBookSymbolFilterTextBox = new System.Windows.Forms.TextBox();
            this.tradeBookIdFilterTextBox = new System.Windows.Forms.TextBox();
            this.tradeBookSymbolFilterTextBox = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.orderBookGrid)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tradeBookGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // orderBookLabel
            // 
            this.orderBookLabel.Location = new System.Drawing.Point(20, 20);
            this.orderBookLabel.Size = new System.Drawing.Size(1160, 32);
            this.orderBookLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.orderBookLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.orderBookLabel.Text = "Order Book";
            this.orderBookLabel.BackColor = System.Drawing.Color.White;
            this.orderBookLabel.BringToFront();
            // 
            // tradeBookLabel
            // 
            this.tradeBookLabel.Location = new System.Drawing.Point(20, 370);
            this.tradeBookLabel.Size = new System.Drawing.Size(1160, 32);
            this.tradeBookLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.tradeBookLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.tradeBookLabel.Text = "Trade Book";
            this.tradeBookLabel.BackColor = System.Drawing.Color.White;
            this.tradeBookLabel.BringToFront();
            // 
            // orderBookGrid
            // 
            this.orderBookGrid.Location = new System.Drawing.Point(20, 100);
            this.orderBookGrid.Size = new System.Drawing.Size(1160, 250);
            this.orderBookGrid.TabIndex = 0;
            this.orderBookGrid.VirtualMode = true;
            this.orderBookGrid.ColumnHeadersVisible = true;
            this.orderBookGrid.Margin = new System.Windows.Forms.Padding(15);
            // 
            // tradeBookGrid
            // 
            this.tradeBookGrid.Location = new System.Drawing.Point(20, 450);
            this.tradeBookGrid.Size = new System.Drawing.Size(1160, 250);
            this.tradeBookGrid.TabIndex = 1;
            this.tradeBookGrid.VirtualMode = true;
            this.tradeBookGrid.ColumnHeadersVisible = true;
            this.tradeBookGrid.Margin = new System.Windows.Forms.Padding(15);
            // 
            // orderBookIdFilterTextBox
            // 
            this.orderBookIdFilterTextBox.Location = new System.Drawing.Point(20, 60);
            this.orderBookIdFilterTextBox.Size = new System.Drawing.Size(220, 32);
            this.orderBookIdFilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.orderBookIdFilterTextBox.PlaceholderText = "Order Table: Filter ID";
            // 
            // orderBookSymbolFilterTextBox
            // 
            this.orderBookSymbolFilterTextBox.Location = new System.Drawing.Point(250, 60);
            this.orderBookSymbolFilterTextBox.Size = new System.Drawing.Size(220, 32);
            this.orderBookSymbolFilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.orderBookSymbolFilterTextBox.PlaceholderText = "Order Table: Filter Symbol";
            // 
            // tradeBookIdFilterTextBox
            // 
            this.tradeBookIdFilterTextBox.Location = new System.Drawing.Point(20, 410);
            this.tradeBookIdFilterTextBox.Size = new System.Drawing.Size(220, 32);
            this.tradeBookIdFilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tradeBookIdFilterTextBox.PlaceholderText = "Trade Table: Filter ID";
            // 
            // tradeBookSymbolFilterTextBox
            // 
            this.tradeBookSymbolFilterTextBox.Location = new System.Drawing.Point(250, 410);
            this.tradeBookSymbolFilterTextBox.Size = new System.Drawing.Size(220, 32);
            this.tradeBookSymbolFilterTextBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.tradeBookSymbolFilterTextBox.PlaceholderText = "Trade Table: Filter Symbol";
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1220, 740);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Controls.Add(this.orderBookLabel);
            this.Controls.Add(this.orderBookGrid);
            this.Controls.Add(this.tradeBookLabel);
            this.Controls.Add(this.tradeBookGrid);
            this.Controls.Add(this.orderBookIdFilterTextBox);
            this.Controls.Add(this.orderBookSymbolFilterTextBox);
            this.Controls.Add(this.tradeBookIdFilterTextBox);
            this.Controls.Add(this.tradeBookSymbolFilterTextBox);
            this.Name = "Form1";
            this.Text = "Books and Ingest Simulator";
            ((System.ComponentModel.ISupportInitialize)(this.orderBookGrid)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tradeBookGrid)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView orderBookGrid;
        private System.Windows.Forms.DataGridView tradeBookGrid;
        private System.Windows.Forms.Label orderBookLabel;
        private System.Windows.Forms.Label tradeBookLabel;
        private System.Windows.Forms.TextBox orderBookIdFilterTextBox;
        private System.Windows.Forms.TextBox orderBookSymbolFilterTextBox;
        private System.Windows.Forms.TextBox tradeBookIdFilterTextBox;
        private System.Windows.Forms.TextBox tradeBookSymbolFilterTextBox;

    }
}
