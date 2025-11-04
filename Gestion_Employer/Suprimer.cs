using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gestion_Employer
{
    public partial class Suprimer : Form
    {
        public Suprimer()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (Matricule.Text == "")
            {
                alert.Text = "veullier remplire la matricule de l'utilisateur a supprimer  ";
            }
            else
            {
                Employe emp = new Employe(int.Parse(Matricule.Text));
                int result = emp.chercher_Employe();
                if (result == 1)
                {
                    alert.Text = "La matricule que vous avez entrer n'existe pas !";
                }
                else
                {
                    int res = emp.supprimer_Employe();
                    if (res == 0)
                    {
                        alert.Text = "L'employe est supprimer avec succes !";
                    }
                    else
                    {
                        alert.Text = "une erreur s'est produit !";
                    }
                    Matricule.Text = "";
                }

            }
        }

        private void fichierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void ajouteEmplye_Click(object sender, EventArgs e)
        {
            Ajouter form = new Ajouter();
            form.Show();
            this.Close();
        }

        private void modifierEmplye_Click(object sender, EventArgs e)
        {
            Rechercher form = new Rechercher();
            form.Show();
            this.Close();
        }

        private void suprimerEmplye_Click(object sender, EventArgs e)
        {
            Suprimer form = new Suprimer();
            form.Show();
            this.Close();
        }

        private void quiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void ReturnB_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }
    }
}
