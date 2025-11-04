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
    public partial class Ajouter : Form
    {
        public Ajouter()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click_1(object sender, EventArgs e)
        {

        }

        private void Enregistrer_Click(object sender, EventArgs e)
        {
            if (nom.Text == "" || matricule.Text == "" || prenom.Text == "" || ville.Text == "")
            {
                alert.Text = "veullier remplire tous les champs ";
            }
            else
            {

                Employe emp = new Employe(int.Parse(matricule.Text), nom.Text, prenom.Text, ville.Text);

                int result = emp.ajouter_Employe();

                if (result == 1)
                {
                    alert.Text = "La matricule que vous avez entrer est deja existe !";
                }
                else if(result == 0 )
                {
                    nom.Text = ""; 
                    matricule.Text = "";
                    prenom.Text = ""; 
                    ville.Text = "";

                    alert.Text = "Emplye ajouter avec succes !";
                }
                else
                {
                    alert.Text = "Une erreur s'est produit !";
                }

                }
        }
        private void quiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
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

        private void ReturnB_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
            this.Close();
        }
    }
}
