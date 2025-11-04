namespace Gestion_Employer
{
    partial class Rechercher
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
            this.Chercher = new System.Windows.Forms.Button();
            this.Matricule = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.alert = new System.Windows.Forms.Label();
            this.Modifier = new System.Windows.Forms.Button();
            this.ville = new System.Windows.Forms.TextBox();
            this.prenom = new System.Windows.Forms.TextBox();
            this.nom = new System.Windows.Forms.TextBox();
            this.Ville1 = new System.Windows.Forms.Label();
            this.Prenom1 = new System.Windows.Forms.Label();
            this.label = new System.Windows.Forms.Label();
            this.lab = new System.Windows.Forms.Label();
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
            // Chercher
            // 
            this.Chercher.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Chercher.Location = new System.Drawing.Point(448, 135);
            this.Chercher.Name = "Chercher";
            this.Chercher.Size = new System.Drawing.Size(112, 41);
            this.Chercher.TabIndex = 7;
            this.Chercher.Text = "Chercher";
            this.Chercher.UseVisualStyleBackColor = true;
            this.Chercher.Click += new System.EventHandler(this.Supprimer_Click);
            // 
            // Matricule
            // 
            this.Matricule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Matricule.Location = new System.Drawing.Point(246, 140);
            this.Matricule.Name = "Matricule";
            this.Matricule.Size = new System.Drawing.Size(178, 30);
            this.Matricule.TabIndex = 6;
            this.Matricule.TextChanged += new System.EventHandler(this.Matricule_TextChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(148, 91);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(516, 25);
            this.label2.TabIndex = 5;
            this.label2.Text = "Saisir la matricule de l\'utilisateur que vous voulez modifier  ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.alert.ForeColor = System.Drawing.Color.DarkRed;
            this.alert.Location = new System.Drawing.Point(231, 404);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(0, 20);
            this.alert.TabIndex = 8;
            this.alert.Click += new System.EventHandler(this.label1_Click);
            // 
            // Modifier
            // 
            this.Modifier.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Modifier.Location = new System.Drawing.Point(448, 329);
            this.Modifier.Name = "Modifier";
            this.Modifier.Size = new System.Drawing.Size(155, 43);
            this.Modifier.TabIndex = 15;
            this.Modifier.Text = "Modifier";
            this.Modifier.UseVisualStyleBackColor = true;
            this.Modifier.Visible = false;
            this.Modifier.Click += new System.EventHandler(this.Enregistrer_Click);
            // 
            // ville
            // 
            this.ville.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ville.Location = new System.Drawing.Point(254, 266);
            this.ville.Name = "ville";
            this.ville.Size = new System.Drawing.Size(306, 30);
            this.ville.TabIndex = 14;
            this.ville.Visible = false;
            this.ville.TextChanged += new System.EventHandler(this.ville_TextChanged);
            // 
            // prenom
            // 
            this.prenom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.prenom.Location = new System.Drawing.Point(254, 212);
            this.prenom.Name = "prenom";
            this.prenom.Size = new System.Drawing.Size(306, 30);
            this.prenom.TabIndex = 13;
            this.prenom.Visible = false;
            this.prenom.TextChanged += new System.EventHandler(this.prenom_TextChanged);
            // 
            // nom
            // 
            this.nom.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.nom.Location = new System.Drawing.Point(254, 155);
            this.nom.Name = "nom";
            this.nom.Size = new System.Drawing.Size(306, 30);
            this.nom.TabIndex = 12;
            this.nom.Visible = false;
            this.nom.TextChanged += new System.EventHandler(this.nom_TextChanged);
            // 
            // Ville1
            // 
            this.Ville1.AutoSize = true;
            this.Ville1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Ville1.Location = new System.Drawing.Point(161, 271);
            this.Ville1.Name = "Ville1";
            this.Ville1.Size = new System.Drawing.Size(49, 25);
            this.Ville1.TabIndex = 11;
            this.Ville1.Text = "Ville";
            this.Ville1.Visible = false;
            this.Ville1.Click += new System.EventHandler(this.Ville1_Click);
            // 
            // Prenom1
            // 
            this.Prenom1.AutoSize = true;
            this.Prenom1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Prenom1.Location = new System.Drawing.Point(136, 217);
            this.Prenom1.Name = "Prenom1";
            this.Prenom1.Size = new System.Drawing.Size(80, 25);
            this.Prenom1.TabIndex = 10;
            this.Prenom1.Text = "Prenom";
            this.Prenom1.Visible = false;
            this.Prenom1.Click += new System.EventHandler(this.Prenom1_Click);
            // 
            // label
            // 
            this.label.AutoSize = true;
            this.label.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label.Location = new System.Drawing.Point(157, 160);
            this.label.Name = "label";
            this.label.Size = new System.Drawing.Size(53, 25);
            this.label.TabIndex = 9;
            this.label.Text = "Nom";
            this.label.Visible = false;
            this.label.Click += new System.EventHandler(this.label_Click);
            // 
            // lab
            // 
            this.lab.AutoSize = true;
            this.lab.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.lab.Location = new System.Drawing.Point(148, 91);
            this.lab.Name = "lab";
            this.lab.Size = new System.Drawing.Size(226, 25);
            this.lab.TabIndex = 16;
            this.lab.Text = "Modifier les inforamtions ";
            this.lab.Visible = false;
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
            this.menuStrip1.TabIndex = 17;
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
            this.ajouteEmplye.Size = new System.Drawing.Size(152, 26);
            this.ajouteEmplye.Text = "Ajouter";
            this.ajouteEmplye.Click += new System.EventHandler(this.ajouteEmplye_Click);
            // 
            // modifierEmplye
            // 
            this.modifierEmplye.Name = "modifierEmplye";
            this.modifierEmplye.Size = new System.Drawing.Size(152, 26);
            this.modifierEmplye.Text = "Modifier";
            this.modifierEmplye.Click += new System.EventHandler(this.modifierEmplye_Click);
            // 
            // suprimerEmplye
            // 
            this.suprimerEmplye.Name = "suprimerEmplye";
            this.suprimerEmplye.Size = new System.Drawing.Size(152, 26);
            this.suprimerEmplye.Text = "Suprimer";
            this.suprimerEmplye.Click += new System.EventHandler(this.suprimerEmplye_Click);
            // 
            // ReturnB
            // 
            this.ReturnB.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.ReturnB.Location = new System.Drawing.Point(246, 329);
            this.ReturnB.Name = "ReturnB";
            this.ReturnB.Size = new System.Drawing.Size(145, 43);
            this.ReturnB.TabIndex = 18;
            this.ReturnB.Text = "Routeur";
            this.ReturnB.UseVisualStyleBackColor = true;
            this.ReturnB.Click += new System.EventHandler(this.ReturnB_Click);
            // 
            // Rechercher
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ReturnB);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.lab);
            this.Controls.Add(this.Modifier);
            this.Controls.Add(this.ville);
            this.Controls.Add(this.prenom);
            this.Controls.Add(this.nom);
            this.Controls.Add(this.Ville1);
            this.Controls.Add(this.Prenom1);
            this.Controls.Add(this.label);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.Chercher);
            this.Controls.Add(this.Matricule);
            this.Controls.Add(this.label2);
            this.Name = "Rechercher";
            this.Text = "Rehercher";
            this.Load += new System.EventHandler(this.Rechercher_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button Chercher;
        private System.Windows.Forms.TextBox Matricule;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label alert;
        private System.Windows.Forms.Button Modifier;
        private System.Windows.Forms.TextBox ville;
        private System.Windows.Forms.TextBox prenom;
        private System.Windows.Forms.TextBox nom;
        private System.Windows.Forms.Label Ville1;
        private System.Windows.Forms.Label Prenom1;
        private System.Windows.Forms.Label label;
        private System.Windows.Forms.Label lab;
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