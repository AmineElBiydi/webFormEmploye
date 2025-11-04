namespace Gestion_Employer
{
    partial class Ajouter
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
            this.Matricule1 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.Prenom1 = new System.Windows.Forms.Label();
            this.Ville1 = new System.Windows.Forms.Label();
            this.matricule = new System.Windows.Forms.TextBox();
            this.nom = new System.Windows.Forms.TextBox();
            this.prenom = new System.Windows.Forms.TextBox();
            this.ville = new System.Windows.Forms.TextBox();
            this.Enregistrer = new System.Windows.Forms.Button();
            this.alert = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fichierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.emplOyeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouteEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.modifierEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.suprimerEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.ReturnB = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // Matricule1
            // 
            this.Matricule1.AutoSize = true;
            this.Matricule1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Matricule1.Location = new System.Drawing.Point(191, 120);
            this.Matricule1.Name = "Matricule1";
            this.Matricule1.Size = new System.Drawing.Size(91, 25);
            this.Matricule1.TabIndex = 0;
            this.Matricule1.Text = "Matricule";
            this.Matricule1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label.Location = new System.Drawing.Point(223, 174);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(53, 25);
            this.label.TabIndex = 1;
            this.label.Text = "Nom";
            // 
            // Prenom1
            // 
            this.Prenom1.AutoSize = true;
            this.Prenom1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Prenom1.Location = new System.Drawing.Point(202, 231);
            this.Prenom1.Name = "Prenom1";
            this.Prenom1.Size = new System.Drawing.Size(80, 25);
            this.Prenom1.TabIndex = 2;
            this.Prenom1.Text = "Prenom";
            // 
            // Ville1
            // 
            this.Ville1.AutoSize = true;
            this.Ville1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Ville1.Location = new System.Drawing.Point(227, 285);
            this.Ville1.Name = "Ville1";
            this.Ville1.Size = new System.Drawing.Size(49, 25);
            this.Ville1.TabIndex = 3;
            this.Ville1.Text = "Ville";
            // 
            // matricule
            // 
            this.matricule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.matricule.Location = new System.Drawing.Point(320, 115);
            this.matricule.Name = "matricule";
            this.matricule.Size = new System.Drawing.Size(306, 30);
            this.matricule.TabIndex = 4;
            // 
            // nom
            // 
            this.nom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.nom.Location = new System.Drawing.Point(320, 169);
            this.nom.Name = "nom";
            this.nom.Size = new System.Drawing.Size(306, 30);
            this.nom.TabIndex = 5;
            // 
            // prenom
            // 
            this.prenom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.prenom.Location = new System.Drawing.Point(319, 226);
            this.prenom.Name = "prenom";
            this.prenom.Size = new System.Drawing.Size(306, 30);
            this.prenom.TabIndex = 6;
            // 
            // ville
            // 
            this.ville.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ville.Location = new System.Drawing.Point(320, 280);
            this.ville.Name = "ville";
            this.ville.Size = new System.Drawing.Size(306, 30);
            this.ville.TabIndex = 7;
            // 
            // Enregistrer
            // 
            this.Enregistrer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Enregistrer.Location = new System.Drawing.Point(390, 343);
            this.Enregistrer.Name = "Enregistrer";
            this.Enregistrer.Size = new System.Drawing.Size(155, 43);
            this.Enregistrer.TabIndex = 8;
            this.Enregistrer.Text = "Enregistrer";
            this.Enregistrer.UseVisualStyleBackColor = true;
            this.Enregistrer.Click += new System.EventHandler(this.Enregistrer_Click);
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.alert.ForeColor = System.Drawing.Color.DarkRed;
            this.alert.Location = new System.Drawing.Point(276, 55);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(0, 20);
            this.alert.TabIndex = 9;
            this.alert.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fichierToolStripMenuItem,
            this.emplOyeeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 10;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fichierToolStripMenuItem
            // 
            this.fichierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quiteToolStripMenuItem});
            this.fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            this.fichierToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.fichierToolStripMenuItem.Text = "Fichier ";
            // 
            // quiteToolStripMenuItem
            // 
            this.quiteToolStripMenuItem.Name = "quiteToolStripMenuItem";
            this.quiteToolStripMenuItem.Size = new System.Drawing.Size(133, 26);
            this.quiteToolStripMenuItem.Text = "Quiter";
            this.quiteToolStripMenuItem.Click += new System.EventHandler(this.quiteToolStripMenuItem_Click);
            // 
            // emplOyeeToolStripMenuItem
            // 
            this.emplOyeeToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ajouteEmplye,
            this.modifierEmplye,
            this.suprimerEmplye});
            this.emplOyeeToolStripMenuItem.Name = "emplOyeeToolStripMenuItem";
            this.emplOyeeToolStripMenuItem.Size = new System.Drawing.Size(81, 24);
            this.emplOyeeToolStripMenuItem.Text = "Employe";
            // 
            // ajouteEmplye
            // 
            this.ajouteEmplye.Name = "ajouteEmplye";
            this.ajouteEmplye.Size = new System.Drawing.Size(224, 26);
            this.ajouteEmplye.Text = "Ajouter";
            this.ajouteEmplye.Click += new System.EventHandler(this.ajouteEmplye_Click);
            // 
            // modifierEmplye
            // 
            this.modifierEmplye.Name = "modifierEmplye";
            this.modifierEmplye.Size = new System.Drawing.Size(224, 26);
            this.modifierEmplye.Text = "Modifier";
            this.modifierEmplye.Click += new System.EventHandler(this.modifierEmplye_Click);
            // 
            // suprimerEmplye
            // 
            this.suprimerEmplye.Name = "suprimerEmplye";
            this.suprimerEmplye.Size = new System.Drawing.Size(224, 26);
            this.suprimerEmplye.Text = "Suprimer";
            this.suprimerEmplye.Click += new System.EventHandler(this.suprimerEmplye_Click);
            // 
            // ReturnB
            // 
            this.ReturnB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ReturnB.Location = new System.Drawing.Point(107, 343);
            this.ReturnB.Name = "ReturnB";
            this.ReturnB.Size = new System.Drawing.Size(145, 43);
            this.ReturnB.TabIndex = 11;
            this.ReturnB.Text = "Routeur";
            this.ReturnB.UseVisualStyleBackColor = true;
            this.ReturnB.Click += new System.EventHandler(this.ReturnB_Click);
            // 
            // Ajouter
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ReturnB);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.Enregistrer);
            this.Controls.Add(this.ville);
            this.Controls.Add(this.prenom);
            this.Controls.Add(this.nom);
            this.Controls.Add(this.matricule);
            this.Controls.Add(this.Ville1);
            this.Controls.Add(this.Prenom1);
            this.Controls.Add(this.label);
            this.Controls.Add(this.Matricule1);
            this.Name = "Ajouter";
            this.Text = "Ajoute Employe";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Matricule1;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label Prenom1;
        private System.Windows.Forms.Label Ville1;
        private System.Windows.Forms.TextBox matricule;
        private System.Windows.Forms.TextBox nom;
        private System.Windows.Forms.TextBox prenom;
        private System.Windows.Forms.TextBox ville;
        private System.Windows.Forms.Button Enregistrer;
        private System.Windows.Forms.Label alert;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quiteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem emplOyeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouteEmplye;
        private System.Windows.Forms.ToolStripMenuItem modifierEmplye;
        private System.Windows.Forms.ToolStripMenuItem suprimerEmplye;
        private System.Windows.Forms.Button ReturnB;
    }
}