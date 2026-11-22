using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Gestion_de_una_tienda
{
    public partial class Proveedores : Form
    {
        //conexion a la base de datos
        private string conexion =@"Server=HP_ALEJO\SQLEXPRESS;Database=Inventario;Integrated Security=True;TrustServerCertificate=True;";

        public Proveedores()
        {
            InitializeComponent();

            //Asociar los eventos
            btnRegistrar.Click += btnregistrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnregresar.Click += Btnregresar_Click;

            proveedoresdgv.CellClick += proveedoresdgv_CellClick;
        }

        //Abrir el formulario de registro de proveedores
        private void Proveedores_Load(object sender, EventArgs e)
        {
            direcciontxt.Multiline = true;

            CargarProveedores();
            LimpiarCampos();
        }

        //Cargar los proveedores en el DataGridView
        private void CargarProveedores()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta = @"select Idproveedores, NombreProveedor, Telefono, Direccion from Proveedores";

                    SqlDataAdapter adaptador = new SqlDataAdapter(consulta, con);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    proveedoresdgv.DataSource = tabla;

                    proveedoresdgv.ReadOnly = true;
                    proveedoresdgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

                    proveedoresdgv.MultiSelect = false;
                    proveedoresdgv.AllowUserToAddRows = false;

                    proveedoresdgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }   
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar los proveedores: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //Boton de registrar proveedor
        private void btnregistrar_Click(object sender, EventArgs e)
        {
            string nombre = nombreproveedortxt.Text.Trim();
            string telefono = telefonotxt.Text.Trim();
            string direccion = direcciontxt.Text.Trim();

            //Validacion de campos
            if (nombre == "" || telefono == "" || direccion == "")
            {
                MessageBox.Show(
                    "Por favor, complete todos los campos.",
                    "Campos incompletos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (nombre.Length > 20)
            {
                MessageBox.Show(
                    "El nombre del proveedor no puede superar los 20 caracteres.",
                    "Nombre demasiado largo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (telefono.Length > 20 || direccion.Length > 150)
            {
                MessageBox.Show(
                    "El teléfono admite hasta 20 caracteres y la dirección hasta 150.",
                    "Datos demasiado largos",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta = @"
                        INSERT INTO Proveedores
                        (NombreProveedor, Telefono, Direccion)
                        VALUES
                        (@nombre, @telefono, @direccion)";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.Add("@nombre",
                            SqlDbType.VarChar, 20).Value = nombre;

                        cmd.Parameters.Add("@telefono",
                            SqlDbType.VarChar, 20).Value = telefono;

                        cmd.Parameters.Add("@direccion",
                            SqlDbType.VarChar, 150).Value = direccion;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Proveedor registrado exitosamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                CargarProveedores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al registrar el proveedor: " + ex.Message,
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        //Seleccion del proveedor de la tabla
        private void proveedoresdgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila = proveedoresdgv.Rows[e.RowIndex];

                nombreproveedortxt.Text = fila.Cells["NombreProveedor"].Value.ToString();

                telefonotxt.Text = fila.Cells["Telefono"].Value.ToString();

                direcciontxt.Text = fila.Cells["Direccion"].Value.ToString();
            }
        }

        //Boton de actualizar / recargar
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            CargarProveedores();

            MessageBox.Show(
                "Campos limpiados y proveedores recargados.",
                "Actualización correcta",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        //Boton eliminar
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (proveedoresdgv.CurrentRow == null ||
                proveedoresdgv.CurrentRow.IsNewRow)
            {
                MessageBox.Show(
                    "Seleccione un proveedor de la tabla.",
                    "Aviso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            int idProveedor = Convert.ToInt32(
                proveedoresdgv.CurrentRow.Cells["Idproveedores"].Value
            );

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este proveedor?",
                "Confirmar eliminacion",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(conexion))
                    {
                        con.Open();

                        string consulta = @"
                            DELETE FROM Proveedores
                            WHERE Idproveedores = @id";

                        using (SqlCommand cmd =
                            new SqlCommand(consulta, con))
                        {
                            cmd.Parameters.Add("@id",
                                SqlDbType.Int).Value = idProveedor;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show(
                        "Proveedor eliminado correctamente.",
                        "Eliminacion exitosa",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    LimpiarCampos();
                    CargarProveedores();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Error al eliminar el proveedor: " + ex.Message,
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                }

            }
        }

        //Limpiar campos
        private void LimpiarCampos()
        {
            nombreproveedortxt.Clear();
            telefonotxt.Clear();
            direcciontxt.Clear();

            proveedoresdgv.ClearSelection();

            nombreproveedortxt.Focus();
        }

        //Boton regresar
        private void Btnregresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
