namespace Gestion_de_una_tienda
{
    partial class Productos
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Productos));
            label1 = new Label();
            productosdgv = new DataGridView();
            label2 = new Label();
            codigotxt = new TextBox();
            label3 = new Label();
            nombreproductotxt = new TextBox();
            label4 = new Label();
            categoriacmb = new ComboBox();
            label5 = new Label();
            preciotxt = new TextBox();
            label6 = new Label();
            cantidadnum = new NumericUpDown();
            label7 = new Label();
            proveedorcmb = new ComboBox();
            btnRegistrar = new Button();
            imageList1 = new ImageList(components);
            btnEliminar = new Button();
            btnRegresar = new Button();
            btnActualizar = new Button();
            ((System.ComponentModel.ISupportInitialize)productosdgv).BeginInit();
            ((System.ComponentModel.ISupportInitialize)cantidadnum).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(427, 45);
            label1.TabIndex = 0;
            label1.Text = "INFORMACIÓN DE LOS PRODUCTOS";
            // 
            // productosdgv
            // 
            productosdgv.BackgroundColor = SystemColors.ActiveBorder;
            productosdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            productosdgv.Location = new Point(12, 311);
            productosdgv.Name = "productosdgv";
            productosdgv.RowHeadersWidth = 51;
            productosdgv.Size = new Size(1054, 284);
            productosdgv.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 45);
            label2.Name = "label2";
            label2.Size = new Size(125, 45);
            label2.TabIndex = 2;
            label2.Text = "CODIGO:";
            // 
            // codigotxt
            // 
            codigotxt.BackColor = SystemColors.ActiveBorder;
            codigotxt.ForeColor = Color.Black;
            codigotxt.Location = new Point(12, 83);
            codigotxt.Name = "codigotxt";
            codigotxt.Size = new Size(315, 43);
            codigotxt.TabIndex = 3;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 129);
            label3.Name = "label3";
            label3.Size = new Size(315, 45);
            label3.TabIndex = 4;
            label3.Text = "NOMBRE DEL PRODUCTO:";
            // 
            // nombreproductotxt
            // 
            nombreproductotxt.BackColor = SystemColors.ActiveBorder;
            nombreproductotxt.ForeColor = Color.Black;
            nombreproductotxt.Location = new Point(12, 162);
            nombreproductotxt.Name = "nombreproductotxt";
            nombreproductotxt.Size = new Size(315, 43);
            nombreproductotxt.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 208);
            label4.Name = "label4";
            label4.Size = new Size(164, 45);
            label4.TabIndex = 6;
            label4.Text = "CATEGORIA:";
            // 
            // categoriacmb
            // 
            categoriacmb.BackColor = SystemColors.ActiveBorder;
            categoriacmb.ForeColor = Color.Black;
            categoriacmb.Location = new Point(12, 239);
            categoriacmb.Name = "categoriacmb";
            categoriacmb.Size = new Size(315, 51);
            categoriacmb.TabIndex = 7;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(357, 45);
            label5.Name = "label5";
            label5.Size = new Size(112, 45);
            label5.TabIndex = 8;
            label5.Text = "PRECIO:";
            // 
            // preciotxt
            // 
            preciotxt.BackColor = SystemColors.ActiveBorder;
            preciotxt.ForeColor = Color.Black;
            preciotxt.Location = new Point(357, 83);
            preciotxt.Name = "preciotxt";
            preciotxt.Size = new Size(317, 43);
            preciotxt.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(357, 129);
            label6.Name = "label6";
            label6.Size = new Size(152, 45);
            label6.TabIndex = 10;
            label6.Text = "CANTIDAD:";
            // 
            // cantidadnum
            // 
            cantidadnum.BackColor = SystemColors.ActiveBorder;
            cantidadnum.ForeColor = Color.Black;
            cantidadnum.Location = new Point(357, 162);
            cantidadnum.Name = "cantidadnum";
            cantidadnum.Size = new Size(317, 43);
            cantidadnum.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(359, 208);
            label7.Name = "label7";
            label7.Size = new Size(169, 45);
            label7.TabIndex = 12;
            label7.Text = "PROVEEDOR:";
            // 
            // proveedorcmb
            // 
            proveedorcmb.BackColor = SystemColors.ActiveBorder;
            proveedorcmb.ForeColor = Color.Black;
            proveedorcmb.Location = new Point(359, 239);
            proveedorcmb.Name = "proveedorcmb";
            proveedorcmb.Size = new Size(315, 51);
            proveedorcmb.TabIndex = 13;
            // 
            // btnRegistrar
            // 
            btnRegistrar.ForeColor = SystemColors.ButtonFace;
            btnRegistrar.ImageIndex = 0;
            btnRegistrar.ImageList = imageList1;
            btnRegistrar.Location = new Point(751, 58);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(122, 115);
            btnRegistrar.TabIndex = 14;
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Registrar.png");
            imageList1.Images.SetKeyName(1, "Regresar.png");
            imageList1.Images.SetKeyName(2, "boton-eliminar.png");
            imageList1.Images.SetKeyName(3, "actualizar.png");
            // 
            // btnEliminar
            // 
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.ImageIndex = 2;
            btnEliminar.ImageList = imageList1;
            btnEliminar.Location = new Point(751, 192);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(122, 116);
            btnEliminar.TabIndex = 15;
            btnEliminar.UseVisualStyleBackColor = true;
            btnEliminar.Click += btnEliminar_Click_1;
            // 
            // btnRegresar
            // 
            btnRegresar.ForeColor = SystemColors.ButtonFace;
            btnRegresar.ImageIndex = 1;
            btnRegresar.ImageList = imageList1;
            btnRegresar.Location = new Point(908, 192);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(122, 116);
            btnRegresar.TabIndex = 16;
            btnRegresar.UseVisualStyleBackColor = true;
            // 
            // btnActualizar
            // 
            btnActualizar.ForeColor = SystemColors.ButtonFace;
            btnActualizar.ImageIndex = 3;
            btnActualizar.ImageList = imageList1;
            btnActualizar.Location = new Point(908, 58);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(122, 116);
            btnActualizar.TabIndex = 17;
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // Productos
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1078, 598);
            Controls.Add(btnActualizar);
            Controls.Add(btnRegresar);
            Controls.Add(btnEliminar);
            Controls.Add(btnRegistrar);
            Controls.Add(proveedorcmb);
            Controls.Add(label7);
            Controls.Add(cantidadnum);
            Controls.Add(label6);
            Controls.Add(preciotxt);
            Controls.Add(label5);
            Controls.Add(categoriacmb);
            Controls.Add(label4);
            Controls.Add(nombreproductotxt);
            Controls.Add(label3);
            Controls.Add(codigotxt);
            Controls.Add(label2);
            Controls.Add(productosdgv);
            Controls.Add(label1);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 6, 4, 6);
            Name = "Productos";
            Text = "Productos";
            Load += Productos_Load;
            ((System.ComponentModel.ISupportInitialize)productosdgv).EndInit();
            ((System.ComponentModel.ISupportInitialize)cantidadnum).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView productosdgv;
        private Label label2;
        private TextBox codigotxt;
        private Label label3;
        private TextBox nombreproductotxt;
        private Label label4;
        private ComboBox categoriacmb;
        private Label label5;
        private TextBox preciotxt;
        private Label label6;
        private NumericUpDown cantidadnum;
        private Label label7;
        private ComboBox proveedorcmb;
        private Button btnRegistrar;
        private Button btnEliminar;
        private Button btnRegresar;
        private ImageList imageList1;
        private Button btnActualizar;
    }
}