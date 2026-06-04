using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace CRUD_2_PR6
{
    public partial class WebForm1 : System.Web.UI.Page
    {
        string connString = @"Data Source=LAPTOP-TIVKQT5I\SQLEXPRESS01;Initial Catalog=INDEL;Integrated Security=True";
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                MostrarDatos();
            }
        }

        private bool ValidarCampos()
        {
            if (string.IsNullOrEmpty(txtCodigoAlumno.Text) || string.IsNullOrEmpty(txtSegundoNombre.Text) || string.IsNullOrEmpty(txtSegundoApellido.Text))
            {
                lblMensaje.Text = "Error: El Código, Segundo Nombre y Segundo Apellido son campos obligatorios.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            if (txtCodigoAlumno.Text.Length > 8)
            {
                lblMensaje.Text = "Error: El código de alumno no puede superar los 8 caracteres.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return false;
            }
            return true;
        }

        private void MostrarDatos()
        {
            using (SqlConnection con = new SqlConnection(connString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Alumno", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                GridViewAlumnos.DataSource = dt;
                GridViewAlumnos.DataBind();
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoAlumno.Text)) return;

            using (SqlConnection con = new SqlConnection(connString))
            {
                // Cambiamos el '?' por '@Codigo' para que sea compatible con SQL Server
                string query = "SELECT * FROM Alumno WHERE CodigoAlumno = @Codigo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoAlumno.Text);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    txtPrimerNombre.Text = dr["PrimerNombre"].ToString();
                    txtSegundoNombre.Text = dr["SegundoNombre"].ToString();
                    txtPrimerApellido.Text = dr["PrimerApellido"].ToString();
                    txtSegundoApellido.Text = dr["SegundoApellido"].ToString();
                    txtEdad.Text = dr["Edad"].ToString();
                    txtDireccion.Text = dr["Direccion"].ToString();

                    lblMensaje.Text = "Alumno localizado con éxito.";
                    lblMensaje.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblMensaje.Text = "No se encontró registro con ese código.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }
            }
        }

        protected void btnNew_Click(object sender, EventArgs e)
        {
            txtCodigoAlumno.Text = "";
            txtPrimerNombre.Text = "";
            txtSegundoNombre.Text = "";
            txtPrimerApellido.Text = "";
            txtSegundoApellido.Text = "";
            txtEdad.Text = "";
            txtDireccion.Text = "";
            lblMensaje.Text = "Formulario limpio listo para entrada.";
            lblMensaje.ForeColor = System.Drawing.Color.Blue;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            
            if (!ValidarCampos()) return;

           
            using (SqlConnection con = new SqlConnection(connString))
            {
                
                string query = "INSERT INTO Alumno (CodigoAlumno, PrimerNombre, SegundoNombre, PrimerApellido, SegundoApellido, Edad, Direccion) " +
                               "VALUES (@Codigo, @PPrimerNombre, @SegundoNombre, @PrimerApellido, @SegundoApellido, @Edad, @Direccion)";

                SqlCommand cmd = new SqlCommand(query, con);

             
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoAlumno.Text);
                cmd.Parameters.AddWithValue("@PPrimerNombre", string.IsNullOrEmpty(txtPrimerNombre.Text) ? DBNull.Value : (object)txtPrimerNombre.Text);
                cmd.Parameters.AddWithValue("@SegundoNombre", txtSegundoNombre.Text);
                cmd.Parameters.AddWithValue("@PrimerApellido", string.IsNullOrEmpty(txtPrimerApellido.Text) ? DBNull.Value : (object)txtPrimerApellido.Text);
                cmd.Parameters.AddWithValue("@SegundoApellido", txtSegundoApellido.Text);
                cmd.Parameters.AddWithValue("@Edad", string.IsNullOrEmpty(txtEdad.Text) ? DBNull.Value : (object)Convert.ToInt32(txtEdad.Text));
                cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(txtDireccion.Text) ? DBNull.Value : (object)txtDireccion.Text);

                con.Open();
                cmd.ExecuteNonQuery();

              
                lblMensaje.Text = "Registro guardado exitosamente en SQL Server.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;

               
                MostrarDatos();
            }
        }

        protected void btnUpdate_Click(object sender, EventArgs e)
        {
            if (!ValidarCampos()) return;

            
            using (SqlConnection con = new SqlConnection(connString))
            {
                string query = "UPDATE Alumno SET PrimerNombre=@PPrimerNombre, SegundoNombre=@SegundoNombre, " +
                               "PrimerApellido=@PrimerApellido, SegundoApellido=@SegundoApellido, Edad=@Edad, Direccion=@Direccion " +
                               "WHERE CodigoAlumno=@Codigo";

                SqlCommand cmd = new SqlCommand(query, con);

               
                cmd.Parameters.AddWithValue("@PPrimerNombre", string.IsNullOrEmpty(txtPrimerNombre.Text) ? DBNull.Value : (object)txtPrimerNombre.Text);
                cmd.Parameters.AddWithValue("@SegundoNombre", txtSegundoNombre.Text);
                cmd.Parameters.AddWithValue("@PrimerApellido", string.IsNullOrEmpty(txtPrimerApellido.Text) ? DBNull.Value : (object)txtPrimerApellido.Text);
                cmd.Parameters.AddWithValue("@SegundoApellido", txtSegundoApellido.Text);
                cmd.Parameters.AddWithValue("@Edad", string.IsNullOrEmpty(txtEdad.Text) ? DBNull.Value : (object)Convert.ToInt32(txtEdad.Text));
                cmd.Parameters.AddWithValue("@Direccion", string.IsNullOrEmpty(txtDireccion.Text) ? DBNull.Value : (object)txtDireccion.Text);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoAlumno.Text);

                con.Open();
                cmd.ExecuteNonQuery();

                lblMensaje.Text = "Información del Alumno actualizada.";
                lblMensaje.ForeColor = System.Drawing.Color.Green;
                MostrarDatos();
            }
        }

        protected void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtCodigoAlumno.Text))
            {
                lblMensaje.Text = "Error: Debes ingresar o buscar el Código del Alumno para poder eliminarlo.";
                lblMensaje.ForeColor = System.Drawing.Color.Red;
                return;
            }
            using (SqlConnection con = new SqlConnection(connString))
            {
               
                string query = "DELETE FROM Alumno WHERE CodigoAlumno = @Codigo";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Codigo", txtCodigoAlumno.Text);

                con.Open();
                int filasAfectadas = cmd.ExecuteNonQuery();

                if (filasAfectadas > 0)
                {
                    lblMensaje.Text = "Alumno eliminado del sistema exitosamente.";
                    lblMensaje.ForeColor = System.Drawing.Color.Orange;

                   
                    btnNew_Click(sender, e);
                }
                else
                {
                    lblMensaje.Text = "No se encontró ningún alumno con ese código para eliminar.";
                    lblMensaje.ForeColor = System.Drawing.Color.Red;
                }

                MostrarDatos();
            }
        }
      

        protected void btnShow_Click(object sender, EventArgs e)
        {
            MostrarDatos();
            lblMensaje.Text = "Tabla de Alumnos actualizada.";
            lblMensaje.ForeColor = System.Drawing.Color.Black;
        }
    }
}
