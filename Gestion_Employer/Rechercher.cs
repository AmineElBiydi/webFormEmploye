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
    public partial class Rechercher : Form
    {

        private Employe emp = null ; 
        public Rechercher()
        {
            InitializeComponent();
        }

        private void Supprimer_Click(object sender, EventArgs e)
        {
            if (Matricule.Text == "")
            {
                alert.Text = "veullier remplire la matricule de l'utilisateur a supprimer  ";
            }
            else 
            {
                emp = new Employe(int.Parse(Matricule.Text));
                int result = emp.chercher_Employe();
                if (result == 1)
                {
                    alert.Text = "La matricule que vous avez entrer n'existe pas !";
                }
                else
                {
                    if (result == 0 )
                    {

                        nom.Text = emp.getNom();
                        prenom.Text = emp.getPrenom();
                        ville.Text = emp.getVille();

                        Matricule.Visible = false ;
                        label2.Visible = false ;
                        Chercher.Visible = false;

                        lab.Visible = true ;
                        label.Visible = true;
                        Ville1.Visible = true;
                        Prenom1.Visible = true;
                        Modifier.Visible = true;
                        nom.Visible = true;
                        prenom.Visible = true;
                        ville.Visible = true;

                    }
                    else
                    {
                        alert.Text = "Accun employe trouver !";
                    }
                }
            }
        }

        private void Matricule_TextChanged(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Enregistrer_Click(object sender, EventArgs e)
        {
            if (nom.Text == "" || prenom.Text == "" || ville.Text == "")
            {
                alert.Text = "veullier remplire touts les informations ! ";
            }
            else
            {
                int value = emp.modifier_Employe(nom.Text, prenom.Text, ville.Text);
                if (value == 0)
                {
                    alert.Text = "Les informations sont modifier par success !";
                    
                    Matricule.Text = "";
                    nom.Text = "";
                    prenom.Text = "";
                    ville.Text = "";

                    Matricule.Visible = true;
                    label2.Visible = true;
                    Chercher.Visible = true;

                    lab.Visible = false;
                    label.Visible = false;
                    Ville1.Visible = false;
                    Prenom1.Visible = false;
                    Modifier.Visible = false;
                    nom.Visible = false;
                    prenom.Visible = false;
                    ville.Visible = false;
                    
                }
                else
                {
                    Matricule.Text = "";
                    nom.Text = "";
                    prenom.Text = "";
                    ville.Text = "";

                    Matricule.Visible = true;
                    label2.Visible = true;
                    Chercher.Visible = true;

                    lab.Visible = false;
                    label.Visible = false;
                    Ville1.Visible = false;
                    Prenom1.Visible = false;
                    Modifier.Visible = false;
                    nom.Visible = false;
                    prenom.Visible = false;
                    ville.Visible = false;
                    emp = null; 

                    alert.Text = "Une erruer s'est produit , ressayer !";
                }
            }
        }

        private void ville_TextChanged(object sender, EventArgs e)
        {

        }

        private void prenom_TextChanged(object sender, EventArgs e)
        {

        }

        private void nom_TextChanged(object sender, EventArgs e)
        {

        }

        private void Ville1_Click(object sender, EventArgs e)
        {

        }

        private void Prenom1_Click(object sender, EventArgs e)
        {

        }

        private void label_Click(object sender, EventArgs e)
        {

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

        private void Rechercher_Load(object sender, EventArgs e)
        {

        }
    }
}
