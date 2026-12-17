namespace WinForms
{
    partial class Form1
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
            this.btnKalkulatorMolowy = new System.Windows.Forms.Button();
            this.btnListaSubstancji = new System.Windows.Forms.Button();
            this.lblEkranStartowy = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // btnKalkulatorMolowy
            // 
            this.btnKalkulatorMolowy.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnKalkulatorMolowy.Location = new System.Drawing.Point(160, 110);
            this.btnKalkulatorMolowy.Name = "btnKalkulatorMolowy";
            this.btnKalkulatorMolowy.Size = new System.Drawing.Size(220, 50);
            this.btnKalkulatorMolowy.TabIndex = 0;
            this.btnKalkulatorMolowy.Text = "Kalkulator molowy";
            this.btnKalkulatorMolowy.UseVisualStyleBackColor = true;
            this.btnKalkulatorMolowy.Click += new System.EventHandler(this.btnKalkulatorMolowy_Click);
            // 
            // btnListaSubstancji
            // 
            this.btnListaSubstancji.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.btnListaSubstancji.Location = new System.Drawing.Point(160, 185);
            this.btnListaSubstancji.Name = "btnListaSubstancji";
            this.btnListaSubstancji.Size = new System.Drawing.Size(220, 50);
            this.btnListaSubstancji.TabIndex = 1;
            this.btnListaSubstancji.Text = "Lista substancji";
            this.btnListaSubstancji.UseVisualStyleBackColor = true;
            this.btnListaSubstancji.Click += new System.EventHandler(this.btnListaSubstancji_Click);
            // 
            // lblEkranStartowy
            // 
            this.lblEkranStartowy.AutoSize = true;
            this.lblEkranStartowy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(238)));
            this.lblEkranStartowy.Location = new System.Drawing.Point(145, 45);
            this.lblEkranStartowy.Name = "lblEkranStartowy";
            this.lblEkranStartowy.Size = new System.Drawing.Size(250, 24);
            this.lblEkranStartowy.TabIndex = 2;
            this.lblEkranStartowy.Text = "Laboratorium chemiczne";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(540, 310);
            this.Controls.Add(this.lblEkranStartowy);
            this.Controls.Add(this.btnListaSubstancji);
            this.Controls.Add(this.btnKalkulatorMolowy);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ekran startowy";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btnKalkulatorMolowy;
        private System.Windows.Forms.Button btnListaSubstancji;
        private System.Windows.Forms.Label lblEkranStartowy;
    }
}