namespace Gestion_de_una_tienda
{
    partial class Categorias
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Categorias));
            label1 = new Label();
            label2 = new Label();
            comboBox1 = new ComboBox();
            label3 = new Label();
            textBox1 = new TextBox();
            button1 = new Button();
            imageList1 = new ImageList(components);
            button2 = new Button();
            button3 = new Button();
            imageList2 = new ImageList(components);
            label4 = new Label();
            dataGridView1 = new DataGridView();
            btnRegresar = new Button();
            imageList3 = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(13, 9);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(679, 62);
            label1.TabIndex = 0;
            label1.Text = "REGISTRO DE LAS CATEGORIAS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 108);
            label2.Name = "label2";
            label2.Size = new Size(380, 45);
            label2.TabIndex = 1;
            label2.Text = "BUSCAR POR ID DE CATEGORIA:";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.ControlDark;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(13, 148);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(380, 51);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(462, 108);
            label3.Name = "label3";
            label3.Size = new Size(408, 45);
            label3.TabIndex = 4;
            label3.Text = "AGREGA UNA NUEVA CATEGORIA:";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ControlDark;
            textBox1.Location = new Point(462, 156);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(408, 43);
            textBox1.TabIndex = 5;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // button1
            // 
            button1.FlatStyle = FlatStyle.Flat;
            button1.ForeColor = Color.Cornsilk;
            button1.ImageIndex = 0;
            button1.ImageList = imageList1;
            button1.Location = new Point(399, 148);
            button1.Name = "button1";
            button1.Size = new Size(57, 51);
            button1.TabIndex = 6;
            button1.TextAlign = ContentAlignment.BottomCenter;
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "buscar.png");
            imageList1.Images.SetKeyName(1, "agregar.png");
            // 
            // button2
            // 
            button2.FlatStyle = FlatStyle.Flat;
            button2.ForeColor = SystemColors.ButtonFace;
            button2.ImageIndex = 1;
            button2.ImageList = imageList1;
            button2.Location = new Point(876, 148);
            button2.Name = "button2";
            button2.Size = new Size(57, 51);
            button2.TabIndex = 7;
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.ImageIndex = 0;
            button3.ImageList = imageList2;
            button3.Location = new Point(993, 44);
            button3.Name = "button3";
            button3.Size = new Size(71, 83);
            button3.TabIndex = 8;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "boton-eliminar.png");
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(895, 9);
            label4.Name = "label4";
            label4.Size = new Size(276, 45);
            label4.TabIndex = 9;
            label4.Text = "ELIMINAR CATEGORIA";
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 239);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1140, 312);
            dataGridView1.TabIndex = 10;
            // 
            // btnRegresar
            // 
            btnRegresar.ImageIndex = 0;
            btnRegresar.ImageList = imageList3;
            btnRegresar.Location = new Point(982, 133);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(105, 99);
            btnRegresar.TabIndex = 11;
            btnRegresar.UseVisualStyleBackColor = true;
            // 
            // imageList3
            // 
            imageList3.ColorDepth = ColorDepth.Depth32Bit;
            imageList3.ImageStream = (ImageListStreamer)resources.GetObject("imageList3.ImageStream");
            imageList3.TransparentColor = Color.Transparent;
            imageList3.Images.SetKeyName(0, "Regresar.png");
            // 
            // Categorias
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1164, 563);
            Controls.Add(btnRegresar);
            Controls.Add(button3);
            Controls.Add(dataGridView1);
            Controls.Add(label4);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 6, 4, 6);
            Name = "Categorias";
            Text = "Categorias";
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private Label label3;
        private TextBox textBox1;
        private Button button1;
        private ImageList imageList1;
        private Button button2;
        private Button button3;
        private ImageList imageList2;
        private Label label4;
        private DataGridView dataGridView1;
        private Button btnRegresar;
        private ImageList imageList3;
    }
}