namespace Cliente
{
    partial class Frm_Cliente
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Cliente));
            Txt_Mensaje = new TextBox();
            Bnt_Enviar = new Button();
            Btn_Conectar = new Button();
            Btn_Desconectar = new Button();
            Txt_Servidor = new TextBox();
            lblText2 = new Label();
            lblText1 = new Label();
            lblEstado = new Label();
            lblText3 = new Label();
            txtRuta = new TextBox();
            lblText4 = new Label();
            txtBoxFila1 = new TextBox();
            txtBoxFila2 = new TextBox();
            lblText5 = new Label();
            txtBoxMonto = new TextBox();
            Banner = new PictureBox();
            btnLimpiar = new Button();
            pnlAsientos = new Panel();
            pictureBox1 = new PictureBox();
            L5 = new Button();
            L4 = new Button();
            L3 = new Button();
            L2 = new Button();
            K5 = new Button();
            K4 = new Button();
            K3 = new Button();
            K2 = new Button();
            J5 = new Button();
            J4 = new Button();
            J3 = new Button();
            J2 = new Button();
            I5 = new Button();
            I4 = new Button();
            I3 = new Button();
            I2 = new Button();
            H5 = new Button();
            H4 = new Button();
            H3 = new Button();
            H2 = new Button();
            G5 = new Button();
            G4 = new Button();
            G3 = new Button();
            G2 = new Button();
            F5 = new Button();
            M7 = new Button();
            M6 = new Button();
            M5 = new Button();
            M4 = new Button();
            F4 = new Button();
            M3 = new Button();
            M2 = new Button();
            F3 = new Button();
            F2 = new Button();
            E5 = new Button();
            E4 = new Button();
            E3 = new Button();
            E2 = new Button();
            D5 = new Button();
            D4 = new Button();
            D3 = new Button();
            D2 = new Button();
            C5 = new Button();
            C4 = new Button();
            C3 = new Button();
            C2 = new Button();
            B5 = new Button();
            B4 = new Button();
            B3 = new Button();
            B2 = new Button();
            A5 = new Button();
            A4 = new Button();
            A3 = new Button();
            A2 = new Button();
            M1 = new Button();
            L1 = new Button();
            K1 = new Button();
            J1 = new Button();
            I1 = new Button();
            H1 = new Button();
            G1 = new Button();
            F1 = new Button();
            E1 = new Button();
            D1 = new Button();
            C1 = new Button();
            B1 = new Button();
            A1 = new Button();
            lblBanner = new Label();
            ((System.ComponentModel.ISupportInitialize)Banner).BeginInit();
            pnlAsientos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // Txt_Mensaje
            // 
            Txt_Mensaje.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            Txt_Mensaje.Location = new Point(24, 245);
            Txt_Mensaje.Margin = new Padding(3, 2, 3, 2);
            Txt_Mensaje.Multiline = true;
            Txt_Mensaje.Name = "Txt_Mensaje";
            Txt_Mensaje.Size = new Size(754, 44);
            Txt_Mensaje.TabIndex = 4;
            // 
            // Bnt_Enviar
            // 
            Bnt_Enviar.Enabled = false;
            Bnt_Enviar.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            Bnt_Enviar.Location = new Point(671, 481);
            Bnt_Enviar.Margin = new Padding(3, 2, 3, 2);
            Bnt_Enviar.Name = "Bnt_Enviar";
            Bnt_Enviar.Size = new Size(110, 37);
            Bnt_Enviar.TabIndex = 5;
            Bnt_Enviar.Text = "&Enviar";
            Bnt_Enviar.UseVisualStyleBackColor = true;
            Bnt_Enviar.Click += Bnt_Enviar_Click;
            // 
            // Btn_Conectar
            // 
            Btn_Conectar.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_Conectar.Location = new Point(543, 177);
            Btn_Conectar.Margin = new Padding(3, 2, 3, 2);
            Btn_Conectar.Name = "Btn_Conectar";
            Btn_Conectar.Size = new Size(108, 37);
            Btn_Conectar.TabIndex = 2;
            Btn_Conectar.Text = "&Conectar";
            Btn_Conectar.UseVisualStyleBackColor = true;
            Btn_Conectar.Click += Btn_Conectar_Click;
            // 
            // Btn_Desconectar
            // 
            Btn_Desconectar.Font = new Font("Arial", 14.25F, FontStyle.Regular, GraphicsUnit.Point);
            Btn_Desconectar.Location = new Point(671, 177);
            Btn_Desconectar.Margin = new Padding(3, 2, 3, 2);
            Btn_Desconectar.Name = "Btn_Desconectar";
            Btn_Desconectar.Size = new Size(132, 37);
            Btn_Desconectar.TabIndex = 3;
            Btn_Desconectar.Text = "&Desconectar";
            Btn_Desconectar.UseVisualStyleBackColor = true;
            Btn_Desconectar.Click += Btn_Desconectar_Click;
            // 
            // Txt_Servidor
            // 
            Txt_Servidor.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point);
            Txt_Servidor.Location = new Point(24, 177);
            Txt_Servidor.Name = "Txt_Servidor";
            Txt_Servidor.Size = new Size(502, 39);
            Txt_Servidor.TabIndex = 1;
            // 
            // lblText2
            // 
            lblText2.AutoSize = true;
            lblText2.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblText2.Location = new Point(24, 219);
            lblText2.Name = "lblText2";
            lblText2.Size = new Size(85, 30);
            lblText2.TabIndex = 6;
            lblText2.Text = "Trama";
            // 
            // lblText1
            // 
            lblText1.AutoSize = true;
            lblText1.Font = new Font("Arial Black", 15.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblText1.Location = new Point(24, 144);
            lblText1.Name = "lblText1";
            lblText1.Size = new Size(132, 30);
            lblText1.TabIndex = 7;
            lblText1.Text = "Dirrección";
            // 
            // lblEstado
            // 
            lblEstado.AutoSize = true;
            lblEstado.BackColor = Color.Transparent;
            lblEstado.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblEstado.Location = new Point(24, 546);
            lblEstado.Name = "lblEstado";
            lblEstado.Size = new Size(75, 22);
            lblEstado.TabIndex = 8;
            lblEstado.Text = "Estado";
            // 
            // lblText3
            // 
            lblText3.AutoSize = true;
            lblText3.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblText3.Location = new Point(24, 302);
            lblText3.Name = "lblText3";
            lblText3.Size = new Size(61, 27);
            lblText3.TabIndex = 9;
            lblText3.Text = "Ruta";
            // 
            // txtRuta
            // 
            txtRuta.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            txtRuta.Location = new Point(105, 299);
            txtRuta.Name = "txtRuta";
            txtRuta.ReadOnly = true;
            txtRuta.Size = new Size(391, 34);
            txtRuta.TabIndex = 10;
            // 
            // lblText4
            // 
            lblText4.AutoSize = true;
            lblText4.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblText4.Location = new Point(24, 342);
            lblText4.Name = "lblText4";
            lblText4.Size = new Size(224, 27);
            lblText4.TabIndex = 11;
            lblText4.Text = "Asientos asignados:";
            // 
            // txtBoxFila1
            // 
            txtBoxFila1.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxFila1.Location = new Point(24, 375);
            txtBoxFila1.Name = "txtBoxFila1";
            txtBoxFila1.ReadOnly = true;
            txtBoxFila1.Size = new Size(472, 32);
            txtBoxFila1.TabIndex = 12;
            // 
            // txtBoxFila2
            // 
            txtBoxFila2.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxFila2.Location = new Point(24, 413);
            txtBoxFila2.Name = "txtBoxFila2";
            txtBoxFila2.ReadOnly = true;
            txtBoxFila2.Size = new Size(472, 32);
            txtBoxFila2.TabIndex = 13;
            // 
            // lblText5
            // 
            lblText5.AutoSize = true;
            lblText5.Font = new Font("Arial Black", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lblText5.Location = new Point(24, 456);
            lblText5.Name = "lblText5";
            lblText5.Size = new Size(171, 27);
            lblText5.TabIndex = 14;
            lblText5.Text = "Monto Cobrado";
            // 
            // txtBoxMonto
            // 
            txtBoxMonto.Font = new Font("Arial", 15.75F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxMonto.Location = new Point(24, 484);
            txtBoxMonto.Name = "txtBoxMonto";
            txtBoxMonto.ReadOnly = true;
            txtBoxMonto.Size = new Size(472, 32);
            txtBoxMonto.TabIndex = 15;
            // 
            // Banner
            // 
            Banner.BackColor = Color.Black;
            Banner.BackgroundImage = (Image)resources.GetObject("Banner.BackgroundImage");
            Banner.BackgroundImageLayout = ImageLayout.Stretch;
            Banner.BorderStyle = BorderStyle.FixedSingle;
            Banner.Dock = DockStyle.Top;
            Banner.Location = new Point(0, 0);
            Banner.Name = "Banner";
            Banner.Size = new Size(1085, 126);
            Banner.TabIndex = 16;
            Banner.TabStop = false;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Font = new Font("Arial", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            btnLimpiar.Location = new Point(541, 481);
            btnLimpiar.Margin = new Padding(3, 2, 3, 2);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(110, 37);
            btnLimpiar.TabIndex = 18;
            btnLimpiar.Text = "&Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            btnLimpiar.Click += btnLimpiar_Click;
            // 
            // pnlAsientos
            // 
            pnlAsientos.BorderStyle = BorderStyle.FixedSingle;
            pnlAsientos.Controls.Add(pictureBox1);
            pnlAsientos.Controls.Add(L5);
            pnlAsientos.Controls.Add(L4);
            pnlAsientos.Controls.Add(L3);
            pnlAsientos.Controls.Add(L2);
            pnlAsientos.Controls.Add(K5);
            pnlAsientos.Controls.Add(K4);
            pnlAsientos.Controls.Add(K3);
            pnlAsientos.Controls.Add(K2);
            pnlAsientos.Controls.Add(J5);
            pnlAsientos.Controls.Add(J4);
            pnlAsientos.Controls.Add(J3);
            pnlAsientos.Controls.Add(J2);
            pnlAsientos.Controls.Add(I5);
            pnlAsientos.Controls.Add(I4);
            pnlAsientos.Controls.Add(I3);
            pnlAsientos.Controls.Add(I2);
            pnlAsientos.Controls.Add(H5);
            pnlAsientos.Controls.Add(H4);
            pnlAsientos.Controls.Add(H3);
            pnlAsientos.Controls.Add(H2);
            pnlAsientos.Controls.Add(G5);
            pnlAsientos.Controls.Add(G4);
            pnlAsientos.Controls.Add(G3);
            pnlAsientos.Controls.Add(G2);
            pnlAsientos.Controls.Add(F5);
            pnlAsientos.Controls.Add(M7);
            pnlAsientos.Controls.Add(M6);
            pnlAsientos.Controls.Add(M5);
            pnlAsientos.Controls.Add(M4);
            pnlAsientos.Controls.Add(F4);
            pnlAsientos.Controls.Add(M3);
            pnlAsientos.Controls.Add(M2);
            pnlAsientos.Controls.Add(F3);
            pnlAsientos.Controls.Add(F2);
            pnlAsientos.Controls.Add(E5);
            pnlAsientos.Controls.Add(E4);
            pnlAsientos.Controls.Add(E3);
            pnlAsientos.Controls.Add(E2);
            pnlAsientos.Controls.Add(D5);
            pnlAsientos.Controls.Add(D4);
            pnlAsientos.Controls.Add(D3);
            pnlAsientos.Controls.Add(D2);
            pnlAsientos.Controls.Add(C5);
            pnlAsientos.Controls.Add(C4);
            pnlAsientos.Controls.Add(C3);
            pnlAsientos.Controls.Add(C2);
            pnlAsientos.Controls.Add(B5);
            pnlAsientos.Controls.Add(B4);
            pnlAsientos.Controls.Add(B3);
            pnlAsientos.Controls.Add(B2);
            pnlAsientos.Controls.Add(A5);
            pnlAsientos.Controls.Add(A4);
            pnlAsientos.Controls.Add(A3);
            pnlAsientos.Controls.Add(A2);
            pnlAsientos.Controls.Add(M1);
            pnlAsientos.Controls.Add(L1);
            pnlAsientos.Controls.Add(K1);
            pnlAsientos.Controls.Add(J1);
            pnlAsientos.Controls.Add(I1);
            pnlAsientos.Controls.Add(H1);
            pnlAsientos.Controls.Add(G1);
            pnlAsientos.Controls.Add(F1);
            pnlAsientos.Controls.Add(E1);
            pnlAsientos.Controls.Add(D1);
            pnlAsientos.Controls.Add(C1);
            pnlAsientos.Controls.Add(B1);
            pnlAsientos.Controls.Add(A1);
            pnlAsientos.Location = new Point(809, 177);
            pnlAsientos.Name = "pnlAsientos";
            pnlAsientos.Size = new Size(264, 381);
            pnlAsientos.TabIndex = 19;
            pnlAsientos.Visible = false;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Silver;
            pictureBox1.Location = new Point(114, 6);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(68, 341);
            pictureBox1.TabIndex = 77;
            pictureBox1.TabStop = false;
            // 
            // L5
            // 
            L5.FlatAppearance.BorderColor = Color.Black;
            L5.FlatStyle = FlatStyle.Flat;
            L5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            L5.Location = new Point(225, 325);
            L5.Name = "L5";
            L5.Size = new Size(31, 23);
            L5.TabIndex = 76;
            L5.Text = "L5";
            L5.UseVisualStyleBackColor = true;
            // 
            // L4
            // 
            L4.FlatAppearance.BorderColor = Color.Black;
            L4.FlatStyle = FlatStyle.Flat;
            L4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            L4.Location = new Point(188, 325);
            L4.Name = "L4";
            L4.Size = new Size(31, 23);
            L4.TabIndex = 75;
            L4.Text = "L4";
            L4.UseVisualStyleBackColor = true;
            // 
            // L3
            // 
            L3.FlatAppearance.BorderColor = Color.Black;
            L3.FlatStyle = FlatStyle.Flat;
            L3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            L3.Location = new Point(77, 325);
            L3.Name = "L3";
            L3.Size = new Size(31, 23);
            L3.TabIndex = 74;
            L3.Text = "L3";
            L3.UseVisualStyleBackColor = true;
            // 
            // L2
            // 
            L2.FlatAppearance.BorderColor = Color.Black;
            L2.FlatStyle = FlatStyle.Flat;
            L2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            L2.Location = new Point(40, 325);
            L2.Name = "L2";
            L2.Size = new Size(31, 23);
            L2.TabIndex = 73;
            L2.Text = "L2";
            L2.UseVisualStyleBackColor = true;
            // 
            // K5
            // 
            K5.FlatAppearance.BorderColor = Color.Black;
            K5.FlatStyle = FlatStyle.Flat;
            K5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            K5.Location = new Point(225, 296);
            K5.Name = "K5";
            K5.Size = new Size(31, 23);
            K5.TabIndex = 72;
            K5.Text = "K5";
            K5.UseVisualStyleBackColor = true;
            // 
            // K4
            // 
            K4.FlatAppearance.BorderColor = Color.Black;
            K4.FlatStyle = FlatStyle.Flat;
            K4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            K4.Location = new Point(188, 296);
            K4.Name = "K4";
            K4.Size = new Size(31, 23);
            K4.TabIndex = 71;
            K4.Text = "K4";
            K4.UseVisualStyleBackColor = true;
            // 
            // K3
            // 
            K3.FlatAppearance.BorderColor = Color.Black;
            K3.FlatStyle = FlatStyle.Flat;
            K3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            K3.Location = new Point(77, 296);
            K3.Name = "K3";
            K3.Size = new Size(31, 23);
            K3.TabIndex = 70;
            K3.Text = "K3";
            K3.UseVisualStyleBackColor = true;
            // 
            // K2
            // 
            K2.FlatAppearance.BorderColor = Color.Black;
            K2.FlatStyle = FlatStyle.Flat;
            K2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            K2.Location = new Point(40, 296);
            K2.Name = "K2";
            K2.Size = new Size(31, 23);
            K2.TabIndex = 69;
            K2.Text = "K2";
            K2.UseVisualStyleBackColor = true;
            // 
            // J5
            // 
            J5.FlatAppearance.BorderColor = Color.Black;
            J5.FlatStyle = FlatStyle.Flat;
            J5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            J5.Location = new Point(225, 267);
            J5.Name = "J5";
            J5.Size = new Size(31, 23);
            J5.TabIndex = 68;
            J5.Text = "J5";
            J5.UseVisualStyleBackColor = true;
            // 
            // J4
            // 
            J4.FlatAppearance.BorderColor = Color.Black;
            J4.FlatStyle = FlatStyle.Flat;
            J4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            J4.Location = new Point(188, 267);
            J4.Name = "J4";
            J4.Size = new Size(31, 23);
            J4.TabIndex = 67;
            J4.Text = "J4";
            J4.UseVisualStyleBackColor = true;
            // 
            // J3
            // 
            J3.FlatAppearance.BorderColor = Color.Black;
            J3.FlatStyle = FlatStyle.Flat;
            J3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            J3.Location = new Point(77, 267);
            J3.Name = "J3";
            J3.Size = new Size(31, 23);
            J3.TabIndex = 66;
            J3.Text = "J3";
            J3.UseVisualStyleBackColor = true;
            // 
            // J2
            // 
            J2.FlatAppearance.BorderColor = Color.Black;
            J2.FlatStyle = FlatStyle.Flat;
            J2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            J2.Location = new Point(40, 267);
            J2.Name = "J2";
            J2.Size = new Size(31, 23);
            J2.TabIndex = 65;
            J2.Text = "J2";
            J2.UseVisualStyleBackColor = true;
            // 
            // I5
            // 
            I5.FlatAppearance.BorderColor = Color.Black;
            I5.FlatStyle = FlatStyle.Flat;
            I5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            I5.Location = new Point(225, 238);
            I5.Name = "I5";
            I5.Size = new Size(31, 23);
            I5.TabIndex = 64;
            I5.Text = "I5";
            I5.UseVisualStyleBackColor = true;
            // 
            // I4
            // 
            I4.FlatAppearance.BorderColor = Color.Black;
            I4.FlatStyle = FlatStyle.Flat;
            I4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            I4.Location = new Point(188, 238);
            I4.Name = "I4";
            I4.Size = new Size(31, 23);
            I4.TabIndex = 63;
            I4.Text = "I4";
            I4.UseVisualStyleBackColor = true;
            // 
            // I3
            // 
            I3.FlatAppearance.BorderColor = Color.Black;
            I3.FlatStyle = FlatStyle.Flat;
            I3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            I3.Location = new Point(77, 238);
            I3.Name = "I3";
            I3.Size = new Size(31, 23);
            I3.TabIndex = 62;
            I3.Text = "I3";
            I3.UseVisualStyleBackColor = true;
            // 
            // I2
            // 
            I2.FlatAppearance.BorderColor = Color.Black;
            I2.FlatStyle = FlatStyle.Flat;
            I2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            I2.Location = new Point(40, 238);
            I2.Name = "I2";
            I2.Size = new Size(31, 23);
            I2.TabIndex = 61;
            I2.Text = "I2";
            I2.UseVisualStyleBackColor = true;
            // 
            // H5
            // 
            H5.FlatAppearance.BorderColor = Color.Black;
            H5.FlatStyle = FlatStyle.Flat;
            H5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            H5.Location = new Point(225, 209);
            H5.Name = "H5";
            H5.Size = new Size(31, 23);
            H5.TabIndex = 60;
            H5.Text = "H5";
            H5.UseVisualStyleBackColor = true;
            // 
            // H4
            // 
            H4.FlatAppearance.BorderColor = Color.Black;
            H4.FlatStyle = FlatStyle.Flat;
            H4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            H4.Location = new Point(188, 209);
            H4.Name = "H4";
            H4.Size = new Size(31, 23);
            H4.TabIndex = 59;
            H4.Text = "H4";
            H4.UseVisualStyleBackColor = true;
            // 
            // H3
            // 
            H3.FlatAppearance.BorderColor = Color.Black;
            H3.FlatStyle = FlatStyle.Flat;
            H3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            H3.Location = new Point(77, 209);
            H3.Name = "H3";
            H3.Size = new Size(31, 23);
            H3.TabIndex = 58;
            H3.Text = "H3";
            H3.UseVisualStyleBackColor = true;
            // 
            // H2
            // 
            H2.FlatAppearance.BorderColor = Color.Black;
            H2.FlatStyle = FlatStyle.Flat;
            H2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            H2.Location = new Point(40, 209);
            H2.Name = "H2";
            H2.Size = new Size(31, 23);
            H2.TabIndex = 57;
            H2.Text = "H2";
            H2.UseVisualStyleBackColor = true;
            // 
            // G5
            // 
            G5.FlatAppearance.BorderColor = Color.Black;
            G5.FlatStyle = FlatStyle.Flat;
            G5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            G5.Location = new Point(225, 180);
            G5.Name = "G5";
            G5.Size = new Size(31, 23);
            G5.TabIndex = 56;
            G5.Text = "G5";
            G5.UseVisualStyleBackColor = true;
            // 
            // G4
            // 
            G4.FlatAppearance.BorderColor = Color.Black;
            G4.FlatStyle = FlatStyle.Flat;
            G4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            G4.Location = new Point(188, 180);
            G4.Name = "G4";
            G4.Size = new Size(31, 23);
            G4.TabIndex = 55;
            G4.Text = "G4";
            G4.UseVisualStyleBackColor = true;
            // 
            // G3
            // 
            G3.FlatAppearance.BorderColor = Color.Black;
            G3.FlatStyle = FlatStyle.Flat;
            G3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            G3.Location = new Point(77, 180);
            G3.Name = "G3";
            G3.Size = new Size(31, 23);
            G3.TabIndex = 54;
            G3.Text = "G3";
            G3.UseVisualStyleBackColor = true;
            // 
            // G2
            // 
            G2.FlatAppearance.BorderColor = Color.Black;
            G2.FlatStyle = FlatStyle.Flat;
            G2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            G2.Location = new Point(40, 178);
            G2.Name = "G2";
            G2.Size = new Size(31, 23);
            G2.TabIndex = 53;
            G2.Text = "G2";
            G2.UseVisualStyleBackColor = true;
            // 
            // F5
            // 
            F5.FlatAppearance.BorderColor = Color.Black;
            F5.FlatStyle = FlatStyle.Flat;
            F5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            F5.Location = new Point(225, 151);
            F5.Name = "F5";
            F5.Size = new Size(31, 23);
            F5.TabIndex = 52;
            F5.Text = "F5";
            F5.UseVisualStyleBackColor = true;
            // 
            // M7
            // 
            M7.FlatAppearance.BorderColor = Color.Black;
            M7.FlatStyle = FlatStyle.Flat;
            M7.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M7.Location = new Point(225, 353);
            M7.Name = "M7";
            M7.Size = new Size(31, 23);
            M7.TabIndex = 51;
            M7.Text = "M7";
            M7.UseVisualStyleBackColor = true;
            // 
            // M6
            // 
            M6.FlatAppearance.BorderColor = Color.Black;
            M6.FlatStyle = FlatStyle.Flat;
            M6.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M6.Location = new Point(188, 353);
            M6.Name = "M6";
            M6.Size = new Size(31, 23);
            M6.TabIndex = 50;
            M6.Text = "M6";
            M6.UseVisualStyleBackColor = true;
            // 
            // M5
            // 
            M5.FlatAppearance.BorderColor = Color.Black;
            M5.FlatStyle = FlatStyle.Flat;
            M5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M5.Location = new Point(151, 353);
            M5.Name = "M5";
            M5.Size = new Size(31, 23);
            M5.TabIndex = 49;
            M5.Text = "M5";
            M5.UseVisualStyleBackColor = true;
            // 
            // M4
            // 
            M4.FlatAppearance.BorderColor = Color.Black;
            M4.FlatStyle = FlatStyle.Flat;
            M4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M4.Location = new Point(114, 353);
            M4.Name = "M4";
            M4.Size = new Size(31, 23);
            M4.TabIndex = 48;
            M4.Text = "M4";
            M4.UseVisualStyleBackColor = true;
            // 
            // F4
            // 
            F4.FlatAppearance.BorderColor = Color.Black;
            F4.FlatStyle = FlatStyle.Flat;
            F4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            F4.Location = new Point(188, 151);
            F4.Name = "F4";
            F4.Size = new Size(31, 23);
            F4.TabIndex = 48;
            F4.Text = "F4";
            F4.UseVisualStyleBackColor = true;
            // 
            // M3
            // 
            M3.FlatAppearance.BorderColor = Color.Black;
            M3.FlatStyle = FlatStyle.Flat;
            M3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M3.Location = new Point(77, 353);
            M3.Name = "M3";
            M3.Size = new Size(31, 23);
            M3.TabIndex = 47;
            M3.Text = "M3";
            M3.UseVisualStyleBackColor = true;
            // 
            // M2
            // 
            M2.FlatAppearance.BorderColor = Color.Black;
            M2.FlatStyle = FlatStyle.Flat;
            M2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M2.Location = new Point(40, 354);
            M2.Name = "M2";
            M2.Size = new Size(31, 23);
            M2.TabIndex = 46;
            M2.Text = "M2";
            M2.UseVisualStyleBackColor = true;
            // 
            // F3
            // 
            F3.FlatAppearance.BorderColor = Color.Black;
            F3.FlatStyle = FlatStyle.Flat;
            F3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            F3.Location = new Point(77, 151);
            F3.Name = "F3";
            F3.Size = new Size(31, 23);
            F3.TabIndex = 45;
            F3.Text = "F3";
            F3.UseVisualStyleBackColor = true;
            // 
            // F2
            // 
            F2.FlatAppearance.BorderColor = Color.Black;
            F2.FlatStyle = FlatStyle.Flat;
            F2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            F2.Location = new Point(40, 151);
            F2.Name = "F2";
            F2.Size = new Size(31, 23);
            F2.TabIndex = 44;
            F2.Text = "F2";
            F2.UseVisualStyleBackColor = true;
            // 
            // E5
            // 
            E5.FlatAppearance.BorderColor = Color.Black;
            E5.FlatStyle = FlatStyle.Flat;
            E5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            E5.Location = new Point(225, 122);
            E5.Name = "E5";
            E5.Size = new Size(31, 23);
            E5.TabIndex = 43;
            E5.Text = "E5";
            E5.UseVisualStyleBackColor = true;
            // 
            // E4
            // 
            E4.FlatAppearance.BorderColor = Color.Black;
            E4.FlatStyle = FlatStyle.Flat;
            E4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            E4.Location = new Point(188, 122);
            E4.Name = "E4";
            E4.Size = new Size(31, 23);
            E4.TabIndex = 42;
            E4.Text = "E4";
            E4.UseVisualStyleBackColor = true;
            // 
            // E3
            // 
            E3.FlatAppearance.BorderColor = Color.Black;
            E3.FlatStyle = FlatStyle.Flat;
            E3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            E3.Location = new Point(77, 122);
            E3.Name = "E3";
            E3.Size = new Size(31, 23);
            E3.TabIndex = 41;
            E3.Text = "E3";
            E3.UseVisualStyleBackColor = true;
            // 
            // E2
            // 
            E2.FlatAppearance.BorderColor = Color.Black;
            E2.FlatStyle = FlatStyle.Flat;
            E2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            E2.Location = new Point(40, 123);
            E2.Name = "E2";
            E2.Size = new Size(31, 23);
            E2.TabIndex = 40;
            E2.Text = "E2";
            E2.UseVisualStyleBackColor = true;
            // 
            // D5
            // 
            D5.FlatAppearance.BorderColor = Color.Black;
            D5.FlatStyle = FlatStyle.Flat;
            D5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            D5.Location = new Point(225, 94);
            D5.Name = "D5";
            D5.Size = new Size(31, 23);
            D5.TabIndex = 39;
            D5.Text = "D5";
            D5.UseVisualStyleBackColor = true;
            // 
            // D4
            // 
            D4.FlatAppearance.BorderColor = Color.Black;
            D4.FlatStyle = FlatStyle.Flat;
            D4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            D4.Location = new Point(188, 94);
            D4.Name = "D4";
            D4.Size = new Size(31, 23);
            D4.TabIndex = 38;
            D4.Text = "D4";
            D4.UseVisualStyleBackColor = true;
            // 
            // D3
            // 
            D3.FlatAppearance.BorderColor = Color.Black;
            D3.FlatStyle = FlatStyle.Flat;
            D3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            D3.Location = new Point(77, 93);
            D3.Name = "D3";
            D3.Size = new Size(31, 23);
            D3.TabIndex = 37;
            D3.Text = "D3";
            D3.UseVisualStyleBackColor = true;
            // 
            // D2
            // 
            D2.FlatAppearance.BorderColor = Color.Black;
            D2.FlatStyle = FlatStyle.Flat;
            D2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            D2.Location = new Point(40, 94);
            D2.Name = "D2";
            D2.Size = new Size(31, 23);
            D2.TabIndex = 36;
            D2.Text = "D2";
            D2.UseVisualStyleBackColor = true;
            // 
            // C5
            // 
            C5.FlatAppearance.BorderColor = Color.Black;
            C5.FlatStyle = FlatStyle.Flat;
            C5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            C5.Location = new Point(225, 64);
            C5.Name = "C5";
            C5.Size = new Size(31, 23);
            C5.TabIndex = 35;
            C5.Text = "C5";
            C5.UseVisualStyleBackColor = true;
            // 
            // C4
            // 
            C4.FlatAppearance.BorderColor = Color.Black;
            C4.FlatStyle = FlatStyle.Flat;
            C4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            C4.Location = new Point(188, 64);
            C4.Name = "C4";
            C4.Size = new Size(31, 23);
            C4.TabIndex = 34;
            C4.Text = "C4";
            C4.UseVisualStyleBackColor = true;
            // 
            // C3
            // 
            C3.FlatAppearance.BorderColor = Color.Black;
            C3.FlatStyle = FlatStyle.Flat;
            C3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            C3.Location = new Point(77, 64);
            C3.Name = "C3";
            C3.Size = new Size(31, 23);
            C3.TabIndex = 33;
            C3.Text = "C3";
            C3.UseVisualStyleBackColor = true;
            // 
            // C2
            // 
            C2.FlatAppearance.BorderColor = Color.Black;
            C2.FlatStyle = FlatStyle.Flat;
            C2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            C2.Location = new Point(40, 64);
            C2.Name = "C2";
            C2.Size = new Size(31, 23);
            C2.TabIndex = 20;
            C2.Text = "C2";
            C2.UseVisualStyleBackColor = true;
            // 
            // B5
            // 
            B5.FlatAppearance.BorderColor = Color.Black;
            B5.FlatStyle = FlatStyle.Flat;
            B5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            B5.Location = new Point(225, 35);
            B5.Name = "B5";
            B5.Size = new Size(31, 23);
            B5.TabIndex = 32;
            B5.Text = "B5";
            B5.UseVisualStyleBackColor = true;
            // 
            // B4
            // 
            B4.FlatAppearance.BorderColor = Color.Black;
            B4.FlatStyle = FlatStyle.Flat;
            B4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            B4.Location = new Point(188, 35);
            B4.Name = "B4";
            B4.Size = new Size(31, 23);
            B4.TabIndex = 20;
            B4.Text = "B4";
            B4.UseVisualStyleBackColor = true;
            // 
            // B3
            // 
            B3.FlatAppearance.BorderColor = Color.Black;
            B3.FlatStyle = FlatStyle.Flat;
            B3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            B3.Location = new Point(77, 35);
            B3.Name = "B3";
            B3.Size = new Size(31, 23);
            B3.TabIndex = 20;
            B3.Text = "B3";
            B3.UseVisualStyleBackColor = true;
            // 
            // B2
            // 
            B2.FlatAppearance.BorderColor = Color.Black;
            B2.FlatStyle = FlatStyle.Flat;
            B2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            B2.Location = new Point(40, 35);
            B2.Name = "B2";
            B2.Size = new Size(31, 23);
            B2.TabIndex = 20;
            B2.Text = "B2";
            B2.UseVisualStyleBackColor = true;
            // 
            // A5
            // 
            A5.FlatAppearance.BorderColor = Color.Black;
            A5.FlatStyle = FlatStyle.Flat;
            A5.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            A5.Location = new Point(225, 6);
            A5.Name = "A5";
            A5.Size = new Size(31, 23);
            A5.TabIndex = 31;
            A5.Text = "A5";
            A5.UseVisualStyleBackColor = true;
            // 
            // A4
            // 
            A4.FlatAppearance.BorderColor = Color.Black;
            A4.FlatStyle = FlatStyle.Flat;
            A4.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            A4.Location = new Point(188, 6);
            A4.Name = "A4";
            A4.Size = new Size(31, 23);
            A4.TabIndex = 30;
            A4.Text = "A4";
            A4.UseVisualStyleBackColor = true;
            // 
            // A3
            // 
            A3.FlatAppearance.BorderColor = Color.Black;
            A3.FlatStyle = FlatStyle.Flat;
            A3.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            A3.Location = new Point(77, 6);
            A3.Name = "A3";
            A3.Size = new Size(31, 23);
            A3.TabIndex = 20;
            A3.Text = "A3";
            A3.UseVisualStyleBackColor = true;
            // 
            // A2
            // 
            A2.FlatAppearance.BorderColor = Color.Black;
            A2.FlatStyle = FlatStyle.Flat;
            A2.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            A2.Location = new Point(40, 6);
            A2.Name = "A2";
            A2.Size = new Size(31, 23);
            A2.TabIndex = 20;
            A2.Text = "A2";
            A2.UseVisualStyleBackColor = true;
            // 
            // M1
            // 
            M1.FlatAppearance.BorderColor = Color.Black;
            M1.FlatStyle = FlatStyle.Flat;
            M1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            M1.Location = new Point(3, 354);
            M1.Name = "M1";
            M1.Size = new Size(31, 23);
            M1.TabIndex = 29;
            M1.Text = "M1";
            M1.UseVisualStyleBackColor = true;
            // 
            // L1
            // 
            L1.FlatAppearance.BorderColor = Color.Black;
            L1.FlatStyle = FlatStyle.Flat;
            L1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            L1.Location = new Point(3, 325);
            L1.Name = "L1";
            L1.Size = new Size(31, 23);
            L1.TabIndex = 28;
            L1.Text = "L1";
            L1.UseVisualStyleBackColor = true;
            // 
            // K1
            // 
            K1.FlatAppearance.BorderColor = Color.Black;
            K1.FlatStyle = FlatStyle.Flat;
            K1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            K1.Location = new Point(3, 296);
            K1.Name = "K1";
            K1.Size = new Size(31, 23);
            K1.TabIndex = 27;
            K1.Text = "K1";
            K1.UseVisualStyleBackColor = true;
            // 
            // J1
            // 
            J1.FlatAppearance.BorderColor = Color.Black;
            J1.FlatStyle = FlatStyle.Flat;
            J1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            J1.Location = new Point(3, 267);
            J1.Name = "J1";
            J1.Size = new Size(31, 23);
            J1.TabIndex = 26;
            J1.Text = "J1";
            J1.UseVisualStyleBackColor = true;
            // 
            // I1
            // 
            I1.FlatAppearance.BorderColor = Color.Black;
            I1.FlatStyle = FlatStyle.Flat;
            I1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            I1.Location = new Point(3, 238);
            I1.Name = "I1";
            I1.Size = new Size(31, 23);
            I1.TabIndex = 25;
            I1.Text = "I1";
            I1.UseVisualStyleBackColor = true;
            // 
            // H1
            // 
            H1.FlatAppearance.BorderColor = Color.Black;
            H1.FlatStyle = FlatStyle.Flat;
            H1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            H1.Location = new Point(3, 209);
            H1.Name = "H1";
            H1.Size = new Size(31, 23);
            H1.TabIndex = 24;
            H1.Text = "H1";
            H1.UseVisualStyleBackColor = true;
            // 
            // G1
            // 
            G1.FlatAppearance.BorderColor = Color.Black;
            G1.FlatStyle = FlatStyle.Flat;
            G1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            G1.Location = new Point(3, 180);
            G1.Name = "G1";
            G1.Size = new Size(31, 23);
            G1.TabIndex = 23;
            G1.Text = "G1";
            G1.UseVisualStyleBackColor = true;
            // 
            // F1
            // 
            F1.FlatAppearance.BorderColor = Color.Black;
            F1.FlatStyle = FlatStyle.Flat;
            F1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            F1.Location = new Point(3, 151);
            F1.Name = "F1";
            F1.Size = new Size(31, 23);
            F1.TabIndex = 22;
            F1.Text = "F1";
            F1.UseVisualStyleBackColor = true;
            // 
            // E1
            // 
            E1.FlatAppearance.BorderColor = Color.Black;
            E1.FlatStyle = FlatStyle.Flat;
            E1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            E1.Location = new Point(3, 122);
            E1.Name = "E1";
            E1.Size = new Size(31, 23);
            E1.TabIndex = 21;
            E1.Text = "E1";
            E1.UseVisualStyleBackColor = true;
            // 
            // D1
            // 
            D1.FlatAppearance.BorderColor = Color.Black;
            D1.FlatStyle = FlatStyle.Flat;
            D1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            D1.Location = new Point(3, 93);
            D1.Name = "D1";
            D1.Size = new Size(31, 23);
            D1.TabIndex = 20;
            D1.Text = "D1";
            D1.UseVisualStyleBackColor = true;
            // 
            // C1
            // 
            C1.FlatAppearance.BorderColor = Color.Black;
            C1.FlatStyle = FlatStyle.Flat;
            C1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            C1.Location = new Point(3, 64);
            C1.Name = "C1";
            C1.Size = new Size(31, 23);
            C1.TabIndex = 2;
            C1.Text = "C1";
            C1.UseVisualStyleBackColor = true;
            // 
            // B1
            // 
            B1.FlatAppearance.BorderColor = Color.Black;
            B1.FlatStyle = FlatStyle.Flat;
            B1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            B1.Location = new Point(3, 35);
            B1.Name = "B1";
            B1.Size = new Size(31, 23);
            B1.TabIndex = 1;
            B1.Text = "B1";
            B1.UseVisualStyleBackColor = true;
            // 
            // A1
            // 
            A1.FlatAppearance.BorderColor = Color.Black;
            A1.FlatStyle = FlatStyle.Flat;
            A1.Font = new Font("Arial", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            A1.Location = new Point(3, 6);
            A1.Name = "A1";
            A1.Size = new Size(31, 23);
            A1.TabIndex = 0;
            A1.Text = "A1";
            A1.UseVisualStyleBackColor = true;
            // 
            // lblBanner
            // 
            lblBanner.AutoSize = true;
            lblBanner.BackColor = Color.Transparent;
            lblBanner.Font = new Font("Arial Black", 27.75F, FontStyle.Bold, GraphicsUnit.Point);
            lblBanner.Location = new Point(466, 32);
            lblBanner.Name = "lblBanner";
            lblBanner.Size = new Size(207, 52);
            lblBanner.TabIndex = 20;
            lblBanner.Text = "Boletería";
            // 
            // Frm_Cliente
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1085, 591);
            Controls.Add(lblBanner);
            Controls.Add(pnlAsientos);
            Controls.Add(btnLimpiar);
            Controls.Add(Banner);
            Controls.Add(txtBoxMonto);
            Controls.Add(lblText5);
            Controls.Add(txtBoxFila2);
            Controls.Add(txtBoxFila1);
            Controls.Add(lblText4);
            Controls.Add(txtRuta);
            Controls.Add(lblText3);
            Controls.Add(lblEstado);
            Controls.Add(lblText1);
            Controls.Add(lblText2);
            Controls.Add(Txt_Servidor);
            Controls.Add(Btn_Desconectar);
            Controls.Add(Btn_Conectar);
            Controls.Add(Bnt_Enviar);
            Controls.Add(Txt_Mensaje);
            Margin = new Padding(3, 2, 3, 2);
            Name = "Frm_Cliente";
            Text = "Peticiones de Cliente";
            ((System.ComponentModel.ISupportInitialize)Banner).EndInit();
            pnlAsientos.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox Txt_Mensaje;
        private Button Bnt_Enviar;
        private Button Btn_Conectar;
        private Button Btn_Desconectar;
        private TextBox Txt_Servidor;
        private Label lblText2;
        private Label lblText1;
        private Label lblEstado;
        private Label lblText3;
        private TextBox txtRuta;
        private Label lblText4;
        private TextBox txtBoxFila1;
        private TextBox txtBoxFila2;
        private Label lblText5;
        private TextBox txtBoxMonto;
        private PictureBox Banner;
        private Button btnLimpiar;
        private Panel pnlAsientos;
        private Button H1;
        private Button G1;
        private Button F1;
        private Button E1;
        private Button D1;
        private Button C1;
        private Button B1;
        private Button A1;
        private Button A3;
        private Button A2;
        private Button M1;
        private Button L1;
        private Button K1;
        private Button J1;
        private Button I1;
        private Button B3;
        private Button B2;
        private Button A5;
        private Button A4;
        private Button D4;
        private Button D3;
        private Button D2;
        private Button C5;
        private Button C4;
        private Button C3;
        private Button C2;
        private Button B5;
        private Button B4;
        private Button D5;
        private Button G5;
        private Button G4;
        private Button G3;
        private Button G2;
        private Button F5;
        private Button M7;
        private Button M6;
        private Button M5;
        private Button M4;
        private Button F4;
        private Button M3;
        private Button M2;
        private Button F3;
        private Button F2;
        private Button E5;
        private Button E4;
        private Button E3;
        private Button E2;
        private Button L5;
        private Button L4;
        private Button L3;
        private Button L2;
        private Button K5;
        private Button K4;
        private Button K3;
        private Button K2;
        private Button J5;
        private Button J4;
        private Button J3;
        private Button J2;
        private Button I5;
        private Button I4;
        private Button I3;
        private Button I2;
        private Button H5;
        private Button H4;
        private Button H3;
        private Button H2;
        private PictureBox pictureBox1;
        private Label lblBanner;
    }
}