namespace InventarioRaju.UI
{
    partial class UbicacionUI_Detalle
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
            lblID = new Label();
            label1 = new Label();
            label5 = new Label();
            btnCancel = new Button();
            cboCodigo = new ComboBox();
            btnOK = new Button();
            label2 = new Label();
            cboNomUbicacion = new ComboBox();
            SuspendLayout();
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(184, 37);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 57);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 3;
            label1.Text = "ID:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(41, 146);
            label5.Name = "label5";
            label5.Size = new Size(85, 25);
            label5.TabIndex = 14;
            label5.Text = "CODIGO:";
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(472, 303);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 13;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // cboCodigo
            // 
            cboCodigo.FormattingEnabled = true;
            cboCodigo.Location = new Point(132, 140);
            cboCodigo.Name = "cboCodigo";
            cboCodigo.Size = new Size(182, 33);
            cboCodigo.TabIndex = 12;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(230, 303);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(195, 65);
            btnOK.TabIndex = 11;
            btnOK.Text = "ACEPTAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(367, 143);
            label2.Name = "label2";
            label2.Size = new Size(187, 25);
            label2.TabIndex = 16;
            label2.Text = "NOMBRE UBICACION:";
            // 
            // cboNomUbicacion
            // 
            cboNomUbicacion.FormattingEnabled = true;
            cboNomUbicacion.Location = new Point(581, 135);
            cboNomUbicacion.Name = "cboNomUbicacion";
            cboNomUbicacion.Size = new Size(182, 33);
            cboNomUbicacion.TabIndex = 15;
            // 
            // UbicacionUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(909, 450);
            Controls.Add(label2);
            Controls.Add(cboNomUbicacion);
            Controls.Add(label5);
            Controls.Add(btnCancel);
            Controls.Add(cboCodigo);
            Controls.Add(btnOK);
            Controls.Add(lblID);
            Controls.Add(label1);
            Name = "UbicacionUI_Detalle";
            Text = "UbicacionUI_Detalle";
            Load += UbicacionUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        public Label lblID;
        private Label label1;
        private Label label5;
        private Button btnCancel;
        public ComboBox cboCodigo;
        private Button btnOK;
        private Label label2;
        public ComboBox cboNomUbicacion;
    }
}