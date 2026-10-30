namespace GimSirick
{
    partial class frmIngreso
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
            btnVerificar = new Button();
            lblResultado = new Label();
            lblDetalle = new Label();
            btnVolver = new Button();
            groupBox1 = new GroupBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(101, 20);
            label1.TabIndex = 0;
            label1.Text = "DNI del Socio";
            // 
            // txtDNI
            // 
            txtDNI.BackColor = SystemColors.GrayText;
            txtDNI.BorderStyle = BorderStyle.FixedSingle;
            txtDNI.ForeColor = SystemColors.InactiveBorder;
            txtDNI.Location = new Point(119, 6);
            txtDNI.Name = "txtDNI";
            txtDNI.Size = new Size(168, 27);
            txtDNI.TabIndex = 1;
            // 
            // btnVerificar
            // 
            btnVerificar.FlatStyle = FlatStyle.Flat;
            btnVerificar.Location = new Point(296, 5);
            btnVerificar.Name = "btnVerificar";
            btnVerificar.Size = new Size(94, 29);
            btnVerificar.TabIndex = 2;
            btnVerificar.Text = "Verificar";
            btnVerificar.UseVisualStyleBackColor = true;
            // 
            // lblResultado
            // 
            lblResultado.AutoSize = true;
            lblResultado.Font = new Font("Segoe UI", 19.8000011F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblResultado.Location = new Point(107, 33);
            lblResultado.Name = "lblResultado";
            lblResultado.Size = new Size(178, 46);
            lblResultado.TabIndex = 4;
            lblResultado.Text = "Resultado";
            lblResultado.TextAlign = ContentAlignment.TopCenter;
            // 
            // lblDetalle
            // 
            lblDetalle.AutoSize = true;
            lblDetalle.Location = new Point(6, 156);
            lblDetalle.Name = "lblDetalle";
            lblDetalle.Size = new Size(57, 20);
            lblDetalle.TabIndex = 5;
            lblDetalle.Text = "Detalle";
            lblDetalle.Click += lblDetalle_Click;
            // 
            // btnVolver
            // 
            btnVolver.FlatStyle = FlatStyle.Flat;
            btnVolver.Location = new Point(12, 252);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(94, 29);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver";
            btnVolver.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.ActiveCaptionText;
            groupBox1.Controls.Add(lblDetalle);
            groupBox1.Controls.Add(lblResultado);
            groupBox1.FlatStyle = FlatStyle.Flat;
            groupBox1.ForeColor = SystemColors.ButtonFace;
            groupBox1.Location = new Point(12, 39);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(378, 190);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Resultado";
            // 
            // frmIngreso
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaptionText;
            ClientSize = new Size(402, 293);
            Controls.Add(btnVolver);
            Controls.Add(btnVerificar);
            Controls.Add(txtDNI);
            Controls.Add(label1);
            Controls.Add(groupBox1);
            ForeColor = SystemColors.ButtonHighlight;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "frmIngreso";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "frmIngreso";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox txtDNI;
        private Button btnVerificar;
        private Label lblResultado;
        private Label lblDetalle;
        private Button btnVolver;
        private GroupBox groupBox1;
    }
}