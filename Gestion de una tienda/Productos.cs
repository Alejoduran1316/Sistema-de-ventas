using System;
using System.Data;
using System.Globalization;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Gestion_de_una_tienda
{
    public partial class Productos : Form
    {
        // Conexion a SQL Server
        private string conexion =
            @"Server=HP_ALEJO\SQLEXPRESS;Database=Inventario;Integrated Security=True;TrustServerCertificate=True;";

        public Productos()
        {
            InitializeComponent();

            // Asociar eventos de los botones
            btnRegistrar.Click += btnRegistrar_Click;
            btnActualizar.Click += btnActualizar_Click;
            btnEliminar.Click += btnEliminar_Click;
            btnRegresar.Click += btnRegresar_Click;

            // Evento para seleccionar productos
            productosdgv.CellClick += productosdgv_CellClick;

            // Cargar datos al abrir el formulario
            this.Load += Productos_Load;
        }

        // AL ABRIR EL FORMULARIO
        private void Productos_Load(object sender, EventArgs e)
        {
            cantidadnum.Minimum = 0;

            CargarCategorias();
            CargarProveedores();
            CargarProductos();

            LimpiarCampos();
        }

        // CARGAR CATEGORIAS
        private void CargarCategorias()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta =
                        "SELECT IdCategoria, Nombrecategoria FROM Categorias";

                    SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, con);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    categoriacmb.DataSource = tabla;
                    categoriacmb.DisplayMember = "Nombrecategoria";
                    categoriacmb.ValueMember = "IdCategoria";
                    categoriacmb.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar categorias: " + ex.Message);
            }
        }

        // CARGAR PROVEEDORES
        private void CargarProveedores()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta =
                        "SELECT Idproveedores, NombreProveedor FROM Proveedores";

                    SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, con);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    proveedorcmb.DataSource = tabla;
                    proveedorcmb.DisplayMember = "NombreProveedor";
                    proveedorcmb.ValueMember = "Idproveedores";
                    proveedorcmb.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar proveedores: " + ex.Message);
            }
        }

        // CARGAR PRODUCTOS EN EL DATAGRIDVIEW
        private void CargarProductos()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    string consulta = @"
                        SELECT
                            P.IdProductos,
                            P.Codigo,
                            P.NombreProducto,
                            P.Precio,
                            P.Cantidad,
                            C.Nombrecategoria AS Categoria,
                            PR.NombreProveedor AS Proveedor
                        FROM Productos P
                        INNER JOIN Categorias C
                            ON P.IdCategoria = C.IdCategoria
                        INNER JOIN Proveedores PR
                            ON P.IdProveedor = PR.Idproveedores";

                    SqlDataAdapter adaptador =
                        new SqlDataAdapter(consulta, con);

                    DataTable tabla = new DataTable();

                    adaptador.Fill(tabla);

                    productosdgv.DataSource = tabla;

                    // Ocultar el identificador interno
                    productosdgv.Columns["IdProductos"].Visible = false;

                    productosdgv.AutoSizeColumnsMode =
                        DataGridViewAutoSizeColumnsMode.Fill;

                    productosdgv.ReadOnly = true;
                    productosdgv.SelectionMode =
                        DataGridViewSelectionMode.FullRowSelect;

                    productosdgv.MultiSelect = false;
                    productosdgv.AllowUserToAddRows = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar productos: " + ex.Message);
            }
        }

        // BOTON REGISTRAR
        private void btnRegistrar_Click(object sender, EventArgs e)
        {
            string codigoProducto = codigotxt.Text.Trim();
            string nombreProducto = nombreproductotxt.Text.Trim();

            if (codigoProducto.Length == 0)
            {
                MessageBox.Show("Falta ingresar el código.");
                codigotxt.Focus();
                return;
            }

            if (nombreProducto.Length == 0)
            {
                MessageBox.Show("Falta ingresar el nombre del producto.");
                nombreproductotxt.Focus();
                return;
            }

            if (!decimal.TryParse(
                    preciotxt.Text.Trim(),
                    NumberStyles.Number,
                    CultureInfo.CurrentCulture,
                    out decimal precio) || precio < 0)
            {
                MessageBox.Show("Ingrese un precio válido y no negativo.");
                preciotxt.Focus();
                return;
            }

            if (categoriacmb.SelectedIndex == -1 ||
                categoriacmb.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar una categoría de la lista.");
                categoriacmb.Focus();
                return;
            }

            if (proveedorcmb.SelectedIndex == -1 ||
                proveedorcmb.SelectedValue == null)
            {
                MessageBox.Show("Debe seleccionar un proveedor de la lista.");
                proveedorcmb.Focus();
                return;
            }

            try
            {
                int idCategoria = Convert.ToInt32(categoriacmb.SelectedValue);
                int idProveedor = Convert.ToInt32(proveedorcmb.SelectedValue);
                int cantidad = Convert.ToInt32(cantidadnum.Value);

                using (SqlConnection con = new SqlConnection(conexion))
                {
                    con.Open();

                    const string consulta = @"
                        INSERT INTO Productos
                            (Codigo, NombreProducto, Precio, Cantidad, IdCategoria, IdProveedor)
                        VALUES
                            (@codigo, @nombre, @precio, @cantidad, @idCategoria, @idProveedor)";

                    using (SqlCommand cmd = new SqlCommand(consulta, con))
                    {
                        cmd.Parameters.Add("@codigo", SqlDbType.VarChar).Value = codigoProducto;
                        cmd.Parameters.Add("@nombre", SqlDbType.VarChar).Value = nombreProducto;
                        cmd.Parameters.Add("@precio", SqlDbType.Decimal).Value = precio;
                        cmd.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;
                        cmd.Parameters.Add("@idCategoria", SqlDbType.Int).Value = idCategoria;
                        cmd.Parameters.Add("@idProveedor", SqlDbType.Int).Value = idProveedor;

                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Producto agregado correctamente.",
                    "Registro exitoso",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LimpiarCampos();
                CargarProductos();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "No se pudo guardar el producto: " + ex.Message,
                    "Error al guardar",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // SELECCIONAR UN PRODUCTO DE LA TABLA
        private void productosdgv_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow fila =
                    productosdgv.Rows[e.RowIndex];

                codigotxt.Text =
                    fila.Cells["Codigo"].Value.ToString();

                nombreproductotxt.Text =
                    fila.Cells["NombreProducto"].Value.ToString();

                preciotxt.Text =
                    Convert.ToDecimal(
                        fila.Cells["Precio"].Value
                    ).ToString("0.00");

                cantidadnum.Value =
                    Convert.ToDecimal(
                        fila.Cells["Cantidad"].Value
                    );

                // Seleccionar categoria
                string categoria =
                    fila.Cells["Categoria"].Value.ToString();

                categoriacmb.Text = categoria;

                // Seleccionar proveedor
                string proveedor =
                    fila.Cells["Proveedor"].Value.ToString();

                proveedorcmb.Text = proveedor;
            }
        }

        // BOTON ACTUALIZAR / RECARGAR
        private void btnActualizar_Click(object sender, EventArgs e)
        {
            LimpiarCampos();

            CargarCategorias();
            CargarProveedores();
            CargarProductos();

            MessageBox.Show(
                "Los campos se limpiaron y el listado fue actualizado.",
                "Actualizacion",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information
            );
        }

        // BOTON ELIMINAR
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (productosdgv.CurrentRow == null)
            {
                MessageBox.Show("Seleccione un producto de la tabla.");
                return;
            }

            int idProducto = Convert.ToInt32(
                productosdgv.CurrentRow.Cells["IdProductos"].Value
            );

            DialogResult respuesta = MessageBox.Show(
                "¿Esta seguro de eliminar este producto?",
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

                        string consulta =
                            "DELETE FROM Productos WHERE IdProductos = @id";

                        using (SqlCommand cmd =
                            new SqlCommand(consulta, con))
                        {
                            cmd.Parameters.Add("@id",
                                SqlDbType.Int).Value = idProducto;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Producto eliminado correctamente.");

                    LimpiarCampos();
                    CargarProductos();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "No se pudo eliminar el producto. Puede estar relacionado con movimientos.\n"
                        + ex.Message,
                        "Error al eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }

        // LIMPIAR CAMPOS
        private void LimpiarCampos()
        {
            codigotxt.Clear();
            nombreproductotxt.Clear();
            preciotxt.Clear();

            cantidadnum.Value = 0;

            categoriacmb.SelectedIndex = -1;
            proveedorcmb.SelectedIndex = -1;

            productosdgv.ClearSelection();

            codigotxt.Focus();
        }

        // BOTON REGRESAR
        private void btnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {

        }
    }
}