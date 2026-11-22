namespace Gestion_de_una_tienda
{
    partial class Proveedores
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Proveedores));
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            nombreproveedortxt = new TextBox();
            label4 = new Label();
            telefonotxt = new TextBox();
            label5 = new Label();
            direcciontxt = new TextBox();
            btnRegistrar = new Button();
            imageList1 = new ImageList(components);
            btnActualizar = new Button();
            btnEliminar = new Button();
            btnregresar = new Button();
            proveedoresdgv = new DataGridView();
            ((System.ComponentModel.ISupportInitialize)proveedoresdgv).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 67);
            label1.Name = "label1";
            label1.Size = new Size(375, 45);
            label1.TabIndex = 0;
            label1.Text = "AGREGAR NUEVO PROVEEDOR:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Uighur", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(393, 9);
            label2.Name = "label2";
            label2.Size = new Size(404, 61);
            label2.TabIndex = 1;
            label2.Text = "LISTA DE PROVEEDORES";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 127);
            label3.Name = "label3";
            label3.Size = new Size(325, 45);
            label3.TabIndex = 2;
            label3.Text = "NOMBRE DEL PROVEEDOR:";
            // 
            // nombreproveedortxt
            // 
            nombreproveedortxt.BackColor = SystemColors.ActiveBorder;
            nombreproveedortxt.Location = new Point(12, 160);
            nombreproveedortxt.Name = "nombreproveedortxt";
            nombreproveedortxt.Size = new Size(325, 43);
            nombreproveedortxt.TabIndex = 3;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(393, 127);
            label4.Name = "label4";
            label4.Size = new Size(150, 45);
            label4.TabIndex = 4;
            label4.Text = "TELEFONO:";
            // 
            // telefonotxt
            // 
            telefonotxt.BackColor = SystemColors.ActiveBorder;
            telefonotxt.Location = new Point(393, 160);
            telefonotxt.Name = "telefonotxt";
            telefonotxt.Size = new Size(325, 43);
            telefonotxt.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(769, 127);
            label5.Name = "label5";
            label5.Size = new Size(160, 45);
            label5.TabIndex = 6;
            label5.Text = "DIRECCIÓN.";
            // 
            // direcciontxt
            // 
            direcciontxt.BackColor = SystemColors.ActiveBorder;
            direcciontxt.Location = new Point(769, 160);
            direcciontxt.Name = "direcciontxt";
            direcciontxt.Size = new Size(325, 43);
            direcciontxt.TabIndex = 7;
            // 
            // btnRegistrar
            // 
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.ForeColor = SystemColors.ButtonFace;
            btnRegistrar.ImageIndex = 1;
            btnRegistrar.ImageList = imageList1;
            btnRegistrar.Location = new Point(208, 209);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(129, 101);
            btnRegistrar.TabIndex = 8;
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "actualizar.png");
            imageList1.Images.SetKeyName(1, "agregar.png");
            imageList1.Images.SetKeyName(2, "boton-eliminar.png");
            imageList1.Images.SetKeyName(3, "Regresar.png");
            // 
            // btnActualizar
            // 
            btnActualizar.FlatStyle = FlatStyle.Flat;
            btnActualizar.ForeColor = SystemColors.ButtonFace;
            btnActualizar.ImageIndex = 0;
            btnActualizar.ImageList = imageList1;
            btnActualizar.Location = new Point(393, 209);
            btnActualizar.Name = "btnActualizar";
            btnActualizar.Size = new Size(129, 101);
            btnActualizar.TabIndex = 9;
            btnActualizar.UseVisualStyleBackColor = true;
            // 
            // btnEliminar
            // 
            btnEliminar.FlatStyle = FlatStyle.Flat;
            btnEliminar.ForeColor = SystemColors.ButtonFace;
            btnEliminar.ImageIndex = 2;
            btnEliminar.ImageList = imageList1;
            btnEliminar.Location = new Point(589, 209);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(129, 101);
            btnEliminar.TabIndex = 10;
            btnEliminar.UseVisualStyleBackColor = true;
            // 
            // btnregresar
            // 
            btnregresar.FlatStyle = FlatStyle.Flat;
            btnregresar.ForeColor = SystemColors.ButtonFace;
            btnregresar.ImageIndex = 3;
            btnregresar.ImageList = imageList1;
            btnregresar.Location = new Point(769, 209);
            btnregresar.Name = "btnregresar";
            btnregresar.Size = new Size(129, 101);
            btnregresar.TabIndex = 11;
            btnregresar.UseVisualStyleBackColor = true;
            // 
            // proveedoresdgv
            // 
            proveedoresdgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            proveedoresdgv.Location = new Point(12, 316);
            proveedoresdgv.Name = "proveedoresdgv";
            proveedoresdgv.RowHeadersWidth = 51;
            proveedoresdgv.Size = new Size(1132, 295);
            proveedoresdgv.TabIndex = 12;
            // 
            // Proveedores
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1156, 623);
            Controls.Add(proveedoresdgv);
            Controls.Add(btnregresar);
            Controls.Add(btnEliminar);
            Controls.Add(btnActualizar);
            Controls.Add(btnRegistrar);
            Controls.Add(direcciontxt);
            Controls.Add(label5);
            Controls.Add(telefonotxt);
            Controls.Add(label4);
            Controls.Add(nombreproveedortxt);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 6, 4, 6);
            Name = "Proveedores";
            Text = "Proveedores";
            Load += Proveedores_Load;
            ((System.ComponentModel.ISupportInitialize)proveedoresdgv).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox nombreproveedortxt;
        private Label label4;
        private TextBox telefonotxt;
        private Label label5;
        private TextBox direcciontxt;
        private Button btnRegistrar;
        private ImageList imageList1;
        private Button btnActualizar;
        private Button btnEliminar;
        private Button btnregresar;
        private DataGridView proveedoresdgv;
    }
}