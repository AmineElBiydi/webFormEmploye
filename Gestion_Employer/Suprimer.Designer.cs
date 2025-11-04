namespace Gestion_Employer
{
    partial class Suprimer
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
            this.label2 = new System.Windows.Forms.Label();
            this.Matricule = new System.Windows.Forms.TextBox();
            this.alert = new System.Windows.Forms.Label();
            this.Supprimer = new System.Windows.Forms.Button();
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
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.label2.Location = new System.Drawing.Point(138, 138);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(534, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Saisir la matricule de l\'utilisateur que vous voulez supprimer  ";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // Matricule
            // 
            this.Matricule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Matricule.Location = new System.Drawing.Point(236, 187);
            this.Matricule.Name = "Matricule";
            this.Matricule.Size = new System.Drawing.Size(178, 30);
            this.Matricule.TabIndex = 2;
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.alert.ForeColor = System.Drawing.Color.DarkRed;
            this.alert.Location = new System.Drawing.Point(232, 270);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(0, 20);
            this.alert.TabIndex = 3;
            this.alert.Click += new System.EventHandler(this.label3_Click);
            // 
            // Supprimer
            // 
            this.Supprimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Supprimer.Location = new System.Drawing.Point(438, 182);
            this.Supprimer.Name = "Supprimer";
            this.Supprimer.Size = new System.Drawing.Size(138, 41);
            this.Supprimer.TabIndex = 4;
            this.Supprimer.Text = "Supprimer";
            this.Supprimer.UseVisualStyleBackColor = true;
            this.Supprimer.Click += new System.EventHandler(this.Supprimer_Click);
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
            this.menuStrip1.TabIndex = 5;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fichierToolStripMenuItem
            // 
            this.fichierToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.quiteToolStripMenuItem});
            this.fichierToolStripMenuItem.Name = "fichierToolStripMenuItem";
            this.fichierToolStripMenuItem.Size = new System.Drawing.Size(70, 24);
            this.fichierToolStripMenuItem.Text = "Fichier ";
            this.fichierToolStripMenuItem.Click += new System.EventHandler(this.fichierToolStripMenuItem_Click);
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
            this.ReturnB.Location = new System.Drawing.Point(603, 182);
            this.ReturnB.Name = "ReturnB";
            this.ReturnB.Size = new System.Drawing.Size(118, 41);
            this.ReturnB.TabIndex = 19;
            this.ReturnB.Text = "Routeur";
            this.ReturnB.UseVisualStyleBackColor = true;
            this.ReturnB.Click += new System.EventHandler(this.ReturnB_Click);
            // 
            // Suprimer
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.ReturnB);
            this.Controls.Add(this.menuStrip1);
            this.Controls.Add(this.Supprimer);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.Matricule);
            this.Controls.Add(this.label2);
            this.Name = "Suprimer";
            this.Text = "Suprimer";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox Matricule;
        private System.Windows.Forms.Label alert;
        private System.Windows.Forms.Button Supprimer;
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