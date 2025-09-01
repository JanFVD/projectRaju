namespace InventarioRaju.UI
{
    partial class UsuarioUI_Detalle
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
            cboEmpleado = new ComboBox();
            txtCorreo = new TextBox();
            txtContraseña = new TextBox();
            txtRol = new TextBox();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(598, 425);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(356, 425);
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
            label6.Location = new Point(165, 115);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 25;
            label6.Text = "NOMBRE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(312, 109);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 31);
            txtNombre.TabIndex = 23;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(326, 32);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(180, 52);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 21;
            label1.Text = "ID:";
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.Location = new Point(680, 68);
            chkStatus.Name = "chkStatus";
            chkStatus.Size = new Size(104, 29);
            chkStatus.TabIndex = 24;
            chkStatus.Text = "ESTADO";
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // cboEmpleado
            // 
            cboEmpleado.FormattingEnabled = true;
            cboEmpleado.Location = new Point(307, 340);
            cboEmpleado.Name = "cboEmpleado";
            cboEmpleado.Size = new Size(287, 33);
            cboEmpleado.TabIndex = 35;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(307, 171);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(287, 31);
            txtCorreo.TabIndex = 34;
            // 
            // txtContraseña
            // 
            txtContraseña.Location = new Point(307, 225);
            txtContraseña.Name = "txtContraseña";
            txtContraseña.Size = new Size(287, 31);
            txtContraseña.TabIndex = 33;
            // 
            // txtRol
            // 
            txtRol.Location = new Point(307, 279);
            txtRol.Name = "txtRol";
            txtRol.Size = new Size(287, 31);
            txtRol.TabIndex = 32;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(165, 340);
            label5.Name = "label5";
            label5.Size = new Size(107, 25);
            label5.TabIndex = 31;
            label5.Text = "EMPLEADO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(165, 228);
            label4.Name = "label4";
            label4.Size = new Size(130, 25);
            label4.TabIndex = 30;
            label4.Text = "CONTRASEÑA:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(165, 282);
            label3.Name = "label3";
            label3.Size = new Size(49, 25);
            label3.TabIndex = 29;
            label3.Text = "ROL:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(162, 177);
            label2.Name = "label2";
            label2.Size = new Size(86, 25);
            label2.TabIndex = 28;
            label2.Text = "CORREO:";
            // 
            // UsuarioUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(896, 608);
            Controls.Add(cboEmpleado);
            Controls.Add(txtCorreo);
            Controls.Add(txtContraseña);
            Controls.Add(txtRol);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(lblID);
            Controls.Add(label1);
            Controls.Add(chkStatus);
            Name = "UsuarioUI_Detalle";
            Text = "UsuarioUI_Detalle";
            Load += UsuarioUI_Detalle_Load;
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
        public ComboBox cboEmpleado;
        public TextBox txtCorreo;
        public TextBox txtContraseña;
        public TextBox txtRol;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
    }
}