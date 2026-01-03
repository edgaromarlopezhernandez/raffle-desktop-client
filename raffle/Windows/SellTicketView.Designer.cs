namespace Raffle.Windows
{
    partial class SellTicketView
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
            btnExit = new Button();
            lblTicketNumber = new Label();
            lblTicketStatus = new Label();
            lblPossibleSellDate = new Label();
            label6 = new Label();
            label7 = new Label();
            txbParticipantName = new TextBox();
            txbParticipantLastName = new TextBox();
            label8 = new Label();
            txbParticipantMothersLastName = new TextBox();
            label9 = new Label();
            txbParticipantCelularPhone = new TextBox();
            label10 = new Label();
            btnSellTicket = new Button();
            txtParticipantEmail = new TextBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(761, 26);
            label1.Name = "label1";
            label1.Size = new Size(516, 86);
            label1.TabIndex = 0;
            label1.Text = "VENDER BOLETO";
            // 
            // btnExit
            // 
            btnExit.Location = new Point(1019, 840);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(188, 45);
            btnExit.TabIndex = 1;
            btnExit.Text = "Salir";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblTicketNumber
            // 
            lblTicketNumber.AutoSize = true;
            lblTicketNumber.Location = new Point(674, 205);
            lblTicketNumber.Name = "lblTicketNumber";
            lblTicketNumber.Size = new Size(105, 15);
            lblTicketNumber.TabIndex = 2;
            lblTicketNumber.Text = "Numero de ticket: ";
            // 
            // lblTicketStatus
            // 
            lblTicketStatus.AutoSize = true;
            lblTicketStatus.Location = new Point(674, 294);
            lblTicketStatus.Name = "lblTicketStatus";
            lblTicketStatus.Size = new Size(45, 15);
            lblTicketStatus.TabIndex = 3;
            lblTicketStatus.Text = "Status: ";
            // 
            // lblPossibleSellDate
            // 
            lblPossibleSellDate.AutoSize = true;
            lblPossibleSellDate.Location = new Point(1080, 205);
            lblPossibleSellDate.Name = "lblPossibleSellDate";
            lblPossibleSellDate.Size = new Size(92, 15);
            lblPossibleSellDate.TabIndex = 4;
            lblPossibleSellDate.Text = "Fecha de venta: ";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(674, 393);
            label6.Name = "label6";
            label6.Size = new Size(125, 15);
            label6.TabIndex = 6;
            label6.Text = "Datos del participante:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(674, 482);
            label7.Name = "label7";
            label7.Size = new Size(64, 15);
            label7.TabIndex = 7;
            label7.Text = "Nombre(s)";
            // 
            // txbParticipantName
            // 
            txbParticipantName.Location = new Point(674, 500);
            txbParticipantName.Name = "txbParticipantName";
            txbParticipantName.Size = new Size(237, 23);
            txbParticipantName.TabIndex = 8;
            // 
            // txbParticipantLastName
            // 
            txbParticipantLastName.Location = new Point(1080, 500);
            txbParticipantLastName.Name = "txbParticipantLastName";
            txbParticipantLastName.Size = new Size(237, 23);
            txbParticipantLastName.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(674, 597);
            label8.Name = "label8";
            label8.Size = new Size(99, 15);
            label8.TabIndex = 9;
            label8.Text = "Apellido Materno";
            // 
            // txbParticipantMothersLastName
            // 
            txbParticipantMothersLastName.Location = new Point(674, 615);
            txbParticipantMothersLastName.Name = "txbParticipantMothersLastName";
            txbParticipantMothersLastName.Size = new Size(237, 23);
            txbParticipantMothersLastName.TabIndex = 12;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(1080, 482);
            label9.Name = "label9";
            label9.Size = new Size(95, 15);
            label9.TabIndex = 11;
            label9.Text = "Apellido Paterno";
            // 
            // txbParticipantCelularPhone
            // 
            txbParticipantCelularPhone.Location = new Point(1080, 615);
            txbParticipantCelularPhone.Name = "txbParticipantCelularPhone";
            txbParticipantCelularPhone.Size = new Size(237, 23);
            txbParticipantCelularPhone.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(1080, 597);
            label10.Name = "label10";
            label10.Size = new Size(44, 15);
            label10.TabIndex = 13;
            label10.Text = "Celular";
            // 
            // btnSellTicket
            // 
            btnSellTicket.Location = new Point(785, 840);
            btnSellTicket.Name = "btnSellTicket";
            btnSellTicket.Size = new Size(188, 45);
            btnSellTicket.TabIndex = 15;
            btnSellTicket.Text = "Vender";
            btnSellTicket.UseVisualStyleBackColor = true;
            btnSellTicket.Click += btnSellTicket_Click;
            // 
            // txtParticipantEmail
            // 
            txtParticipantEmail.Location = new Point(674, 725);
            txtParticipantEmail.Name = "txtParticipantEmail";
            txtParticipantEmail.Size = new Size(237, 23);
            txtParticipantEmail.TabIndex = 17;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(674, 707);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 16;
            label2.Text = "Email";
            // 
            // SellTicketView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1913, 981);
            ControlBox = false;
            Controls.Add(txtParticipantEmail);
            Controls.Add(label2);
            Controls.Add(btnSellTicket);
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
            Name = "SellTicketView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SellTicketForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnExit;
        private Label lblTicketNumber;
        private Label lblTicketStatus;
        private Label lblPossibleSellDate;
        private Label label6;
        private Label label7;
        private TextBox txbParticipantName;
        private TextBox txbParticipantLastName;
        private Label label8;
        private TextBox txbParticipantMothersLastName;
        private Label label9;
        private TextBox txbParticipantCelularPhone;
        private Label label10;
        private Button btnSellTicket;
        private TextBox txtParticipantEmail;
        private Label label2;
    }
}