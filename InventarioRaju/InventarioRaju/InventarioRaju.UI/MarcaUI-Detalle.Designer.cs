namespace InventarioRaju.UI
{
    partial class MarcaUI_Detalle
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
            cboNombre = new ComboBox();
            lblID = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(378, 315);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(195, 65);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "CANCELAR";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnOK
            // 
            btnOK.Location = new Point(84, 315);
            btnOK.Name = "btnOK";
            btnOK.Size = new Size(195, 65);
            btnOK.TabIndex = 8;
            btnOK.Text = "ACEPTAR";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(84, 156);
            label6.Name = "label6";
            label6.Size = new Size(89, 25);
            label6.TabIndex = 21;
            label6.Text = "NOMBRE:";
            // 
            // cboNombre
            // 
            cboNombre.FormattingEnabled = true;
            cboNombre.Location = new Point(218, 153);
            cboNombre.Name = "cboNombre";
            cboNombre.Size = new Size(182, 33);
            cboNombre.TabIndex = 17;
            // 
            // lblID
            // 
            lblID.BorderStyle = BorderStyle.FixedSingle;
            lblID.Location = new Point(257, 64);
            lblID.Name = "lblID";
            lblID.Size = new Size(77, 45);
            lblID.TabIndex = 15;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 75);
            label1.Name = "label1";
            label1.Size = new Size(34, 25);
            label1.TabIndex = 14;
            label1.Text = "ID:";
            // 
            // MarcaUI_Detalle
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(832, 568);
            Controls.Add(label6);
            Controls.Add(cboNombre);
            Controls.Add(lblID);
            Controls.Add(label1);
            Controls.Add(btnCancel);
            Controls.Add(btnOK);
            Name = "MarcaUI_Detalle";
            Text = "MarcaUI_Detalle";
            Load += MarcaUI_Detalle_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCancel;
        private Button btnOK;
        private Label label6;
        public ComboBox cboNombre;
        public Label lblID;
        private Label label1;
    }
}