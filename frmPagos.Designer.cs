namespace GimSirick
{
    partial class frmPagos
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
            label1 = new Label();
            txtDNI = new TextBox();
            btnBuscar = new Button();
            gbDatos = new GroupBox();
            lblSocio = new Label();
            lblPlan = new Label();
            lblMonto = new Label();
            lblVencimiento = new Label();
            lblNuevoVencimiento = new Label();
            btnRegistrar = new Button();
            btnVolver = new Button();
            gbDatos.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 11F);
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(126, 25);
            label1.TabIndex = 0;
            label1.Text = "DNI del Socio";
            // 
            // txtDNI
            // 
            txtDNI.BackColor = SystemColors.GrayText;
            txtDNI.BorderStyle = BorderStyle.FixedSingle;
            txtDNI.ForeColor = SystemColors.InactiveBorder;
            txtDNI.Location = new Point(12, 37);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(262, 27);
            txtDNI.TabIndex = 1;
            // 
            // btnBuscar
            // 
            btnBuscar.BackColor = SystemColors.Desktop;
            btnBuscar.FlatStyle = FlatStyle.Flat;
            btnBuscar.ForeColor = SystemColors.ButtonHighlight;
            btnBuscar.Location = new Point(296, 37);
            btnBuscar.Name = "btnBuscar";
            btnBuscar.Size = new Size(94, 29);
            btnBuscar.TabIndex = 2;
            btnBuscar.Text = "Buscar";
            btnBuscar.UseVisualStyleBackColor = false;
            // 
            // gbDatos
            // 
            gbDatos.BackColor = SystemColors.ActiveCaptionText;
            gbDatos.Controls.Add(lblNuevoVencimiento);
            gbDatos.Controls.Add(lblVencimiento);
            gbDatos.Controls.Add(lblMonto);
            gbDatos.Controls.Add(lblPlan);
            gbDatos.Controls.Add(lblSocio);
            gbDatos.FlatStyle = FlatStyle.Flat;
            gbDatos.ForeColor = SystemColors.Control;
            gbDatos.Location = new Point(12, 72);
            gbDatos.Name = "gbDatos";
            gbDatos.Size = new Size(378, 220);
            gbDatos.TabIndex = 3;
            gbDatos.TabStop = false;
            gbDatos.Text = "Datos del Socio";
            // 
            // lblSocio
            // 
            lblSocio.AutoSize = true;
            lblSocio.Font = new Font("Segoe UI", 10F);
            lblSocio.Location = new Point(6, 23);
            lblSocio.Name = "lblSocio";
            lblSocio.Size = new Size(55, 23);
            lblSocio.TabIndex = 0;
            lblSocio.Text = "Socio:";
            // 
            // lblPlan
            // 
            lblPlan.AutoSize = true;
            lblPlan.Font = new Font("Segoe UI", 10F);
            lblPlan.Location = new Point(6, 56);
            lblPlan.Name = "lblPlan";
            lblPlan.Size = new Size(47, 23);
            lblPlan.TabIndex = 1;
            lblPlan.Text = "Plan:";
            // 
            // lblMonto
            // 
            lblMonto.AutoSize = true;
            lblMonto.Font = new Font("Segoe UI", 10F);
            lblMonto.Location = new Point(6, 93);
            lblMonto.Name = "lblMonto";
            lblMonto.Size = new Size(65, 23);
            lblMonto.TabIndex = 2;
            lblMonto.Text = "Monto:";
            // 
            // lblVencimiento
            // 
            lblVencimiento.AutoSize = true;
            lblVencimiento.Font = new Font("Segoe UI", 10F);
            lblVencimiento.Location = new Point(6, 130);
            lblVencimiento.Name = "lblVencimiento";
            lblVencimiento.Size = new Size(60, 23);
            lblVencimiento.TabIndex = 3;
            lblVencimiento.Text = "Vence:";
            // 
            // lblNuevoVencimiento
            // 
            lblNuevoVencimiento.AutoSize = true;
            lblNuevoVencimiento.Font = new Font("Segoe UI", 10F);
            lblNuevoVencimiento.Location = new Point(6, 165);
            lblNuevoVencimiento.Name = "lblNuevoVencimiento";
            lblNuevoVencimiento.Size = new Size(164, 23);
            lblNuevoVencimiento.TabIndex = 4;
            lblNuevoVencimiento.Text = "Nuevo Vencimiento:";
            // 
            // btnRegistrar
            // 
            btnRegistrar.BackColor = SystemColors.Highlight;
            btnRegistrar.FlatStyle = FlatStyle.Flat;
            btnRegistrar.Location = new Point(271, 312);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(119, 29);
            btnRegistrar.TabIndex = 4;
            btnRegistrar.Text = "Registrar Pago";
            btnRegistrar.UseVisualStyleBackColor = false;
            // 
            // btnVolver
            // 
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(171, 312);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 5;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // frmPagos
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(402, 353);
            Controls.Add(btnVolver);
            Controls.Add(btnRegistrar);
            Controls.Add(gbDatos);
            Controls.Add(btnBuscar);
            Controls.Add(txtDNI);
            Controls.Add(label1);
            ForeColor = SystemColors.ButtonHighlight;
            Name = "frmPagos";
            Text = "frmPagos";
            gbDatos.ResumeLayout(false);
            gbDatos.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDNI;
        private Button btnBuscar;
        private GroupBox gbDatos;
        private Label lblNuevoVencimiento;
        private Label lblVencimiento;
        private Label lblMonto;
        private Label lblPlan;
        private Label lblSocio;
        private Button btnRegistrar;
        private Button btnVolver;
    }
}