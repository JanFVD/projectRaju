namespace InventarioRaju.UI
{
    partial class ProveedorUI_Detalle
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
            label3 = new Label();
            label4 = new Label();
            txtDireccion = new TextBox();
            txtCorreo = new TextBox();
            txtTelefono = new TextBox();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(89, 150);
            label2.Name = "label2";
            label2.Size = new Size(101, 25);
            label2.TabIndex = 28;
            label2.Text = "TELEFONO:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(522, 401);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 27;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(280, 401);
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
            label6.Location = new Point(89, 91);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 25;
            label6.Text = "NOMBRE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(236, 85);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 31);
            txtNombre.TabIndex = 23;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(250, 8);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 22;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(104, 28);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 21;
            label1.Text = "ID:";
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.Location = new Point(604, 44);
            chkStatus.Name = "chkStatus";
            chkStatus.Size = new Size(104, 29);
            chkStatus.TabIndex = 24;
            chkStatus.Text = "ESTADO";
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(89, 209);
            label3.Name = "label3";
            label3.Size = new Size(86, 25);
            label3.TabIndex = 29;
            label3.Text = "CORREO:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(89, 268);
            label4.Name = "label4";
            label4.Size = new Size(108, 25);
            label4.TabIndex = 30;
            label4.Text = "DIRECCION:";
            // 
            // txtDireccion
            // 
            txtDireccion.Location = new Point(236, 268);
            txtDireccion.Name = "txtDireccion";
            txtDireccion.Size = new Size(285, 31);
            txtDireccion.TabIndex = 31;
            // 
            // txtCorreo
            // 
            txtCorreo.Location = new Point(236, 209);
            txtCorreo.Name = "txtCorreo";
            txtCorreo.Size = new Size(285, 31);
            txtCorreo.TabIndex = 32;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(236, 147);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(285, 31);
            txtTelefono.TabIndex = 33;
            // 
            // ProveedorUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 584);
            Controls.Add(txtTelefono);
            Controls.Add(txtCorreo);
            Controls.Add(txtDireccion);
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
            Name = "ProveedorUI_Detalle";
            Text = "ProveedorUI_Detalle";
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
        private Label label3;
        private Label label4;
        public TextBox txtDireccion;
        public TextBox txtCorreo;
        public TextBox txtTelefono;
    }
}