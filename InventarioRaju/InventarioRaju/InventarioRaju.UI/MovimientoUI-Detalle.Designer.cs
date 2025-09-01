namespace InventarioRaju.UI
{
    partial class MovimientoUI_Detalle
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
            txtSerie = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnCancel = new Button();
            btnOK = new Button();
            lblID = new Label();
            label1 = new Label();
            label5 = new Label();
            label7 = new Label();
            label8 = new Label();
            label9 = new Label();
            txtPrecio = new TextBox();
            txtCantidad = new TextBox();
            cboTipoMovi = new ComboBox();
            cboProducto = new ComboBox();
            cboUsuario = new ComboBox();
            cboUbicacion = new ComboBox();
            dateTimefecha = new DateTimePicker();
            label10 = new Label();
            SuspendLayout();
            // 
            // txtSerie
            // 
            txtSerie.Location = new Point(260, 216);
            txtSerie.Name = "txtSerie";
            txtSerie.Size = new Size(238, 31);
            txtSerie.TabIndex = 59;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(104, 222);
            label4.Name = "label4";
            label4.Size = new Size(60, 25);
            label4.TabIndex = 56;
            label4.Text = "SERIE:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(99, 122);
            label3.Name = "label3";
            label3.Size = new Size(170, 25);
            label3.TabIndex = 55;
            label3.Text = "TIPO MOVIMIENTO:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(99, 177);
            label2.Name = "label2";
            label2.Size = new Size(92, 25);
            label2.TabIndex = 54;
            label2.Text = "USUARIO:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(554, 484);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 53;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(312, 484);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(195, 65);
            btnOK.TabIndex = 52;
            btnOK.Text = "ACEPTAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(269, 9);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 48;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(114, 16);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 47;
            label1.Text = "ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(99, 264);
            label5.Name = "label5";
            label5.Size = new Size(109, 25);
            label5.TabIndex = 60;
            label5.Text = "PRODUCTO:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(99, 302);
            label7.Name = "label7";
            label7.Size = new Size(104, 25);
            label7.TabIndex = 61;
            label7.Text = "CANTIDAD:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(99, 344);
            label8.Name = "label8";
            label8.Size = new Size(109, 25);
            label8.TabIndex = 62;
            label8.Text = "UBICACION:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(104, 389);
            label9.Name = "label9";
            label9.Size = new Size(76, 25);
            label9.TabIndex = 63;
            label9.Text = "PRECIO:";
            // 
            // txtPrecio
            // 
            txtPrecio.Location = new Point(260, 383);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(238, 31);
            txtPrecio.TabIndex = 64;
            // 
            // txtCantidad
            // 
            txtCantidad.Location = new Point(260, 296);
            txtCantidad.Name = "txtCantidad";
            txtCantidad.Size = new Size(238, 31);
            txtCantidad.TabIndex = 65;
            // 
            // cboTipoMovi
            // 
            cboTipoMovi.FormattingEnabled = true;
            cboTipoMovi.Location = new Point(282, 110);
            cboTipoMovi.Name = "cboTipoMovi";
            cboTipoMovi.Size = new Size(182, 33);
            cboTipoMovi.TabIndex = 66;
            // 
            // cboProducto
            // 
            cboProducto.FormattingEnabled = true;
            cboProducto.Location = new Point(282, 256);
            cboProducto.Name = "cboProducto";
            cboProducto.Size = new Size(182, 33);
            cboProducto.TabIndex = 67;
            // 
            // cboUsuario
            // 
            cboUsuario.FormattingEnabled = true;
            cboUsuario.Location = new Point(282, 169);
            cboUsuario.Name = "cboUsuario";
            cboUsuario.Size = new Size(182, 33);
            cboUsuario.TabIndex = 68;
            // 
            // cboUbicacion
            // 
            cboUbicacion.FormattingEnabled = true;
            cboUbicacion.Location = new Point(282, 344);
            cboUbicacion.Name = "cboUbicacion";
            cboUbicacion.Size = new Size(182, 33);
            cboUbicacion.TabIndex = 69;
            // 
            // dateTimefecha
            // 
            dateTimefecha.Location = new Point(653, 180);
            dateTimefecha.Name = "dateTimefecha";
            dateTimefecha.Size = new Size(300, 31);
            dateTimefecha.TabIndex = 70;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(554, 186);
            label10.Name = "label10";
            label10.Size = new Size(70, 25);
            label10.TabIndex = 71;
            label10.Text = "FECHA:";
            // 
            // MovimientoUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1153, 590);
            Controls.Add(label10);
            Controls.Add(dateTimefecha);
            Controls.Add(cboUbicacion);
            Controls.Add(cboUsuario);
            Controls.Add(cboProducto);
            Controls.Add(cboTipoMovi);
            Controls.Add(txtCantidad);
            Controls.Add(txtPrecio);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(txtSerie);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(lblID);
            Controls.Add(label1);
            Name = "MovimientoUI_Detalle";
            Text = "MovimientoUI_Detalle";
            Load += MovimientoUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public TextBox txtSerie;
        private Label label4;
        private Label label3;
        private Label label2;
        private Button btnCancel;
        private Button btnOK;
        public Label lblID;
        private Label label1;
        private Label label5;
        private Label label7;
        private Label label8;
        private Label label9;
        public TextBox txtPrecio;
        public TextBox txtCantidad;
        public ComboBox cboTipoMovi;
        public ComboBox cboProducto;
        public ComboBox cboUsuario;
        public ComboBox cboUbicacion;
        private Label label10;
        public DateTimePicker dateTimefecha;
    }
}