using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRUD_2_PR6
{
    public partial class WebForm2 : System.Web.UI.Page
    {
        string connString = @"Data Source=LAPTOP-TIVKQT5I\SQLEXPRESS01;Initial Catalog=INDEL;Integrated Security=True;TrustServerCertificate=True";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarDatos();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtCodigoMateria.Text) || string.IsNullOrEmpty(txtNombreMateria.Text))
            {
                lblMensaje.Text = "Error: El Código de la Materia y el Nombre son obligatorios.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtCodigoMateria.Text.Length > 5)
            {
                lblMensaje.Text = "Error: El código de materia no puede superar los 5 caracteres.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        private void MostrarDatos()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Materia", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewMaterias.DataSource = dt;
                GridViewMaterias.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoMateria.Text)) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                // Corregido: Se cambió '?' por '@Codigo'
                string query = "SELECT * FROM Materia WHERE CodigoMateria = @Codigo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoMateria.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtNombreMateria.Text = dr["NombreMateria"].ToString();
                    txtUV.Text = dr["UV"].ToString();
                    txtPrerequisitos.Text = dr["Prerequisitos"].ToString();
                    lblMensaje.Text = "Materia encontrada.";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMensaje.Text = "No existe ninguna materia con ese código.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtCodigoMateria.Text = "";
            txtNombreMateria.Text = "";
            txtUV.Text = "";
            txtPrerequisitos.Text = "";
            lblMensaje.Text = "Listo para nueva materia.";
            lblMensaje.ForeColor = System.Drawing.Color.Blue;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                // Corregido: Parámetros con nombre claros para SQL Server
                string query = "INSERT INTO Materia (CodigoMateria, NombreMateria, UV, Prerequisitos) VALUES (@Codigo, @Nombre, @UV, @Prerequisitos)";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Codigo", txtCodigoMateria.Text);
                cmd.Parameters.AddWithValue("@Nombre", txtNombreMateria.Text);
                cmd.Parameters.AddWithValue("@UV", string.IsNullOrEmpty(txtUV.Text) ? DBNull.Value : (object)Convert.ToInt32(txtUV.Text));
                cmd.Parameters.AddWithValue("@Prerequisitos", string.IsNullOrEmpty(txtPrerequisitos.Text) ? DBNull.Value : (object)txtPrerequisitos.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                lblMensaje.Text = "Materia registrada de forma exitosa.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                MostrarDatos();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                // Corregido: Se eliminaron los '?' de la actualización
                string query = "UPDATE Materia SET NombreMateria = @Nombre, UV = @UV, Prerequisitos = @Prerequisitos WHERE CodigoMateria = @Codigo";
                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Nombre", txtNombreMateria.Text);
                cmd.Parameters.AddWithValue("@UV", string.IsNullOrEmpty(txtUV.Text) ? DBNull.Value : (object)Convert.ToInt32(txtUV.Text));
                cmd.Parameters.AddWithValue("@Prerequisitos", string.IsNullOrEmpty(txtPrerequisitos.Text) ? DBNull.Value : (object)txtPrerequisitos.Text);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoMateria.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                lblMensaje.Text = "Datos de la materia actualizados.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                MostrarDatos();
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoMateria.Text)) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                // Corregido: Se cambió el '?' por '@Codigo'
                string query = "DELETE FROM Materia WHERE CodigoMateria = @Codigo";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoMateria.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                lblMensaje.Text = "Materia eliminada del sistema.";
                lblMensaje.ForeColor = System.Drawing.Color.Orange;
                btnNew_Click(sender, e);
                MostrarDatos();
            }
        }

        protected void btnShow_Click(object sender, EventArgs e)
        {
            MostrarDatos();
            lblMensaje.Text = "Lista de materias sincronizada.";
            lblMensaje.ForeColor = System.Drawing.Color.Black;
        }
    }
}