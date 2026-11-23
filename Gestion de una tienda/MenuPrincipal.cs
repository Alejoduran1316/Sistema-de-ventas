using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestion_de_una_tienda
{
    partial class MenuPrincipal : Form
    {
        private int idUsuarioActual;

        public MenuPrincipal(string rol, int idUsuario)
        {
            InitializeComponent();

            idUsuarioActual = idUsuario;

            if (string.IsNullOrWhiteSpace(rol))
            {
                throw new ArgumentException("El rol no puede estar vacío.", nameof(rol));
            }

            //Esto comprueba el rol del usuario y habilita o deshabilita los botones según corresponda
            if (rol == "Admin")
            {
                btmProveedores.Visible = true;
            }
            else if (rol == "Empleado1")
            {
                btmProveedores.Visible = false;
            }
        }

        private void MenuPrincipal_Load(object sender, EventArgs e)
        {

        }

        private void btbProductos_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Productos formulario = new Productos();

            formulario.ShowDialog();
        }

        private void btmProveedores_Click(object sender, EventArgs e)
        {
            Proveedores ventana = new Proveedores();
            ventana.ShowDialog();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Categorias ventana = new Categorias();
            ventana.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Movimientos ventana = new Movimientos(idUsuarioActual);
            ventana.ShowDialog();
        }
    }
}
