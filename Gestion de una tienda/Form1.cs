using System;
using System.Linq.Expressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Gestion_de_una_tienda
{
    public partial class Form1 : Form
    {

        //Conexión a la base de datos
        private string conexion = "Server=HP_ALEJO\\SQLEXPRESS; Database=Inventario; Integrated Security=true;TrustServerCertificate=true;";
        


        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void usuariotxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void ClaveTxt_TextChanged(object sender, EventArgs e)
        {

        }

        //BOTON DE INGRESAR 
        private void btnIngresar_Click(object sender, EventArgs e)
        {
            string usuario = usuariotxt.Text.Trim();
            string clave = Clavetxt.Text;

            if (string.IsNullOrWhiteSpace(usuario) ||
                string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show(
                    "No ha ingresado nada, por favor, rellene los campos.",
                    "Campos vacíos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            try
            {
                int idUsuario;
                string rol;

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta = @"
                SELECT U.IdUsuario, R.NombreRol
                FROM Usuarios U
                INNER JOIN Roles R ON U.IdRol = R.IdRol
                WHERE U.Usuario = @usuario
                AND U.Contrasena = @contrasena";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.Add("@usuario",
                            System.Data.SqlDbType.VarChar).Value = usuario;

                        cmd.Parameters.Add("@contrasena",
                            System.Data.SqlDbType.VarChar).Value = clave;

                        using (SqlDataReader lector = cmd.ExecuteReader())
                        {
                            if (!lector.Read())
                            {
                                MessageBox.Show(
                                    "Tu usuario o contraseña son incorrectos.",
                                    "Acceso denegado",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Error
                                );
                                return;
                            }

                            idUsuario = Convert.ToInt32(lector["IdUsuario"]);
                            rol = lector["NombreRol"].ToString()!;
                        }
                    }
                }

                MessageBox.Show(
                    "Bienvenido " + usuario,
                    "Acceso permitido",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );

                MenuPrincipal menu = new MenuPrincipal(rol, idUsuario);

                this.Hide();
                menu.ShowDialog();
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al conectar con la base de datos: " + ex.Message,
                    "Error de conexión",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }


        private void Clavetxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
