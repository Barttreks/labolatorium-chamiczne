namespace WinForms
{
    partial class Form2
    {
        /// <summary>
        /// Wymagana zmienna projektanta.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Wyczyść wszystkie używane zasoby.
        /// </summary>
        /// <param name="disposing">prawda, jeżeli zarządzane zasoby powinny zostać zlikwidowane; Fałsz w przeciwnym wypadku.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Kod generowany przez Projektanta formularzy systemu Windows

        /// <summary>
        /// Metoda wymagana do obsługi projektanta — nie należy modyfikować
        /// jej zawartości w edytorze kodu.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblLiczbaMoli = new System.Windows.Forms.Label();
            this.lblObjetosc = new System.Windows.Forms.Label();
            this.txtLiczbaMoli = new System.Windows.Forms.TextBox();
            this.txtObjetosc = new System.Windows.Forms.TextBox();
            this.btnOblicz = new System.Windows.Forms.Button();
            this.lblWynik = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblLiczbaMoli
            // 
            this.lblLiczbaMoli.AutoSize = true;
            this.lblLiczbaMoli.Location = new System.Drawing.Point(35, 35);
            this.lblLiczbaMoli.Name = "lblLiczbaMoli";
            this.lblLiczbaMoli.Size = new System.Drawing.Size(113, 13);
            this.lblLiczbaMoli.TabIndex = 0;
            this.lblLiczbaMoli.Text = "Liczba moli (n) [mol]:";
            // 
            // lblObjetosc
            // 
            this.lblObjetosc.AutoSize = true;
            this.lblObjetosc.Location = new System.Drawing.Point(35, 75);
            this.lblObjetosc.Name = "lblObjetosc";
            this.lblObjetosc.Size = new System.Drawing.Size(96, 13);
            this.lblObjetosc.TabIndex = 1;
            this.lblObjetosc.Text = "Objętość (V) [dm3]:";
            // 
            // txtLiczbaMoli
            // 
            this.txtLiczbaMoli.Location = new System.Drawing.Point(170, 32);
            this.txtLiczbaMoli.Name = "txtLiczbaMoli";
            this.txtLiczbaMoli.Size = new System.Drawing.Size(160, 20);
            this.txtLiczbaMoli.TabIndex = 2;
            // 
            // txtObjetosc
            // 
            this.txtObjetosc.Location = new System.Drawing.Point(170, 72);
            this.txtObjetosc.Name = "txtObjetosc";
            this.txtObjetosc.Size = new System.Drawing.Size(160, 20);
            this.txtObjetosc.TabIndex = 3;
            // 
            // btnOblicz
            // 
            this.btnOblicz.Location = new System.Drawing.Point(170, 115);
            this.btnOblicz.Name = "btnOblicz";
            this.btnOblicz.Size = new System.Drawing.Size(160, 35);
            this.btnOblicz.TabIndex = 4;
            this.btnOblicz.Text = "Oblicz stężenie";
            this.btnOblicz.UseVisualStyleBackColor = true;
            this.btnOblicz.Click += new System.EventHandler(this.btnOblicz_Click);
            // 
            // lblWynik
            // 
            this.lblWynik.AutoSize = true;
            this.lblWynik.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblWynik.Location = new System.Drawing.Point(35, 180);
            this.lblWynik.Name = "lblWynik";
            this.lblWynik.Size = new System.Drawing.Size(147, 17);
            this.lblWynik.TabIndex = 5;
            this.lblWynik.Text = "Stężenie molowe: -";
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(400, 240);
            this.Controls.Add(this.lblWynik);
            this.Controls.Add(this.btnOblicz);
            this.Controls.Add(this.txtObjetosc);
            this.Controls.Add(this.txtLiczbaMoli);
            this.Controls.Add(this.lblObjetosc);
            this.Controls.Add(this.lblLiczbaMoli);
            this.Name = "Form2";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kalkulator molowy";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLiczbaMoli;
        private System.Windows.Forms.Label lblObjetosc;
        private System.Windows.Forms.TextBox txtLiczbaMoli;
        private System.Windows.Forms.TextBox txtObjetosc;
        private System.Windows.Forms.Button btnOblicz;
        private System.Windows.Forms.Label lblWynik;
    }
}