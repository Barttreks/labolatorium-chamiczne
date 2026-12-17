namespace WinForms
{
    partial class Form3
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        private void InitializeComponent()
        {
            this.lblListaSubstancji = new System.Windows.Forms.Label();
            this.lstSubstancje = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // lblListaSubstancji
            // 
            this.lblListaSubstancji.AutoSize = true;
            this.lblListaSubstancji.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblListaSubstancji.Location = new System.Drawing.Point(25, 20);
            this.lblListaSubstancji.Name = "lblListaSubstancji";
            this.lblListaSubstancji.Size = new System.Drawing.Size(113, 18);
            this.lblListaSubstancji.TabIndex = 0;
            this.lblListaSubstancji.Text = "Lista substancji:";
            // 
            // lstSubstancje
            // 
            this.lstSubstancje.FormattingEnabled = true;
            this.lstSubstancje.Items.AddRange(new object[] {
            "H2O - Woda",
            "NaCl - Chlorek sodu",
            "HCl - Kwas chlorowodorowy",
            "NaOH - Wodorotlenek sodu",
            "H2SO4 - Kwas siarkowy(VI)"});
            this.lstSubstancje.Location = new System.Drawing.Point(25, 50);
            this.lstSubstancje.Name = "lstSubstancje";
            this.lstSubstancje.Size = new System.Drawing.Size(340, 186);
            this.lstSubstancje.TabIndex = 1;
            // 
            // Form3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 265);
            this.Controls.Add(this.lstSubstancje);
            this.Controls.Add(this.lblListaSubstancji);
            this.Name = "Form3";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Lista substancji";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblListaSubstancji;
        private System.Windows.Forms.ListBox lstSubstancje;
    }
}