namespace Gestion_de_una_tienda
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            textGestionTienda = new Label();
            textInicioSesion = new Label();
            textUsuario = new Label();
            textClave = new Label();
            Clavetxt = new TextBox();
            btnIngresar = new Button();
            imageList1 = new ImageList(components);
            usuariotxt = new TextBox();
            SuspendLayout();
            // 
            // textGestionTienda
            // 
            textGestionTienda.AutoSize = true;
            textGestionTienda.Location = new Point(343, 9);
            textGestionTienda.Margin = new Padding(4, 0, 4, 0);
            textGestionTienda.Name = "textGestionTienda";
            textGestionTienda.Size = new Size(295, 45);
            textGestionTienda.TabIndex = 0;
            textGestionTienda.Text = "GESTIÓN DE LA TIENDA:";
            // 
            // textInicioSesion
            // 
            textInicioSesion.AutoSize = true;
            textInicioSesion.Location = new Point(286, 87);
            textInicioSesion.Name = "textInicioSesion";
            textInicioSesion.Size = new Size(389, 45);
            textInicioSesion.TabIndex = 1;
            textInicioSesion.Text = "INICIE SESION CON SU USUARIO:";
            // 
            // textUsuario
            // 
            textUsuario.AutoSize = true;
            textUsuario.Location = new Point(413, 150);
            textUsuario.Name = "textUsuario";
            textUsuario.Size = new Size(130, 45);
            textUsuario.TabIndex = 2;
            textUsuario.Text = "USUARIO:";
            // 
            // textClave
            // 
            textClave.AutoSize = true;
            textClave.Location = new Point(430, 244);
            textClave.Name = "textClave";
            textClave.Size = new Size(102, 45);
            textClave.TabIndex = 4;
            textClave.Text = "CLAVE:";
            // 
            // Clavetxt
            // 
            Clavetxt.BackColor = SystemColors.ControlDark;
            Clavetxt.Location = new Point(413, 292);
            Clavetxt.Name = "Clavetxt";
            Clavetxt.PasswordChar = '*';
            Clavetxt.Size = new Size(130, 43);
            Clavetxt.TabIndex = 5;
            Clavetxt.TextChanged += Clavetxt_TextChanged;
            // 
            // btnIngresar
            // 
            btnIngresar.FlatStyle = FlatStyle.Flat;
            btnIngresar.ImageAlign = ContentAlignment.TopCenter;
            btnIngresar.ImageIndex = 0;
            btnIngresar.ImageList = imageList1;
            btnIngresar.Location = new Point(392, 355);
            btnIngresar.Name = "btnIngresar";
            btnIngresar.Size = new Size(173, 149);
            btnIngresar.TabIndex = 6;
            btnIngresar.Text = "INGRESAR";
            btnIngresar.TextAlign = ContentAlignment.BottomCenter;
            btnIngresar.UseVisualStyleBackColor = true;
            btnIngresar.Click += btnIngresar_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "INGRESAR.png");
            // 
            // usuariotxt
            // 
            usuariotxt.BackColor = SystemColors.ControlDark;
            usuariotxt.Location = new Point(413, 198);
            usuariotxt.Name = "usuariotxt";
            usuariotxt.Size = new Size(130, 43);
            usuariotxt.TabIndex = 7;
            usuariotxt.TextChanged += usuariotxt_TextChanged;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(968, 541);
            Controls.Add(usuariotxt);
            Controls.Add(btnIngresar);
            Controls.Add(Clavetxt);
            Controls.Add(textClave);
            Controls.Add(textUsuario);
            Controls.Add(textInicioSesion);
            Controls.Add(textGestionTienda);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 6, 4, 6);
            Name = "Form1";
            Text = "LOGIN";
            Load += Form1_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label textGestionTienda;
        private Label textInicioSesion;
        private Label textUsuario;
        private TextBox textBox1;
        private Label textClave;
        private TextBox Clavetxt;
        private Button btnIngresar;
        private ImageList imageList1;
        private TextBox usuariotxt;
    }
}
