namespace Gestion_Employer
{
    partial class Connexion
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.utilisateur = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.valide = new System.Windows.Forms.Button();
            this.motDePasse = new System.Windows.Forms.TextBox();
            this.alert = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // utilisateur
            // 
            this.utilisateur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.utilisateur.Location = new System.Drawing.Point(327, 151);
            this.utilisateur.Name = "utilisateur";
            this.utilisateur.Size = new System.Drawing.Size(293, 30);
            this.utilisateur.TabIndex = 0;
            this.utilisateur.TextChanged += new System.EventHandler(this.utilisateur_TextChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label1.Location = new System.Drawing.Point(187, 156);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(102, 25);
            this.label1.TabIndex = 1;
            this.label1.Text = "Utilisateur ";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(154, 246);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(135, 25);
            this.label2.TabIndex = 2;
            this.label2.Text = "Mot de passe ";
            // 
            // valide
            // 
            this.valide.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.valide.Location = new System.Drawing.Point(399, 324);
            this.valide.Name = "valide";
            this.valide.Size = new System.Drawing.Size(132, 48);
            this.valide.TabIndex = 3;
            this.valide.Text = "Valide";
            this.valide.UseVisualStyleBackColor = true;
            this.valide.Click += new System.EventHandler(this.valide_Click);
            // 
            // motDePasse
            // 
            this.motDePasse.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.motDePasse.Location = new System.Drawing.Point(327, 241);
            this.motDePasse.Name = "motDePasse";
            this.motDePasse.Size = new System.Drawing.Size(293, 30);
            this.motDePasse.TabIndex = 4;
            this.motDePasse.UseSystemPasswordChar = true;
            this.motDePasse.TextChanged += new System.EventHandler(this.motDePasse_TextChanged);
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.alert.ForeColor = System.Drawing.Color.DarkRed;
            this.alert.Location = new System.Drawing.Point(324, 68);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(0, 20);
            this.alert.TabIndex = 5;
            this.alert.Click += new System.EventHandler(this.label3_Click);
            // 
            // Connexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.motDePasse);
            this.Controls.Add(this.valide);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.utilisateur);
            this.Name = "Connexion";
            this.Text = "Connexion";
            this.Load += new System.EventHandler(this.Connexion_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox utilisateur;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button valide;
        private System.Windows.Forms.TextBox motDePasse;
        private System.Windows.Forms.Label alert;
    }
}