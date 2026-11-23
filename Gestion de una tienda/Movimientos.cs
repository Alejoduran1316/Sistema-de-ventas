using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Gestion_de_una_tienda
{
    public partial class Movimientos : Form
    {
        private string conexion = "Server=HP_ALEJO\\SQLEXPRESS; Database=Inventario; Integrated Security=true;TrustServerCertificate=true;";

        private int idUsuarioActual;
        public Movimientos(int idUsuarioActual)
        {
            InitializeComponent();

            this.idUsuarioActual = idUsuarioActual;
        }

        private void Movimientos_Load(object sender, EventArgs e)
        {
            textBox2.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            textBox2.ReadOnly = true;

            CargarProductos();
            MostrarMovimientos();
        }

        private void CargarProductos()
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string consulta = @"SELECT IdProductos, NombreProducto FROM Productos ORDER BY NombreProducto";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, con);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                comboBox1.DataSource = tabla;
                comboBox1.DisplayMember = "NombreProducto";
                comboBox1.ValueMember = "IdProductos";
                comboBox1.SelectedIndex = -1; 
            }
        }

        private void MostrarMovimientos()
        {
            using (SqlConnection con = new SqlConnection(conexion))
            {
                string consulta = @"SELECT M.IdMovimiento, P.NombreProducto AS Producto, M.TipoMovimiento, M.Cantidad, M.FechaMovimiento, U.Usuario FROM Movimientos M INNER JOIN Productos P ON M.IdProducto = P.IdProductos INNER JOIN Usuarios U ON M.IdUsuario = U.IdUsuario ORDER BY M.FechaMovimiento DESC";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, con);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btmRegistrar_Click(object sender, EventArgs e)
        {

        }

        private void btmLimpiar_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        //Registrar movimiento
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Seleccione un producto.");
                return;
            }

            if (!int.TryParse(textBox1.Text.Trim(), out int cantidad) || cantidad <= 0)
            {
                MessageBox.Show("Ingrese una cantidad válida mayor que 0.");
                return;
            }

            if (!radioButton1.Checked && !radioButton2.Checked)
            {
                MessageBox.Show("Seleccione un tipo de movimiento.");
                return;
            }

            int idProducto = Convert.ToInt32(comboBox1.SelectedValue);

            string tipoMovimiento = radioButton1.Checked ? "Entrada" : "Salida";

            using (SqlConnection con = new SqlConnection(conexion))
            {
                con.Open();

                using (SqlTransaction transaction = con.BeginTransaction())
                {
                    try
                    {
                        //Consultar el stock actual del producto
                        string consultaStock = @"SELECT Cantidad FROM Productos WITH (UPDLOCK, ROWLOCK) WHERE IdProductos = @idProducto";

                        int existencia;

                        using (SqlCommand cmd = new SqlCommand(consultaStock, con, transaction))
                        {
                            cmd.Parameters.Add("@idProducto",
                                SqlDbType.Int).Value = idProducto;

                            object resultado = cmd.ExecuteScalar();

                            if (resultado == null)
                            {
                                throw new Exception("El producto no existe.");
                            }

                            existencia = Convert.ToInt32(resultado);
                        }

                        //comprobar si hay suficiente stock para una salida
                        if (tipoMovimiento == "Salida" && cantidad > existencia)
                        {
                            transaction.Rollback();

                            MessageBox.Show(
                                "No hay suficientes unidades disponibles.\n" +
                                "Existencias actuales: " + existencia
                            );

                            return;
                        }

                        //Actualizar inventario
                        string actualizar = tipoMovimiento == "Entrada" ? @"UPDATE Productos SET Cantidad = Cantidad + @cantidad WHERE IdProductos = @idProducto" : @"UPDATE Productos SET Cantidad = Cantidad - @cantidad WHERE IdProductos = @idProducto";

                        using (SqlCommand cmd = new SqlCommand(actualizar, con, transaction))
                        {
                            cmd.Parameters.Add("@cantidad",
                                SqlDbType.Int).Value = cantidad;

                            cmd.Parameters.Add("@idProducto",
                                SqlDbType.Int).Value = idProducto;

                            cmd.ExecuteNonQuery();
                        }

                        //Guardar historial del movimiento
                        string insertar = @"INSERT INTO Movimientos (IdProducto, TipoMovimiento, Cantidad, IdUsuario) VALUES (@idProducto, @tipo, @cantidad, @idUsuario)";

                        using (SqlCommand cmd = new SqlCommand(insertar, con, transaction))
                        {
                            cmd.Parameters.Add("@idProducto", SqlDbType.Int).Value = idProducto;

                            cmd.Parameters.Add("@tipo", SqlDbType.VarChar, 20).Value = tipoMovimiento;

                            cmd.Parameters.Add("@cantidad", SqlDbType.Int).Value = cantidad;

                            cmd.Parameters.Add("@idUsuario", SqlDbType.Int).Value = idUsuarioActual;

                            cmd.ExecuteNonQuery();
                        }

                        //Confirmación operaciones
                        transaction.Commit();

                        MessageBox.Show("Movimiento de " + tipoMovimiento + " registrado correctamente.", "Registrado exitosamente", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        try
                        {
                            transaction.Rollback();
                        }
                        catch
                        {
                            //LA transacción puede finalizar
                        }

                        MessageBox.Show("Error al registrar el movimiento: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                        return;
                    }
                }
            }

            LimpiarCampos();
            MostrarMovimientos();
            CargarProductos();
        }


        //Limpiar los campos
        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        private void LimpiarCampos()
        {
            comboBox1.SelectedIndex = -1;
            textBox1.Clear();

            radioButton1.Checked = false;
            radioButton2.Checked = false;

            textBox2.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        }

        //Regresar al menu principal
        private void btmRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
