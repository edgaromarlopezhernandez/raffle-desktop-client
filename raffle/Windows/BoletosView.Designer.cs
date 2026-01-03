namespace raffle.Windows
{
    partial class BoletosView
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
            dataGridViewRaffleTickets = new DataGridView();
            txtFilterTicketNumber = new TextBox();
            label2 = new Label();
            btnSellTicket = new Button();
            btnEditTicket = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridViewRaffleTickets).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(833, 51);
            label1.Name = "label1";
            label1.Size = new Size(297, 86);
            label1.TabIndex = 0;
            label1.Text = "BOLETOS";
            // 
            // dataGridViewRaffleTickets
            // 
            dataGridViewRaffleTickets.AllowUserToAddRows = false;
            dataGridViewRaffleTickets.AllowUserToDeleteRows = false;
            dataGridViewRaffleTickets.AllowUserToOrderColumns = true;
            dataGridViewRaffleTickets.AllowUserToResizeRows = false;
            dataGridViewRaffleTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewRaffleTickets.Location = new Point(576, 270);
            dataGridViewRaffleTickets.Name = "dataGridViewRaffleTickets";
            dataGridViewRaffleTickets.ReadOnly = true;
            dataGridViewRaffleTickets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewRaffleTickets.Size = new Size(651, 492);
            dataGridViewRaffleTickets.TabIndex = 1;
            // 
            // txtFilterTicketNumber
            // 
            txtFilterTicketNumber.Location = new Point(1052, 241);
            txtFilterTicketNumber.Name = "txtFilterTicketNumber";
            txtFilterTicketNumber.Size = new Size(175, 23);
            txtFilterTicketNumber.TabIndex = 2;
            txtFilterTicketNumber.TextChanged += txtFilterTicketNumber_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(1052, 223);
            label2.Name = "label2";
            label2.Size = new Size(145, 15);
            label2.TabIndex = 3;
            label2.Text = "Buscar boleto por numero";
            // 
            // btnSellTicket
            // 
            btnSellTicket.Location = new Point(1257, 270);
            btnSellTicket.Name = "btnSellTicket";
            btnSellTicket.Size = new Size(185, 41);
            btnSellTicket.TabIndex = 4;
            btnSellTicket.Text = "Vender";
            btnSellTicket.UseVisualStyleBackColor = true;
            btnSellTicket.Click += btnSellTicket_Click;
            // 
            // btnEditTicket
            // 
            btnEditTicket.Location = new Point(1257, 340);
            btnEditTicket.Name = "btnEditTicket";
            btnEditTicket.Size = new Size(185, 41);
            btnEditTicket.TabIndex = 5;
            btnEditTicket.Text = "Editar";
            btnEditTicket.UseVisualStyleBackColor = true;
            btnEditTicket.Click += btnEditTicket_Click;
            // 
            // BoletosView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1913, 981);
            ControlBox = false;
            Controls.Add(btnEditTicket);
            Controls.Add(btnSellTicket);
            Controls.Add(label2);
            Controls.Add(txtFilterTicketNumber);
            Controls.Add(dataGridViewRaffleTickets);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BoletosView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Boletos";
            ((System.ComponentModel.ISupportInitialize)dataGridViewRaffleTickets).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView dataGridViewRaffleTickets;
        private TextBox txtFilterTicketNumber;
        private Label label2;
        private Button btnSellTicket;
        private Button btnEditTicket;
    }
}