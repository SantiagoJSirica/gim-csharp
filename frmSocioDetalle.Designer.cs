namespace GimSirick
{
    partial class frmSocioDetalle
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
            lblTitulo = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            txtNombre = new TextBox();
            txtApellido = new TextBox();
            txtDNI = new TextBox();
            txtTelefono = new TextBox();
            cmbPlan = new ComboBox();
            btnGuardar = new Button();
            btnCancelar = new Button();
            btnCodigoWeb = new Button();
            SuspendLayout();
            // 
            // lblTitulo
            // 
            lblTitulo.AutoSize = true;
            lblTitulo.Font = new Font("Segoe UI", 13F);
            lblTitulo.Location = new Point(10, 7);
            lblTitulo.Name = "lblTitulo";
            lblTitulo.Size = new Size(113, 25);
            lblTitulo.TabIndex = 0;
            lblTitulo.Text = "Nuevo Socio";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 70);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 1;
            label1.Text = "Nombre";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 100);
            label2.Name = "label2";
            label2.Size = new Size(51, 15);
            label2.TabIndex = 2;
            label2.Text = "Apellido";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(10, 130);
            label3.Name = "label3";
            label3.Size = new Size(27, 15);
            label3.TabIndex = 3;
            label3.Text = "DNI";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 160);
            label4.Name = "label4";
            label4.Size = new Size(52, 15);
            label4.TabIndex = 4;
            label4.Text = "Telefono";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(13, 186);
            label5.Name = "label5";
            label5.Size = new Size(30, 15);
            label5.TabIndex = 5;
            label5.Text = "Plan";
            // 
            // txtNombre
            // 
            txtNombre.BackColor = SystemColors.GrayText;
            txtNombre.BorderStyle = BorderStyle.FixedSingle;
            txtNombre.ForeColor = SystemColors.InactiveBorder;
            txtNombre.Location = new Point(115, 68);
            txtNombre.Margin = new Padding(3, 2, 3, 2);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(209, 23);
            txtNombre.TabIndex = 6;
            // 
            // txtApellido
            // 
            txtApellido.BackColor = SystemColors.GrayText;
            txtApellido.BorderStyle = BorderStyle.FixedSingle;
            txtApellido.ForeColor = SystemColors.InactiveBorder;
            txtApellido.Location = new Point(115, 98);
            txtApellido.Margin = new Padding(3, 2, 3, 2);
            txtApellido.Name = "txtApellido";
            txtApellido.Size = new Size(209, 23);
            txtApellido.TabIndex = 7;
            // 
            // txtDNI
            // 
            txtDNI.BackColor = SystemColors.GrayText;
            txtDNI.BorderStyle = BorderStyle.FixedSingle;
            txtDNI.ForeColor = SystemColors.InactiveBorder;
            txtDNI.Location = new Point(115, 125);
            txtDNI.Margin = new Padding(3, 2, 3, 2);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(209, 23);
            txtDNI.TabIndex = 8;
            // 
            // txtTelefono
            // 
            txtTelefono.BackColor = SystemColors.GrayText;
            txtTelefono.BorderStyle = BorderStyle.FixedSingle;
            txtTelefono.ForeColor = SystemColors.InactiveBorder;
            txtTelefono.Location = new Point(115, 155);
            txtTelefono.Margin = new Padding(3, 2, 3, 2);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(209, 23);
            txtTelefono.TabIndex = 9;
            // 
            // cmbPlan
            // 
            cmbPlan.BackColor = SystemColors.GrayText;
            cmbPlan.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPlan.ForeColor = SystemColors.InactiveBorder;
            cmbPlan.FormattingEnabled = true;
            cmbPlan.Location = new Point(115, 184);
            cmbPlan.Margin = new Padding(3, 2, 3, 2);
            cmbPlan.Name = "cmbPlan";
            cmbPlan.Size = new Size(210, 23);
            cmbPlan.TabIndex = 10;
            // 
            // btnGuardar
            // 
            btnGuardar.BackColor = SystemColors.ActiveCaptionText;
            btnGuardar.FlatStyle = FlatStyle.Flat;
            btnGuardar.ForeColor = SystemColors.ButtonHighlight;
            btnGuardar.Location = new Point(242, 249);
            btnGuardar.Margin = new Padding(3, 2, 3, 2);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(82, 22);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = false;
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Black;
            btnCancelar.FlatStyle = FlatStyle.Flat;
            btnCancelar.ForeColor = SystemColors.ButtonHighlight;
            btnCancelar.Location = new Point(154, 249);
            btnCancelar.Margin = new Padding(3, 2, 3, 2);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(82, 22);
            btnCancelar.TabIndex = 12;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            // 
            // btnCodigoWeb
            // 
            btnCodigoWeb.BackColor = SystemColors.ActiveCaptionText;
            btnCodigoWeb.FlatStyle = FlatStyle.Flat;
            btnCodigoWeb.ForeColor = SystemColors.ButtonHighlight;
            btnCodigoWeb.Location = new Point(10, 249);
            btnCodigoWeb.Margin = new Padding(3, 2, 3, 2);
            btnCodigoWeb.Name = "btnCodigoWeb";
            btnCodigoWeb.Size = new Size(93, 22);
            btnCodigoWeb.TabIndex = 13;
            btnCodigoWeb.Text = "Generar Cod.";
            btnCodigoWeb.UseVisualStyleBackColor = false;
            btnCodigoWeb.Click += btnCodigoWeb_Click;
            // 
            // frmSocioDetalle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(334, 280);
            Controls.Add(btnCodigoWeb);
            Controls.Add(btnCancelar);
            Controls.Add(btnGuardar);
            Controls.Add(cmbPlan);
            Controls.Add(txtTelefono);
            Controls.Add(txtDNI);
            Controls.Add(txtApellido);
            Controls.Add(txtNombre);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitulo);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "frmSocioDetalle";
            StartPosition = FormStartPosition.CenterParent;
            Text = "fmrSocioDetalle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitulo;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private TextBox txtNombre;
        private TextBox txtApellido;
        private TextBox txtDNI;
        private TextBox txtTelefono;
        private ComboBox cmbPlan;
        private Button btnGuardar;
        private Button btnCancelar;
        private Button btnCodigoWeb;
    }
}