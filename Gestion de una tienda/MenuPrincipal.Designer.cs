namespace Gestion_de_una_tienda
{
    partial class MenuPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MenuPrincipal));
            textoMenuPrincipal = new Label();
            imageList1 = new ImageList(components);
            btmProveedores = new Button();
            button4 = new Button();
            button1 = new Button();
            button3 = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // textoMenuPrincipal
            // 
            textoMenuPrincipal.AutoSize = true;
            textoMenuPrincipal.Location = new Point(413, 9);
            textoMenuPrincipal.Name = "textoMenuPrincipal";
            textoMenuPrincipal.Size = new Size(216, 45);
            textoMenuPrincipal.TabIndex = 0;
            textoMenuPrincipal.Text = "MENU PRINCIPAL";
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "categorias.png");
            imageList1.Images.SetKeyName(1, "movimientos.png");
            imageList1.Images.SetKeyName(2, "productos.png");
            imageList1.Images.SetKeyName(3, "proveedores.png");
            imageList1.Images.SetKeyName(4, "salir.png");
            // 
            // btmProveedores
            // 
            btmProveedores.FlatStyle = FlatStyle.Flat;
            btmProveedores.ImageAlign = ContentAlignment.TopCenter;
            btmProveedores.ImageIndex = 3;
            btmProveedores.ImageList = imageList1;
            btmProveedores.Location = new Point(768, 67);
            btmProveedores.Name = "btmProveedores";
            btmProveedores.Size = new Size(204, 158);
            btmProveedores.TabIndex = 3;
            btmProveedores.Text = "PROVEEDORES";
            btmProveedores.TextAlign = ContentAlignment.BottomCenter;
            btmProveedores.UseVisualStyleBackColor = true;
            btmProveedores.Click += btmProveedores_Click;
            // 
            // button4
            // 
            button4.FlatStyle = FlatStyle.Flat;
            button4.ImageAlign = ContentAlignment.TopCenter;
            button4.ImageIndex = 1;
            button4.ImageList = imageList1;
            button4.Location = new Point(540, 67);
            button4.Name = "button4";
            button4.Size = new Size(204, 158);
            button4.TabIndex = 4;
            button4.Text = "MOVIMIENTOS";
            button4.TextAlign = ContentAlignment.BottomCenter;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.ImageAlign = ContentAlignment.TopCenter;
            button1.ImageIndex = 2;
            button1.ImageList = imageList1;
            button1.Location = new Point(93, 67);
            button1.Name = "button1";
            button1.Size = new Size(204, 158);
            button1.TabIndex = 5;
            button1.Text = "PRODUCTOS";
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.FlatStyle = FlatStyle.Flat;
            button3.ImageAlign = ContentAlignment.TopCenter;
            button3.ImageIndex = 0;
            button3.ImageList = imageList1;
            button3.Location = new Point(316, 67);
            button3.Name = "button3";
            button3.Size = new Size(204, 158);
            button3.TabIndex = 6;
            button3.Text = "CATEGORIAS";
            button3.TextAlign = ContentAlignment.BottomCenter;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Popup;
            button2.ImageAlign = ContentAlignment.TopCenter;
            button2.ImageIndex = 4;
            button2.ImageList = imageList1;
            button2.Location = new Point(445, 271);
            button2.Name = "button2";
            button2.Size = new Size(166, 151);
            button2.TabIndex = 7;
            button2.Text = "SALIR";
            button2.TextAlign = ContentAlignment.BottomCenter;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // MenuPrincipal
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1027, 452);
            Controls.Add(button2);
            Controls.Add(button3);
            Controls.Add(button1);
            Controls.Add(button4);
            Controls.Add(btmProveedores);
            Controls.Add(textoMenuPrincipal);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Location = new Point(392, 355);
            Margin = new Padding(4, 6, 4, 6);
            Name = "MenuPrincipal";
            Text = "MenuPrincipal";
            Load += MenuPrincipal_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label textoMenuPrincipal;
        private ImageList imageList1;
        private Button btbProductos;
        private Button button2;
        private Button btmProveedores;
        private Button button4;
        private Button button1;
        private Button button3;
    }
}