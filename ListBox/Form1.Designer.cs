namespace ListBox
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            this.listboxanimales = new System.Windows.Forms.ListBox();
            this.pictureBoxanimales = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxanimales)).BeginInit();
            this.SuspendLayout();
            // 
            // listboxanimales
            // 
            this.listboxanimales.FormattingEnabled = true;
            this.listboxanimales.Location = new System.Drawing.Point(117, 42);
            this.listboxanimales.Name = "listboxanimales";
            this.listboxanimales.Size = new System.Drawing.Size(120, 95);
            this.listboxanimales.TabIndex = 0;
            this.listboxanimales.SelectedIndexChanged += new System.EventHandler(this.listboxanimales_SelectedIndexChanged);
            // 
            // pictureBoxanimales
            // 
            this.pictureBoxanimales.Location = new System.Drawing.Point(117, 168);
            this.pictureBoxanimales.Name = "pictureBoxanimales";
            this.pictureBoxanimales.Size = new System.Drawing.Size(120, 154);
            this.pictureBoxanimales.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxanimales.TabIndex = 1;
            this.pictureBoxanimales.TabStop = false;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(408, 427);
            this.Controls.Add(this.pictureBoxanimales);
            this.Controls.Add(this.listboxanimales);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxanimales)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox listboxanimales;
        private System.Windows.Forms.PictureBox pictureBoxanimales;
    }
}

