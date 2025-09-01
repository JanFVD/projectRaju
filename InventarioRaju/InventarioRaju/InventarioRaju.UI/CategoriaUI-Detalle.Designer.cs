namespace InventarioRaju.UI
{
    partial class CategoriaUI_Detalle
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
            label6 = new Label();
            txtNombre = new TextBox();
            lblID = new Label();
            label1 = new Label();
            chkStatus = new CheckBox();
            btnCancel = new Button();
            btnOK = new Button();
            txtDescripcion = new TextBox();
            label7 = new Label();
            SuspendLayout();
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 115);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 16;
            label6.Text = "NOMBRE:";
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(200, 109);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(285, 31);
            txtNombre.TabIndex = 14;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(214, 32);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(68, 52);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 12;
            label1.Text = "ID:";
            // 
            // chkStatus
            // 
            chkStatus.AutoSize = true;
            chkStatus.Location = new Point(568, 68);
            chkStatus.Name = "chkStatus";
            chkStatus.Size = new Size(104, 29);
            chkStatus.TabIndex = 15;
            chkStatus.Text = "ESTADO";
            chkStatus.UseVisualStyleBackColor = true;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(486, 425);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 18;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(244, 425);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(195, 65);
            btnOK.TabIndex = 17;
            btnOK.Text = "ACEPTAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // txtDescripcion
            // 
            txtDescripcion.Location = new Point(200, 199);
            txtDescripcion.Multiline = true;
            txtDescripcion.Name = "txtDescripcion";
            txtDescripcion.Size = new Size(285, 131);
            txtDescripcion.TabIndex = 31;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(53, 197);
            label7.Name = "label7";
            label7.Size = new Size(128, 25);
            label7.TabIndex = 30;
            label7.Text = "DESCRIPCION:";
            // 
            // CategoriaUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(799, 570);
            Controls.Add(txtDescripcion);
            Controls.Add(label7);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Controls.Add(label6);
            Controls.Add(txtNombre);
            Controls.Add(lblID);
            Controls.Add(label1);
            Controls.Add(chkStatus);
            Name = "CategoriaUI_Detalle";
            Text = "CategoriaUI_Detalle";
            Load += CategoriaUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label6;
        public TextBox txtNombre;
        public Label lblID;
        private Label label1;
        public CheckBox chkStatus;
        private Button btnCancel;
        private Button btnOK;
        public TextBox txtDescripcion;
        private Label label7;
    }
}