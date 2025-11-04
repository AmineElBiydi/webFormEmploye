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
    public partial class Connexion : Form
    {
        public Connexion()
        {
            InitializeComponent();
        }

        private void Connexion_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void utilisateur_TextChanged(object sender, EventArgs e)
        {

        }

        private void motDePasse_TextChanged(object sender, EventArgs e)
        {

        }

        private void valide_Click(object sender, EventArgs e)
        {
            if (utilisateur.Text == "" || motDePasse.Text == "")
            {
                alert.Text = "veullier remplire tous les champs ";
            }
            else
            {
                // connexion a BD
                SqlConnection conn = new SqlConnection();
                //                              server                                      BD name             type de security 
                conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
                String req = "select * from connexion where useer ='" + utilisateur.Text + "' and Password = '" + motDePasse.Text + "'";
                conn.Open();

                // pour prepare la commande 
                SqlCommand cmd = new SqlCommand(req, conn);
                SqlDataReader rdr = cmd.ExecuteReader();


                if (rdr.Read())
                {
                    Form1 form = new Form1();
                    form.Show();
                    conn.Close();
                    this.Hide();

                }
                else
                {
                    alert.Text = "Veullier verifier les informations que vous avez entrer ! ";
                    conn.Close();
                }
            }
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
