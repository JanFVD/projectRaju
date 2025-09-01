namespace InventarioRaju.UI
{
    partial class ProductoUI_Detalle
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
            btnCancel = new Button();
            btnOK = new Button();
            label6 = new Label();
            txtNombre = new TextBox();
            lblID = new Label();
            label1 = new Label();
            chkStatus = new CheckBox();
            cboCategoria = new ComboBox();
            label2 = new Label();
            txtSerie = new TextBox();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtStock = new TextBox();
            cboMarca = new ComboBox();
            cboUbicacion = new ComboBox();
            label7 = new Label();
            label8 = new Label();
            cboMedida = new ComboBox();
            label9 = new Label();
            cmbProveedor = new ComboBox();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(866, 574);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(214, 65);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(624, 574);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(214, 65);
            btnOK.TabIndex = 26;
            btnOK.Text = "GUARDAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(258, 166);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 25;
            label6.Text = "NOMBRE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(405, 160);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 31);
            txtNombre.TabIndex = 23;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(470, 25);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(324, 45);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 21;
            label1.Text = "ID:";
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.Location = new Point(883, 65);
            chkStatus.Name = "chkStatus";
            chkStatus.Size = new Size(104, 29);
            chkStatus.TabIndex = 24;
            chkStatus.Text = "ESTADO";
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // cboCategoria
            // 
            cboCategoria.FormattingEnabled = true;
            cboCategoria.Location = new Point(405, 279);
            cboCategoria.Name = "cboCategoria";
            cboCategoria.Size = new Size(182, 33);
            cboCategoria.TabIndex = 28;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(320, 111);
            label2.Name = "label2";
            label2.Size = new Size(60, 25);
            label2.TabIndex = 29;
            label2.Text = "SERIE:";
            // 
            // txtSerie
            // 
            txtSerie.Location = new Point(411, 108);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(176, 31);
            txtSerie.TabIndex = 30;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(264, 287);
            label3.Name = "label3";
            label3.Size = new Size(110, 25);
            label3.TabIndex = 32;
            label3.Text = "CATEGORIA:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(265, 345);
            label4.Name = "label4";
            label4.Size = new Size(109, 25);
            label4.TabIndex = 34;
            label4.Text = "UBICACION:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(269, 451);
            label5.Name = "label5";
            label5.Size = new Size(69, 25);
            label5.TabIndex = 36;
            label5.Text = "STOCK:";
            // 
            // txtStock
            // 
            txtStock.Location = new Point(396, 445);
            txtStock.Name = "txtStock";
            txtStock.Size = new Size(191, 31);
            txtStock.TabIndex = 35;
            // 
            // cboMarca
            // 
            cboMarca.FormattingEnabled = true;
            cboMarca.Location = new Point(405, 215);
            cboMarca.Name = "cboMarca";
            cboMarca.Size = new Size(182, 33);
            cboMarca.TabIndex = 37;
            // 
            // cboUbicacion
            // 
            cboUbicacion.FormattingEnabled = true;
            cboUbicacion.Location = new Point(405, 345);
            cboUbicacion.Name = "cboUbicacion";
            cboUbicacion.Size = new Size(182, 33);
            cboUbicacion.TabIndex = 38;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(269, 218);
            label7.Name = "label7";
            label7.Size = new Size(78, 25);
            label7.TabIndex = 39;
            label7.Text = "MARCA:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(268, 396);
            label8.Name = "label8";
            label8.Size = new Size(84, 25);
            label8.TabIndex = 40;
            label8.Text = "MEDIDA:";
            // 
            // cboMedida
            // 
            cboMedida.FormattingEnabled = true;
            cboMedida.Location = new Point(405, 396);
            cboMedida.Name = "cboMedida";
            cboMedida.Size = new Size(182, 33);
            cboMedida.TabIndex = 41;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(269, 495);
            label9.Name = "label9";
            label9.Size = new Size(118, 25);
            label9.TabIndex = 42;
            label9.Text = "PROVEEDOR:";
            // 
            // cmbProveedor
            // 
            cmbProveedor.FormattingEnabled = true;
            cmbProveedor.Location = new Point(405, 492);
            cmbProveedor.Name = "cmbProveedor";
            cmbProveedor.Size = new Size(182, 33);
            cmbProveedor.TabIndex = 43;
            // 
            // ProductoUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1265, 682);
            Controls.Add(cmbProveedor);
            Controls.Add(label9);
            Controls.Add(cboMedida);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(cboUbicacion);
            Controls.Add(cboMarca);
            Controls.Add(label5);
            Controls.Add(txtStock);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(txtSerie);
            Controls.Add(label2);
            Controls.Add(cboCategoria);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(lblID);
            Controls.Add(label1);
            Controls.Add(chkStatus);
            Name = "ProductoUI_Detalle";
            Text = "ProductoUI_Detalle";
            Load += ProductoUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnOK;
        private Label label6;
        public TextBox txtNombre;
        public Label lblID;
        private Label label1;
        public CheckBox chkStatus;
        private Label label2;
        public TextBox txtSerie;
        private Label label3;
        private Label label4;
        private Label label5;
        public TextBox txtStock;
        private Label label7;
        private Label label8;
        private Label label9;
        public ComboBox cboCategoria;
        public ComboBox cboMarca;
        public ComboBox cboUbicacion;
        public ComboBox cboMedida;
        public ComboBox cmbProveedor;
    }
}