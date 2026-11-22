using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Gestion_de_una_tienda
{
    public partial class Categorias : Form
    {
        private string conexion = @"Server=HP_ALEJO\SQLEXPRESS;Database=Inventario;Integrated Security=True;TrustServerCertificate=True;";

        public Categorias()
        {
            InitializeComponent();
            button1.Click += button1_Click;
            button2.Click += button2_Click;
            button3.Click += button3_Click;
            btnRegresar.Click += BtnRegresar_Click;

            this.Load += Categorias_Load;
        }

        private void Categorias_Load(object sender, EventArgs e)
        {
            MostrarCategorias();
            CargarIds();
        }

        private void MostrarCategorias()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string consulta = "select IdCategoria, Nombrecategoria from Categorias";

                SqlDataAdapter adaptador = new SqlDataAdapter(consulta, conn);

                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);

                dataGridView1.DataSource = tabla;

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

                dataGridView1.Columns["IdCategoria"].FillWeight = 50;
                dataGridView1.Columns["Nombrecategoria"].FillWeight = 50;
            }
        }

        private void CargarIds()
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string consulta = "select IdCategoria from Categorias";
                SqlCommand comando = new SqlCommand(consulta, conn);

                conn.Open();
                SqlDataReader lector = comando.ExecuteReader();

                comboBox1.Items.Clear();
                while (lector.Read())
                {
                    comboBox1.Items.Add(lector["IdCategoria"].ToString());
                }

                lector.Close();
            }
        }



        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        //Buscar la categoria por ID y mostrarla en el DataGridView
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Selecciona un ID de categoria.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string consulta = "select Idcategoria, Nombrecategoria from Categorias where IdCategoria = @id"; ;

                SqlCommand comando = new SqlCommand(consulta, conn);

                comando.Parameters.AddWithValue("@id", comboBox1.SelectedItem.ToString());

               SqlDataAdapter adaptador = new SqlDataAdapter(comando);
                DataTable tabla = new DataTable();
                adaptador.Fill(tabla);
                dataGridView1.DataSource = tabla;
            }
        }


        //Agregar una nueva categoria
        private void button2_Click(object sender, EventArgs e)
        {
            string nombre = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(nombre))
            {
                MessageBox.Show("Escribe el nombre de la categoría");
                return;
            }

            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                //Comprobar si existe
                string verificar = "Select count(*) from categorias where Nombrecategoria = @nombre";

                SqlCommand comprobar = new SqlCommand(verificar, conn);
                comprobar.Parameters.AddWithValue("@nombre", nombre);

                int existe = (int)comprobar.ExecuteScalar();

                if (existe > 0)
                {
                    MessageBox.Show("La categoría ya existe.");
                    return;
                }

                //Insertar categoría
                string consulta = "Insert into Categorias (Nombrecategoria) values (@nombre)";

                SqlCommand comando = new SqlCommand(consulta, conn);
                comando.Parameters.AddWithValue("@nombre", nombre);

                comando.ExecuteNonQuery();

                MessageBox.Show("Categoría agregada correctamente.");
                textBox1.Clear();
            }

            MostrarCategorias();
            CargarIds();
        }


        private void button3_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null)
            {
                MessageBox.Show("Seleccione una categoría de la tabla.");
                return;
            }

            int idCategoria = Convert.ToInt32(
                dataGridView1.CurrentRow.Cells["IdCategoria"].Value
            );

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de eliminar esta categoría?",
                "Confirmar eliminación",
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
                            "DELETE FROM Categorias WHERE IdCategoria = @id";

                        using (SqlCommand cmd =
                            new SqlCommand(consulta, con))
                        {
                            cmd.Parameters.Add("@id",
                                SqlDbType.Int).Value = idCategoria;

                            cmd.ExecuteNonQuery();
                        }
                    }

                    MessageBox.Show("Categoría eliminada correctamente.");

                    textBox1.Clear();
                    MostrarCategorias();
                    CargarIds();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show(
                        "No se pudo eliminar la categoría. Puede estar relacionada con productos.\n"
                        + ex.Message,
                        "Error al eliminar",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning
                    );
                }
            }
        }

        private void BtnRegresar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
