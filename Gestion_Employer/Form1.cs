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
    public partial class Form1 : Form
    {
        String previousNom;
        String previousPrenom;
        String previousVille;

        public Form1()
        {
            InitializeComponent();
        }
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void ajouteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Ajouter form = new Ajouter();
            form.Show();
            this.Hide();
        }

        private void suprimmerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Suprimer form = new Suprimer();
            form.Show();
            this.Hide();
        }

        private void modifierEmplye_Click(object sender, EventArgs e)
        {
            Rechercher form = new Rechercher();
            form.Show();
            this.Hide();
        }

        private void quiteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fichierToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {  
            if (dataEmploye.Columns[e.ColumnIndex].Name == "Supprimer")
            {
                int mat = Convert.ToInt32(dataEmploye.CurrentRow.Cells["matricule"].Value);

                Employe emp = new Employe(mat);

                int res = emp.supprimer_Employe();
                if (res == 0)
                {
                    dataEmploye.Rows.Remove(dataEmploye.CurrentRow);
                    alert.Text = "L'employe est supprimer avec succes !";
                }
                else
                {
                    alert.Text = "une erreur s'est produit !";
                }
            }
            else if(dataEmploye.Columns[e.ColumnIndex].Name == "Modifier")
            {
                if (Convert.ToString(dataEmploye.CurrentRow.Cells["nom"].Value) == "" || Convert.ToString(dataEmploye.CurrentRow.Cells["prenom"].Value) == "" || Convert.ToString(dataEmploye.CurrentRow.Cells["viLle"].Value) == "")
                {
                    alert.Text = "veullier remplire touts les informations ! ";
                }
                else
                {
                    int mat = Convert.ToInt32(dataEmploye.CurrentRow.Cells["matricule"].Value);
                    String nom = Convert.ToString(dataEmploye.CurrentRow.Cells["nom"].Value);
                    String prenom = Convert.ToString(dataEmploye.CurrentRow.Cells["prenom"].Value);
                    String ville = Convert.ToString(dataEmploye.CurrentRow.Cells["vilLe"].Value);
                    Employe emp1 = new Employe(mat);
                    int value = emp1.modifier_Employe(nom, prenom, ville);
                    if (value == 0)
                    {
                        alert.Text = "Les informations sont modifier par success !";
                    }
                    else
                    {
                        dataEmploye.CurrentRow.Cells["nom"].Value = previousNom;
                        dataEmploye.CurrentRow.Cells["prenom"].Value = previousPrenom;
                        dataEmploye.CurrentRow.Cells["ville"].Value = previousVille;

                        alert.Text = "Une erruer s'est produit , ressayer !";
                    }

                }

            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "select * from Employes ";
            conn.Open();

            SqlDataAdapter dp = new SqlDataAdapter(req , conn);
            DataTable dt = new DataTable();
            dp.Fill(dt);
            dataEmploye.DataSource = dt;
            dataEmploye.Columns["matricule"].ReadOnly = true;
            conn.Close();
        }

        private void Chercher_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "select * from Employes where matricule = "+Matricule.Text;
            conn.Open();

            SqlDataAdapter dp = new SqlDataAdapter(req, conn);
            DataTable dt = new DataTable();
            dp.Fill(dt);
            dataEmploye.DataSource = dt;
            conn.Close();
        }

        private void label1_Click_1(object sender, EventArgs e)
        {
            
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            Matricule.Text = "";
;            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "select * from Employes  ";
            conn.Open();

            SqlDataAdapter dp = new SqlDataAdapter(req, conn);
            DataTable dt = new DataTable();
            dp.Fill(dt);
            dataEmploye.DataSource = dt;
            dataEmploye.Columns["matricule"].ReadOnly = true;
            conn.Close();
        }
    }
}
