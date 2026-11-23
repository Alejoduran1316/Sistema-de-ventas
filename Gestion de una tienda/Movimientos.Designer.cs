namespace Gestion_de_una_tienda
{
    partial class Movimientos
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Movimientos));
            dataGridView1 = new DataGridView();
            label1 = new Label();
            label2 = new Label();
            groupBox1 = new GroupBox();
            radioButton2 = new RadioButton();
            radioButton1 = new RadioButton();
            label3 = new Label();
            comboBox1 = new ComboBox();
            label4 = new Label();
            textBox1 = new TextBox();
            label5 = new Label();
            textBox2 = new TextBox();
            btmRegresar = new Button();
            imageList1 = new ImageList(components);
            button3 = new Button();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(13, 326);
            dataGridView1.Margin = new Padding(4, 6, 4, 6);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.Size = new Size(1019, 265);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Uighur", 28.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(314, -2);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(477, 61);
            label1.TabIndex = 1;
            label1.Text = "REGISTRO DE MOVIMIENTOS";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(388, 58);
            label2.Name = "label2";
            label2.Size = new Size(268, 45);
            label2.TabIndex = 2;
            label2.Text = "NUEVO MOVIMIENTO";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(radioButton2);
            groupBox1.Controls.Add(radioButton1);
            groupBox1.Location = new Point(41, 58);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(311, 209);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "TIPO DE MOVIMIENTO:";
            groupBox1.Enter += groupBox1_Enter;
            // 
            // radioButton2
            // 
            radioButton2.AutoSize = true;
            radioButton2.Location = new Point(6, 124);
            radioButton2.Name = "radioButton2";
            radioButton2.Size = new Size(124, 49);
            radioButton2.TabIndex = 1;
            radioButton2.TabStop = true;
            radioButton2.Text = "SALIDA";
            radioButton2.UseVisualStyleBackColor = true;
            radioButton2.CheckedChanged += radioButton2_CheckedChanged;
            // 
            // radioButton1
            // 
            radioButton1.AutoSize = true;
            radioButton1.Location = new Point(6, 69);
            radioButton1.Name = "radioButton1";
            radioButton1.Size = new Size(153, 49);
            radioButton1.TabIndex = 0;
            radioButton1.TabStop = true;
            radioButton1.Text = "ENTRADA";
            radioButton1.UseVisualStyleBackColor = true;
            radioButton1.CheckedChanged += radioButton1_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(445, 89);
            label3.Name = "label3";
            label3.Size = new Size(153, 45);
            label3.TabIndex = 4;
            label3.Text = "PRODUCTO";
            // 
            // comboBox1
            // 
            comboBox1.BackColor = SystemColors.ActiveBorder;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(388, 123);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(268, 51);
            comboBox1.TabIndex = 5;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(445, 167);
            label4.Name = "label4";
            label4.Size = new Size(146, 45);
            label4.TabIndex = 6;
            label4.Text = "CANTIDAD";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.ActiveBorder;
            textBox1.Location = new Point(388, 196);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(279, 43);
            textBox1.TabIndex = 7;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(476, 242);
            label5.Name = "label5";
            label5.Size = new Size(98, 45);
            label5.TabIndex = 8;
            label5.Text = "FECHA";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.ActiveBorder;
            textBox2.Location = new Point(388, 277);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(279, 43);
            textBox2.TabIndex = 9;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // btmRegresar
            // 
            btmRegresar.ImageIndex = 2;
            btmRegresar.ImageList = imageList1;
            btmRegresar.Location = new Point(798, 218);
            btmRegresar.Name = "btmRegresar";
            btmRegresar.Size = new Size(121, 109);
            btmRegresar.TabIndex = 12;
            btmRegresar.UseVisualStyleBackColor = true;
            btmRegresar.Click += btmRegresar_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "Limpiar.png");
            imageList1.Images.SetKeyName(1, "Registrar.png");
            imageList1.Images.SetKeyName(2, "Regresar.png");
            // 
            // button3
            // 
            button3.ImageIndex = 0;
            button3.ImageList = imageList1;
            button3.Location = new Point(798, 107);
            button3.Name = "button3";
            button3.Size = new Size(121, 105);
            button3.TabIndex = 13;
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.ImageIndex = 1;
            button4.ImageList = imageList1;
            button4.Location = new Point(798, -2);
            button4.Name = "button4";
            button4.Size = new Size(121, 105);
            button4.TabIndex = 14;
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // Movimientos
            // 
            AutoScaleDimensions = new SizeF(13F, 43F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1045, 599);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(textBox2);
            Controls.Add(label5);
            Controls.Add(textBox1);
            Controls.Add(comboBox1);
            Controls.Add(label3);
            Controls.Add(groupBox1);
            Controls.Add(label2);
            Controls.Add(dataGridView1);
            Controls.Add(label1);
            Controls.Add(label4);
            Controls.Add(btmRegresar);
            Font = new Font("Microsoft Uighur", 19.8000011F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Margin = new Padding(4, 6, 4, 6);
            Name = "Movimientos";
            Text = "Movimientos";
            Load += Movimientos_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label label1;
        private Label label2;
        private GroupBox groupBox1;
        private RadioButton radioButton2;
        private RadioButton radioButton1;
        private Label label3;
        private ComboBox comboBox1;
        private Label label4;
        private TextBox textBox1;
        private Label label5;
        private TextBox textBox2;
        private Button button1;
        private Button button2;
        private Button btmRegresar;
        private ImageList imageList1;
        private Button button3;
        private Button button4;
    }
}