using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gestion_Employer
{
    internal class Employe
    {
        private int matricule;
        private string nom;
        private String prenom;
        private string ville;
        public Employe(int matricule, String nom, String prenom, String ville)
        {
            this.matricule = matricule;
            this.ville = ville;
            this.nom = nom;
            this.prenom = prenom;
        }

        public Employe(int matricule)
        {
            this.matricule = matricule;
        }

        public int getMatricule()
        {
            return matricule;
        }

        public String getNom()
        {
            return nom;
        }

        public String getPrenom()
        {
            return prenom;
        }

        public String getVille()
        {
            return ville;
        }

        public int ajouter_Employe()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "select * from Employes where matricule =" + matricule;
            conn.Open();

            SqlCommand cmd = new SqlCommand(req, conn);
            SqlDataReader rdr = cmd.ExecuteReader();


            if (rdr.Read())
            {
                conn.Close();
                return 1;
            }
            else
            {

                rdr.Close();
                req = "insert into Employes(matricule,nom,prenom,ville) values (" + matricule + ",'" + nom + "','" + prenom + "','" + ville + "')";
                cmd = new SqlCommand(req, conn);
                int rows = cmd.ExecuteNonQuery();
                conn.Close();

                if (rows > 0)
                {
                    return 0;
                }
                else
                {
                    return 2;
                }

            }
        }

        public int chercher_Employe()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "select * from Employes where matricule =" + matricule;
            conn.Open();

            SqlCommand cmd = new SqlCommand(req, conn);
            SqlDataReader rdr = cmd.ExecuteReader();


            if (!rdr.Read())
            {
                conn.Close();
                return 1;
            }
            else
            {
                rdr.Close();
                req = "select * from Employes where matricule = " + matricule;
                cmd = new SqlCommand(req, conn);
                rdr = cmd.ExecuteReader();

                if (rdr.Read())
                {
                    nom = rdr["nom"].ToString();
                    prenom = rdr["prenom"].ToString();
                    ville = rdr["ville"].ToString();
                    conn.Close();
                    return 0;
                }
                else
                {
                    conn.Close();
                    return 2;
                }
            }
        }

        public int modifier_Employe(String nom, String prenom, String ville)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "update Employes set nom='" + nom + "' ,prenom='" + prenom + "' ,ville ='" + ville + "' where matricule =" + matricule;
            conn.Open();

            SqlCommand cmd = new SqlCommand(req, conn);
            int value = cmd.ExecuteNonQuery();
            conn.Close();

            if (value > 0)
            {
                this.prenom = prenom;
                this.nom = nom;
                this.ville = ville;
                return 0;
            }
            else
            {
                return 1;
            }
        }

        public int supprimer_Employe()
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "data source = DESKTOP-6V8RCD4\\MSSQLSERVER01;initial catalog=Emplye;integrated security=SSPI;trustServerCertificate=True";
            String req = "delete from Employes where matricule = " + matricule;
            conn.Open();

            SqlCommand cmd = new SqlCommand(req, conn);
            int rows = cmd.ExecuteNonQuery();


            if (rows > 0)
            {
                return 0;
            }
            else
            {
                return 1;
            }

        }
    }
}
