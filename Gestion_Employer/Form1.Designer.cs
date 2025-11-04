namespace Gestion_Employer
{
    partial class Form1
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fichierToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.quiteToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.emplOyeeToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.ajouteEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.modifierEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.suprimerEmplye = new System.Windows.Forms.ToolStripMenuItem();
            this.dataEmploye = new System.Windows.Forms.DataGridView();
            this.Chercher = new System.Windows.Forms.Button();
            this.Matricule = new System.Windows.Forms.TextBox();
            this.Matricule1 = new System.Windows.Forms.Label();
            this.alert = new System.Windows.Forms.Label();
            this.Supprimer = new System.Windows.Forms.DataGridViewButtonColumn();
            this.Modifier = new System.Windows.Forms.DataGridViewButtonColumn();
            this.button1 = new System.Windows.Forms.Button();
            this.menuStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataEmploye)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fichierToolStripMenuItem,
            this.emplOyeeToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(829, 28);
            this.menuStrip1.TabIndex = 0;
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
            this.ajouteEmplye.Click += new System.EventHandler(this.ajouteToolStripMenuItem_Click);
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
            this.suprimerEmplye.Click += new System.EventHandler(this.suprimmerToolStripMenuItem_Click);
            // 
            // dataEmploye
            // 
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            dataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dataEmploye.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            this.dataEmploye.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataEmploye.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Supprimer,
            this.Modifier});
            this.dataEmploye.Location = new System.Drawing.Point(103, 174);
            this.dataEmploye.Name = "dataEmploye";
            this.dataEmploye.RowHeadersWidth = 51;
            this.dataEmploye.RowTemplate.Height = 24;
            this.dataEmploye.Size = new System.Drawing.Size(611, 236);
            this.dataEmploye.TabIndex = 2;
            this.dataEmploye.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dataGridView1_CellContentClick);
            // 
            // Chercher
            // 
            this.Chercher.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Chercher.Location = new System.Drawing.Point(449, 96);
            this.Chercher.Name = "Chercher";
            this.Chercher.Size = new System.Drawing.Size(112, 41);
            this.Chercher.TabIndex = 9;
            this.Chercher.Text = "Chercher";
            this.Chercher.UseVisualStyleBackColor = true;
            this.Chercher.Click += new System.EventHandler(this.Chercher_Click);
            // 
            // Matricule
            // 
            this.Matricule.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Matricule.Location = new System.Drawing.Point(247, 101);
            this.Matricule.Name = "Matricule";
            this.Matricule.Size = new System.Drawing.Size(178, 30);
            this.Matricule.TabIndex = 8;
            // 
            // Matricule1
            // 
            this.Matricule1.AutoSize = true;
            this.Matricule1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.Matricule1.Location = new System.Drawing.Point(130, 106);
            this.Matricule1.Name = "Matricule1";
            this.Matricule1.Size = new System.Drawing.Size(91, 25);
            this.Matricule1.TabIndex = 10;
            this.Matricule1.Text = "Matricule";
            // 
            // alert
            // 
            this.alert.AutoSize = true;
            this.alert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.alert.ForeColor = System.Drawing.Color.DarkRed;
            this.alert.Location = new System.Drawing.Point(175, 424);
            this.alert.Name = "alert";
            this.alert.Size = new System.Drawing.Size(0, 20);
            this.alert.TabIndex = 11;
            this.alert.Click += new System.EventHandler(this.label1_Click_1);
            // 
            // Supprimer
            // 
            this.Supprimer.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Supprimer.HeaderText = "Supprimer";
            this.Supprimer.MinimumWidth = 6;
            this.Supprimer.Name = "Supprimer";
            this.Supprimer.Width = 82;
            // 
            // Modifier
            // 
            this.Modifier.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.DisplayedCells;
            this.Modifier.HeaderText = "Modifier";
            this.Modifier.MinimumWidth = 6;
            this.Modifier.Name = "Modifier";
            this.Modifier.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Modifier.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            this.Modifier.Width = 90;
            // 
            // button1
            // 
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            this.button1.Location = new System.Drawing.Point(583, 98);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(112, 41);
            this.button1.TabIndex = 12;
            this.button1.Text = "Reinitialiser";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(829, 472);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.alert);
            this.Controls.Add(this.Matricule1);
            this.Controls.Add(this.Chercher);
            this.Controls.Add(this.Matricule);
            this.Controls.Add(this.dataEmploye);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataEmploye)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fichierToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem quiteToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem emplOyeeToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ajouteEmplye;
        private System.Windows.Forms.ToolStripMenuItem modifierEmplye;
        private System.Windows.Forms.ToolStripMenuItem suprimerEmplye;
        private System.Windows.Forms.DataGridView dataEmploye;
        private System.Windows.Forms.Button Chercher;
        private System.Windows.Forms.TextBox Matricule;
        private System.Windows.Forms.Label Matricule1;
        private System.Windows.Forms.Label alert;
        private System.Windows.Forms.DataGridViewButtonColumn Supprimer;
        private System.Windows.Forms.DataGridViewButtonColumn Modifier;
        private System.Windows.Forms.Button button1;
    }
}