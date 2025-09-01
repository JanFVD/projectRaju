namespace InventarioRaju.UI
{
    partial class EmpleadoUI_Detalle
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
            label2 = new Label();
            btnCancel = new Button();
            btnOK = new Button();
            label6 = new Label();
            txtNombre = new TextBox();
            lblID = new Label();
            label1 = new Label();
            chkStatus = new CheckBox();
            dtpHoraInicio = new DateTimePicker();
            dtpFechaInicio = new DateTimePicker();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            dateTimePicker1 = new DateTimePicker();
            dtpFechaSalida = new DateTimePicker();
            label7 = new Label();
            txtApellidos = new TextBox();
            txtTelefono = new TextBox();
            cboTipoemple = new ComboBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(79, 165);
            label2.Name = "label2";
            label2.Size = new Size(105, 25);
            label2.TabIndex = 28;
            label2.Text = "APELLIDOS:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(554, 479);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(312, 479);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(195, 65);
            btnOK.TabIndex = 26;
            btnOK.Text = "ACEPTAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(89, 103);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 25;
            label6.Text = "NOMBRE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(222, 97);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 31);
            txtNombre.TabIndex = 23;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(285, 15);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(115, 36);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 21;
            label1.Text = "ID:";
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.Location = new Point(601, 32);
            chkStatus.Name = "chkStatus";
            chkStatus.Size = new Size(104, 29);
            chkStatus.TabIndex = 24;
            chkStatus.Text = "ESTADO";
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // dtpHoraInicio
            // 
            dtpHoraInicio.CustomFormat = "hh:mm";
            dtpHoraInicio.Format = DateTimePickerFormat.Custom;
            dtpHoraInicio.Location = new Point(404, 315);
            dtpHoraInicio.Margin = new Padding(4, 5, 4, 5);
            dtpHoraInicio.Name = "dtpHoraInicio";
            dtpHoraInicio.ShowUpDown = true;
            dtpHoraInicio.Size = new Size(103, 31);
            dtpHoraInicio.TabIndex = 54;
            // 
            // dtpFechaInicio
            // 
            dtpFechaInicio.Format = DateTimePickerFormat.Short;
            dtpFechaInicio.Location = new Point(227, 315);
            dtpFechaInicio.Margin = new Padding(4, 5, 4, 5);
            dtpFechaInicio.Name = "dtpFechaInicio";
            dtpFechaInicio.Size = new Size(136, 31);
            dtpFechaInicio.TabIndex = 53;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 207);
            label3.Name = "label3";
            label3.Size = new Size(101, 25);
            label3.TabIndex = 55;
            label3.Text = "TELEFONO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(79, 321);
            label4.Name = "label4";
            label4.Size = new Size(128, 25);
            label4.TabIndex = 56;
            label4.Text = "FECHA INICIO:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(79, 393);
            label5.Name = "label5";
            label5.Size = new Size(135, 25);
            label5.TabIndex = 57;
            label5.Text = "FECHA SALIDA:";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CustomFormat = "hh:mm";
            dateTimePicker1.Format = DateTimePickerFormat.Custom;
            dateTimePicker1.Location = new Point(404, 380);
            dateTimePicker1.Margin = new Padding(4, 5, 4, 5);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.ShowUpDown = true;
            dateTimePicker1.Size = new Size(103, 31);
            dateTimePicker1.TabIndex = 59;
            // 
            // dtpFechaSalida
            // 
            dtpFechaSalida.Format = DateTimePickerFormat.Short;
            dtpFechaSalida.Location = new Point(227, 380);
            dtpFechaSalida.Margin = new Padding(4, 5, 4, 5);
            dtpFechaSalida.Name = "dtpFechaSalida";
            dtpFechaSalida.Size = new Size(136, 31);
            dtpFechaSalida.TabIndex = 58;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(79, 258);
            label7.Name = "label7";
            label7.Size = new Size(150, 25);
            label7.TabIndex = 60;
            label7.Text = "TIPO EMPLEADO:";
            // 
            // txtApellidos
            // 
            txtApellidos.Location = new Point(222, 159);
            txtApellidos.Name = "txtApellidos";
            txtApellidos.Size = new Size(285, 31);
            txtApellidos.TabIndex = 62;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(227, 201);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(285, 31);
            txtTelefono.TabIndex = 63;
            // 
            // cboTipoemple
            // 
            cboTipoemple.FormattingEnabled = true;
            cboTipoemple.Location = new Point(249, 255);
            cboTipoemple.Name = "cboTipoemple";
            cboTipoemple.Size = new Size(263, 33);
            cboTipoemple.TabIndex = 64;
            // 
            // EmpleadoUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(930, 569);
            Controls.Add(cboTipoemple);
            Controls.Add(txtTelefono);
            Controls.Add(txtApellidos);
            Controls.Add(label7);
            Controls.Add(dateTimePicker1);
            Controls.Add(dtpFechaSalida);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(dtpHoraInicio);
            Controls.Add(dtpFechaInicio);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(lblID);
            Controls.Add(label1);
            Controls.Add(chkStatus);
            Name = "EmpleadoUI_Detalle";
            Text = "EmpleadoUI_Detalle";
            Load += EmpleadoUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Button btnCancel;
        private Button btnOK;
        private Label label6;
        public TextBox txtNombre;
        public Label lblID;
        private Label label1;
        public CheckBox chkStatus;
        public DateTimePicker dtpHoraInicio;
        public DateTimePicker dtpFechaInicio;
        private Label label3;
        private Label label4;
        private Label label5;
        public DateTimePicker dateTimePicker1;
        public DateTimePicker dtpFechaSalida;
        private Label label7;
        public TextBox txtApellidos;
        public TextBox txtTelefono;
        public ComboBox cboTipoemple;
    }
}