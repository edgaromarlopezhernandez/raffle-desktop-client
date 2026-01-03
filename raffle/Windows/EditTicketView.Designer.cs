namespace Raffle.Windows
{
    partial class EditTicketView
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
            txtParticipantEmail = new TextBox();
            label2 = new Label();
            btnSaveTicket = new Button();
            txbParticipantCelularPhone = new TextBox();
            label10 = new Label();
            txbParticipantMothersLastName = new TextBox();
            label9 = new Label();
            txbParticipantLastName = new TextBox();
            label8 = new Label();
            txbParticipantName = new TextBox();
            label7 = new Label();
            label6 = new Label();
            lblPossibleSellDate = new Label();
            lblTicketStatus = new Label();
            lblTicketNumber = new Label();
            btnExit = new Button();
            label1 = new Label();
            btnFreeTicket = new Button();
            SuspendLayout();
            // 
            // txtParticipantEmail
            // 
            txtParticipantEmail.Location = new Point(635, 760);
            txtParticipantEmail.Name = "txtParticipantEmail";
            txtParticipantEmail.Size = new Size(237, 23);
            txtParticipantEmail.TabIndex = 34;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(635, 742);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 33;
            label2.Text = "Email";
            // 
            // btnSaveTicket
            // 
            btnSaveTicket.Location = new Point(635, 875);
            btnSaveTicket.Name = "btnSaveTicket";
            btnSaveTicket.Size = new Size(188, 45);
            btnSaveTicket.TabIndex = 32;
            btnSaveTicket.Text = "Guardar";
            btnSaveTicket.UseVisualStyleBackColor = true;
            btnSaveTicket.Click += btnSaveTicket_Click;
            // 
            // txbParticipantCelularPhone
            // 
            txbParticipantCelularPhone.Location = new Point(1041, 650);
            txbParticipantCelularPhone.Name = "txbParticipantCelularPhone";
            txbParticipantCelularPhone.Size = new Size(237, 23);
            txbParticipantCelularPhone.TabIndex = 31;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1041, 632);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 30;
            label10.Text = "Celular";
            // 
            // txbParticipantMothersLastName
            // 
            txbParticipantMothersLastName.Location = new Point(635, 650);
            txbParticipantMothersLastName.Name = "txbParticipantMothersLastName";
            txbParticipantMothersLastName.Size = new Size(237, 23);
            txbParticipantMothersLastName.TabIndex = 29;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(1041, 517);
            label9.Name = "label9";
            label9.Size = new Size(95, 15);
            label9.TabIndex = 28;
            label9.Text = "Apellido Paterno";
            // 
            // txbParticipantLastName
            // 
            txbParticipantLastName.Location = new Point(1041, 535);
            txbParticipantLastName.Name = "txbParticipantLastName";
            txbParticipantLastName.Size = new Size(237, 23);
            txbParticipantLastName.TabIndex = 27;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(635, 632);
            label8.Name = "label8";
            label8.Size = new Size(99, 15);
            label8.TabIndex = 26;
            label8.Text = "Apellido Materno";
            // 
            // txbParticipantName
            // 
            txbParticipantName.Location = new Point(635, 535);
            txbParticipantName.Name = "txbParticipantName";
            txbParticipantName.Size = new Size(237, 23);
            txbParticipantName.TabIndex = 25;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(635, 517);
            label7.Name = "label7";
            label7.Size = new Size(64, 15);
            label7.TabIndex = 24;
            label7.Text = "Nombre(s)";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(635, 428);
            label6.Name = "label6";
            label6.Size = new Size(125, 15);
            label6.TabIndex = 23;
            label6.Text = "Datos del participante:";
            // 
            // lblPossibleSellDate
            // 
            lblPossibleSellDate.AutoSize = true;
            lblPossibleSellDate.Location = new Point(1041, 240);
            lblPossibleSellDate.Name = "lblPossibleSellDate";
            lblPossibleSellDate.Size = new Size(92, 15);
            lblPossibleSellDate.TabIndex = 22;
            lblPossibleSellDate.Text = "Fecha de venta: ";
            // 
            // lblTicketStatus
            // 
            lblTicketStatus.AutoSize = true;
            lblTicketStatus.Location = new Point(635, 329);
            lblTicketStatus.Name = "lblTicketStatus";
            lblTicketStatus.Size = new Size(45, 15);
            lblTicketStatus.TabIndex = 21;
            lblTicketStatus.Text = "Status: ";
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new Point(635, 240);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(105, 15);
            lblTicketNumber.TabIndex = 20;
            lblTicketNumber.Text = "Numero de ticket: ";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(1090, 875);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(188, 45);
            btnExit.TabIndex = 19;
            btnExit.Text = "Salir";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(722, 61);
            label1.Name = "label1";
            label1.Size = new Size(484, 86);
            label1.TabIndex = 18;
            label1.Text = "EDITAR BOLETO";
            // 
            // btnFreeTicket
            // 
            btnFreeTicket.Location = new Point(1353, 314);
            btnFreeTicket.Name = "btnFreeTicket";
            btnFreeTicket.Size = new Size(188, 45);
            btnFreeTicket.TabIndex = 35;
            btnFreeTicket.Text = "Liberar Ticket";
            btnFreeTicket.UseVisualStyleBackColor = true;
            btnFreeTicket.Click += btnFreeTicket_Click;
            // 
            // EditTicketView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1913, 981);
            ControlBox = false;
            Controls.Add(btnFreeTicket);
            Controls.Add(txtParticipantEmail);
            Controls.Add(label2);
            Controls.Add(btnSaveTicket);
            Controls.Add(txbParticipantCelularPhone);
            Controls.Add(label10);
            Controls.Add(txbParticipantMothersLastName);
            Controls.Add(label9);
            Controls.Add(txbParticipantLastName);
            Controls.Add(label8);
            Controls.Add(txbParticipantName);
            Controls.Add(label7);
            Controls.Add(label6);
            Controls.Add(lblPossibleSellDate);
            Controls.Add(lblTicketStatus);
            Controls.Add(lblTicketNumber);
            Controls.Add(btnExit);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            HelpButton = true;
            Name = "EditTicketView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "EditTicketView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtParticipantEmail;
        private Label label2;
        private Button btnSaveTicket;
        private TextBox txbParticipantCelularPhone;
        private Label label10;
        private TextBox txbParticipantMothersLastName;
        private Label label9;
        private TextBox txbParticipantLastName;
        private Label label8;
        private TextBox txbParticipantName;
        private Label label7;
        private Label label6;
        private Label lblPossibleSellDate;
        private Label lblTicketStatus;
        private Label lblTicketNumber;
        private Button btnExit;
        private Label label1;
        private Button btnFreeTicket;
    }
}