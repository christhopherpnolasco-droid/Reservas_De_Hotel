namespace ReservasHotel
{
    partial class frmReservas
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            label8 = new Label();
            cboTipo = new ComboBox();
            btnRegistrar = new Button();
            btnNuevaReserva = new Button();
            btnSalir = new Button();
            txtHuesped = new TextBox();
            txtHabitacion = new TextBox();
            txtNoches = new TextBox();
            txtTelefono = new TextBox();
            lblImporte = new Label();
            lblItbis = new Label();
            lblTotal = new Label();
            lblResumen = new Label();
            lblErrores = new Label();
            errorProvider1 = new ErrorProvider(components);
            ((System.ComponentModel.ISupportInitialize)errorProvider1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label1.Location = new Point(39, 51);
            label1.Name = "label1";
            label1.Size = new Size(57, 15);
            label1.TabIndex = 0;
            label1.Text = "Huesped:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label2.Location = new Point(29, 124);
            label2.Name = "label2";
            label2.Size = new Size(68, 15);
            label2.TabIndex = 1;
            label2.Text = "Habitacion:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label3.Location = new Point(366, 51);
            label3.Name = "label3";
            label3.Size = new Size(56, 15);
            label3.TabIndex = 2;
            label3.Text = "Telefono:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label4.Location = new Point(206, 124);
            label4.Name = "label4";
            label4.Size = new Size(34, 15);
            label4.TabIndex = 3;
            label4.Text = "Tipo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            label5.Location = new Point(431, 121);
            label5.Name = "label5";
            label5.Size = new Size(50, 15);
            label5.TabIndex = 4;
            label5.Text = "Noches:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(29, 193);
            label6.Name = "label6";
            label6.Size = new Size(62, 15);
            label6.TabIndex = 5;
            label6.Text = "IMPORTE:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.Location = new Point(200, 193);
            label7.Name = "label7";
            label7.Size = new Size(40, 15);
            label7.TabIndex = 6;
            label7.Text = "ITBIS:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(366, 193);
            label8.Name = "label8";
            label8.Size = new Size(46, 15);
            label8.TabIndex = 7;
            label8.Text = "TOTAL:";
            // 
            // cboTipo
            // 
            cboTipo.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold);
            cboTipo.FormattingEnabled = true;
            cboTipo.Items.AddRange(new object[] { "Sencilla", "Doble", "Suite" });
            cboTipo.Location = new Point(258, 121);
            cboTipo.Name = "cboTipo";
            cboTipo.Size = new Size(121, 23);
            cboTipo.TabIndex = 9;
            // 
            // btnRegistrar
            // 
            btnRegistrar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRegistrar.Location = new Point(22, 405);
            btnRegistrar.Name = "btnRegistrar";
            btnRegistrar.Size = new Size(75, 23);
            btnRegistrar.TabIndex = 10;
            btnRegistrar.Text = "Registrar";
            btnRegistrar.UseVisualStyleBackColor = true;
            // 
            // btnNuevaReserva
            // 
            btnNuevaReserva.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnNuevaReserva.Location = new Point(185, 405);
            btnNuevaReserva.Name = "btnNuevaReserva";
            btnNuevaReserva.Size = new Size(142, 23);
            btnNuevaReserva.TabIndex = 11;
            btnNuevaReserva.Text = "Nueva Reserva";
            btnNuevaReserva.UseVisualStyleBackColor = true;
            // 
            // btnSalir
            // 
            btnSalir.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnSalir.Location = new Point(431, 405);
            btnSalir.Name = "btnSalir";
            btnSalir.Size = new Size(75, 23);
            btnSalir.TabIndex = 12;
            btnSalir.Text = "Salir";
            btnSalir.UseVisualStyleBackColor = true;
            // 
            // txtHuesped
            // 
            txtHuesped.Location = new Point(102, 48);
            txtHuesped.Name = "txtHuesped";
            txtHuesped.Size = new Size(225, 23);
            txtHuesped.TabIndex = 13;
            // 
            // txtHabitacion
            // 
            txtHabitacion.Location = new Point(103, 121);
            txtHabitacion.Name = "txtHabitacion";
            txtHabitacion.Size = new Size(69, 23);
            txtHabitacion.TabIndex = 14;
            // 
            // txtNoches
            // 
            txtNoches.Location = new Point(503, 118);
            txtNoches.Name = "txtNoches";
            txtNoches.Size = new Size(62, 23);
            txtNoches.TabIndex = 15;
            // 
            // txtTelefono
            // 
            txtTelefono.Location = new Point(446, 51);
            txtTelefono.Name = "txtTelefono";
            txtTelefono.Size = new Size(74, 23);
            txtTelefono.TabIndex = 16;
            // 
            // lblImporte
            // 
            lblImporte.AutoSize = true;
            lblImporte.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblImporte.Location = new Point(97, 193);
            lblImporte.Name = "lblImporte";
            lblImporte.Size = new Size(58, 15);
            lblImporte.TabIndex = 20;
            lblImporte.Text = "RD$ 0.00";
            lblImporte.Click += lblImporte_Click;
            // 
            // lblItbis
            // 
            lblItbis.AutoSize = true;
            lblItbis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblItbis.Location = new Point(246, 193);
            lblItbis.Name = "lblItbis";
            lblItbis.Size = new Size(58, 15);
            lblItbis.TabIndex = 19;
            lblItbis.Text = "RD$ 0.00";
            // 
            // lblTotal
            // 
            lblTotal.AutoSize = true;
            lblTotal.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblTotal.Location = new Point(423, 193);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(58, 15);
            lblTotal.TabIndex = 18;
            lblTotal.Text = "RD$ 0.00";
            // 
            // lblResumen
            // 
            lblResumen.AutoSize = true;
            lblResumen.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic);
            lblResumen.Location = new Point(22, 241);
            lblResumen.Name = "lblResumen";
            lblResumen.Size = new Size(177, 15);
            lblResumen.TabIndex = 17;
            lblResumen.Text = "Reservas: 0 | Ingresos: RD$ 0.00";
            // 
            // lblErrores
            // 
            lblErrores.AutoSize = false;
            lblErrores.BorderStyle = BorderStyle.FixedSingle;
            lblErrores.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblErrores.ForeColor = Color.DarkRed;
            lblErrores.Location = new Point(29, 260);
            lblErrores.Name = "lblErrores";
            lblErrores.Size = new Size(800, 120);
            lblErrores.TabIndex = 21;
            lblErrores.TextAlign = ContentAlignment.TopLeft;
            lblErrores.Text = "";
            // 
            // errorProvider1
            // 
            errorProvider1.ContainerControl = this;
            // 
            // frmReservas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Plum;
            ClientSize = new Size(869, 455);
            Controls.Add(txtTelefono);
            Controls.Add(txtNoches);
            Controls.Add(txtHabitacion);
            Controls.Add(txtHuesped);
            Controls.Add(lblResumen);
            Controls.Add(lblErrores);
            Controls.Add(lblTotal);
            Controls.Add(lblItbis);
            Controls.Add(lblImporte);
            Controls.Add(btnSalir);
            Controls.Add(btnNuevaReserva);
            Controls.Add(btnRegistrar);
            Controls.Add(cboTipo);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = SystemColors.ControlText;
            Name = "frmReservas";
            Text = "Reservas de Hotel";
            ((System.ComponentModel.ISupportInitialize)errorProvider1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label label6;
        private Label label7;
        private Label label8;
        private ComboBox cboTipo;
        private Button btnRegistrar;
        private Button btnNuevaReserva;
        private Button btnSalir;
        private TextBox txtHuesped;
        private TextBox txtHabitacion;
        private TextBox txtNoches;
        private TextBox txtTelefono;
        private Label lblImporte;
        private Label lblItbis;
        private Label lblTotal;
        private Label lblResumen;
        private Label lblErrores;
        private ErrorProvider errorProvider1;
    }
}
