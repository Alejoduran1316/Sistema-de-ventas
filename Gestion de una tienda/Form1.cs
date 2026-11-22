using System;
using System.Linq.Expressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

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
            //OBTENER LOS VALORES USUARIO Y CLAVE DEL FORMULARIO
            string usuario = usuariotxt.Text.Trim();
            string clave = Clavetxt.Text;

            //Este apartado es para comprovar que los campos no esten vacios 
            if (string.IsNullOrWhiteSpace(usuario) || string.IsNullOrWhiteSpace(clave))
            {
                MessageBox.Show("No a ingresado nada, porfavor, rellene los campos", "Campos vacios", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta = @"select R.NombreRol from Usuarios U inner join Roles R ON U.IdRol = R.IdRol where U.Usuario = @usuario and U.Contrasena = @contrasena";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.Add("@usuario", System.Data.SqlDbType.VarChar).Value = usuario;
                        cmd.Parameters.Add("@contrasena", System.Data.SqlDbType.VarChar).Value = clave;

                        object? resultado = cmd.ExecuteScalar();

                        if (resultado is not null)
                        {
                            string? rol = resultado.ToString();

                            if (string.IsNullOrWhiteSpace(rol))
                            {
                                MessageBox.Show("No se pudo obtener el rol del usuario.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                return;
                            }

                            MessageBox.Show(
                                "Bienvenido " + usuario, "Acceso permitido", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            //Se abre el menu principal dependiendo del rol del usuario
                            MenuPrincipal menu = new MenuPrincipal(rol);

                            this.Hide();

                            menu.ShowDialog();

                            this.Close();

                            //Aca se abre el menu principal donde dependera del usuario que ingrese
                        }
                        else
                        {
                            MessageBox.Show(
                                "Tu usuario o contraseña estan erroneos, revisa tus credenciales", "Acceso denegado", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar con la base de datos: " + ex.Message, "Error de conexión", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        

        private void Clavetxt_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
