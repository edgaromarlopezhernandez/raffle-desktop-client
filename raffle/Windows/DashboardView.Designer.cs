namespace raffle.Windows
{
    partial class DashboardView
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
            lblRaffleInitialDate = new Label();
            lblRaffleDate = new Label();
            labRaffleTotalTickets = new Label();
            lblRaffleDaysLeft = new Label();
            lblRaffleSectionedTickets = new Label();
            lblRaffleSoldTickets = new Label();
            lblRaffleTicketPrize = new Label();
            lblRaffleAvailableTickets = new Label();
            lblRaffleName = new Label();
            lblRafleDescription = new Label();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 48F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(842, 40);
            label1.Name = "label1";
            label1.Size = new Size(407, 86);
            label1.TabIndex = 0;
            label1.Text = "DASHBOARD";
            // 
            // lblRaffleInitialDate
            // 
            lblRaffleInitialDate.AutoSize = true;
            lblRaffleInitialDate.Location = new Point(798, 391);
            lblRaffleInitialDate.Name = "lblRaffleInitialDate";
            lblRaffleInitialDate.Size = new Size(144, 15);
            lblRaffleInitialDate.TabIndex = 1;
            lblRaffleInitialDate.Text = "Fecha de inicio del sorteo:";
            // 
            // lblRaffleDate
            // 
            lblRaffleDate.AutoSize = true;
            lblRaffleDate.Location = new Point(1177, 391);
            lblRaffleDate.Name = "lblRaffleDate";
            lblRaffleDate.Size = new Size(96, 15);
            lblRaffleDate.TabIndex = 2;
            lblRaffleDate.Text = "Fecha del sorteo:";
            // 
            // labRaffleTotalTickets
            // 
            labRaffleTotalTickets.AutoSize = true;
            labRaffleTotalTickets.Location = new Point(1177, 489);
            labRaffleTotalTickets.Name = "labRaffleTotalTickets";
            labRaffleTotalTickets.Size = new Size(94, 15);
            labRaffleTotalTickets.TabIndex = 4;
            labRaffleTotalTickets.Text = "Total de boletos:";
            // 
            // lblRaffleDaysLeft
            // 
            lblRaffleDaysLeft.AutoSize = true;
            lblRaffleDaysLeft.Location = new Point(798, 489);
            lblRaffleDaysLeft.Name = "lblRaffleDaysLeft";
            lblRaffleDaysLeft.Size = new Size(140, 15);
            lblRaffleDaysLeft.TabIndex = 3;
            lblRaffleDaysLeft.Text = "Dias restantes para la rifa:";
            // 
            // lblRaffleSectionedTickets
            // 
            lblRaffleSectionedTickets.AutoSize = true;
            lblRaffleSectionedTickets.Location = new Point(1177, 584);
            lblRaffleSectionedTickets.Name = "lblRaffleSectionedTickets";
            lblRaffleSectionedTickets.Size = new Size(104, 15);
            lblRaffleSectionedTickets.TabIndex = 6;
            lblRaffleSectionedTickets.Text = "Boletos apartados:";
            // 
            // lblRaffleSoldTickets
            // 
            lblRaffleSoldTickets.AutoSize = true;
            lblRaffleSoldTickets.Location = new Point(798, 584);
            lblRaffleSoldTickets.Name = "lblRaffleSoldTickets";
            lblRaffleSoldTickets.Size = new Size(100, 15);
            lblRaffleSoldTickets.TabIndex = 5;
            lblRaffleSoldTickets.Text = "Boletos vendidos:";
            // 
            // lblRaffleTicketPrize
            // 
            lblRaffleTicketPrize.AutoSize = true;
            lblRaffleTicketPrize.Location = new Point(1174, 680);
            lblRaffleTicketPrize.Name = "lblRaffleTicketPrize";
            lblRaffleTicketPrize.Size = new Size(97, 15);
            lblRaffleTicketPrize.TabIndex = 8;
            lblRaffleTicketPrize.Text = "Costo del boleto:";
            // 
            // lblRaffleAvailableTickets
            // 
            lblRaffleAvailableTickets.AutoSize = true;
            lblRaffleAvailableTickets.Location = new Point(798, 680);
            lblRaffleAvailableTickets.Name = "lblRaffleAvailableTickets";
            lblRaffleAvailableTickets.Size = new Size(112, 15);
            lblRaffleAvailableTickets.TabIndex = 7;
            lblRaffleAvailableTickets.Text = "Boletos disponibles:";
            // 
            // lblRaffleName
            // 
            lblRaffleName.AutoSize = true;
            lblRaffleName.Location = new Point(798, 200);
            lblRaffleName.Name = "lblRaffleName";
            lblRaffleName.Size = new Size(53, 15);
            lblRaffleName.TabIndex = 9;
            lblRaffleName.Text = "SORTEO:";
            // 
            // lblRafleDescription
            // 
            lblRafleDescription.AutoSize = true;
            lblRafleDescription.Location = new Point(798, 289);
            lblRafleDescription.Name = "lblRafleDescription";
            lblRafleDescription.Size = new Size(72, 15);
            lblRafleDescription.TabIndex = 10;
            lblRafleDescription.Text = "Descripcion:";
            // 
            // DashboardView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1913, 981);
            ControlBox = false;
            Controls.Add(lblRafleDescription);
            Controls.Add(lblRaffleName);
            Controls.Add(lblRaffleTicketPrize);
            Controls.Add(lblRaffleAvailableTickets);
            Controls.Add(lblRaffleSectionedTickets);
            Controls.Add(lblRaffleSoldTickets);
            Controls.Add(labRaffleTotalTickets);
            Controls.Add(lblRaffleDaysLeft);
            Controls.Add(lblRaffleDate);
            Controls.Add(lblRaffleInitialDate);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardView";
            ShowIcon = false;
            SizeGripStyle = SizeGripStyle.Show;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "DashboardView";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label lblRaffleInitialDate;
        private Label lblRaffleDate;
        private Label labRaffleTotalTickets;
        private Label lblRaffleDaysLeft;
        private Label lblRaffleSectionedTickets;
        private Label lblRaffleSoldTickets;
        private Label lblRaffleTicketPrize;
        private Label lblRaffleAvailableTickets;
        private Label lblRaffleName;
        private Label lblRafleDescription;
    }
}