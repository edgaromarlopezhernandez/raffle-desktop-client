namespace raffle.Windows
{
    partial class CreateRaffleView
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
            label2 = new Label();
            textBoxRaffleName = new TextBox();
            label3 = new Label();
            label4 = new Label();
            textBoxRaffleDescription = new TextBox();
            label5 = new Label();
            label6 = new Label();
            label7 = new Label();
            textBoxRaffleTicketPrice = new TextBox();
            label8 = new Label();
            btnCreateRaffle = new Button();
            dateTimePickerRaffleInitialDate = new DateTimePicker();
            dateTimePickerRaffleDate = new DateTimePicker();
            buttonCloseApp = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 27.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(252, 32);
            label1.Name = "label1";
            label1.Size = new Size(317, 50);
            label1.TabIndex = 0;
            label1.Text = "CREA UN SORTEO";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(159, 134);
            label2.Name = "label2";
            label2.Size = new Size(294, 25);
            label2.TabIndex = 1;
            label2.Text = "Manos a la obra, crea tu sorteo!";
            // 
            // textBoxRaffleName
            // 
            textBoxRaffleName.Location = new Point(159, 226);
            textBoxRaffleName.Name = "textBoxRaffleName";
            textBoxRaffleName.Size = new Size(338, 23);
            textBoxRaffleName.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(159, 208);
            label3.Name = "label3";
            label3.Size = new Size(109, 15);
            label3.TabIndex = 3;
            label3.Text = "Nombre del sorteo:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(159, 291);
            label4.Name = "label4";
            label4.Size = new Size(187, 15);
            label4.TabIndex = 5;
            label4.Text = "Descripcion/Propostito del sorteo:";
            // 
            // textBoxRaffleDescription
            // 
            textBoxRaffleDescription.Location = new Point(159, 309);
            textBoxRaffleDescription.Name = "textBoxRaffleDescription";
            textBoxRaffleDescription.Size = new Size(338, 23);
            textBoxRaffleDescription.TabIndex = 4;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(159, 381);
            label5.Name = "label5";
            label5.Size = new Size(89, 15);
            label5.TabIndex = 6;
            label5.Text = "Fecha de inicio:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(159, 494);
            label6.Name = "label6";
            label6.Size = new Size(96, 15);
            label6.TabIndex = 8;
            label6.Text = "Fecha del sorteo:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(159, 609);
            label7.Name = "label7";
            label7.Size = new Size(99, 15);
            label7.TabIndex = 11;
            label7.Text = "Precio del boleto:";
            // 
            // textBoxRaffleTicketPrice
            // 
            textBoxRaffleTicketPrice.Location = new Point(159, 627);
            textBoxRaffleTicketPrice.Name = "textBoxRaffleTicketPrice";
            textBoxRaffleTicketPrice.Size = new Size(109, 23);
            textBoxRaffleTicketPrice.TabIndex = 10;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(159, 698);
            label8.Name = "label8";
            label8.Size = new Size(281, 15);
            label8.TabIndex = 12;
            label8.Text = "Los boletos se crearan desde el 00000 hasta el 99,999";
            // 
            // btnCreateRaffle
            // 
            btnCreateRaffle.Location = new Point(158, 776);
            btnCreateRaffle.Name = "btnCreateRaffle";
            btnCreateRaffle.Size = new Size(261, 23);
            btnCreateRaffle.TabIndex = 13;
            btnCreateRaffle.Text = "Crear sorteo";
            btnCreateRaffle.UseVisualStyleBackColor = true;
            btnCreateRaffle.Click += button1_Click;
            // 
            // dateTimePickerRaffleInitialDate
            // 
            dateTimePickerRaffleInitialDate.Location = new Point(159, 416);
            dateTimePickerRaffleInitialDate.MaxDate = new DateTime(2040, 12, 31, 0, 0, 0, 0);
            dateTimePickerRaffleInitialDate.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            dateTimePickerRaffleInitialDate.Name = "dateTimePickerRaffleInitialDate";
            dateTimePickerRaffleInitialDate.Size = new Size(200, 23);
            dateTimePickerRaffleInitialDate.TabIndex = 14;
            // 
            // dateTimePickerRaffleDate
            // 
            dateTimePickerRaffleDate.Location = new Point(159, 529);
            dateTimePickerRaffleDate.MaxDate = new DateTime(2040, 12, 31, 0, 0, 0, 0);
            dateTimePickerRaffleDate.MinDate = new DateTime(2025, 1, 1, 0, 0, 0, 0);
            dateTimePickerRaffleDate.Name = "dateTimePickerRaffleDate";
            dateTimePickerRaffleDate.Size = new Size(200, 23);
            dateTimePickerRaffleDate.TabIndex = 15;
            // 
            // buttonCloseApp
            // 
            buttonCloseApp.Location = new Point(425, 776);
            buttonCloseApp.Name = "buttonCloseApp";
            buttonCloseApp.Size = new Size(261, 23);
            buttonCloseApp.TabIndex = 16;
            buttonCloseApp.Text = "Salir";
            buttonCloseApp.UseVisualStyleBackColor = true;
            buttonCloseApp.Click += buttonCloseApp_Click;
            // 
            // CreateRaffleView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(811, 839);
            Controls.Add(buttonCloseApp);
            Controls.Add(dateTimePickerRaffleDate);
            Controls.Add(dateTimePickerRaffleInitialDate);
            Controls.Add(btnCreateRaffle);
            Controls.Add(label8);
            Controls.Add(label7);
            Controls.Add(textBoxRaffleTicketPrice);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(textBoxRaffleDescription);
            Controls.Add(label3);
            Controls.Add(textBoxRaffleName);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "CreateRaffleView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CreateRaffle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBoxRaffleName;
        private Label label3;
        private Label label4;
        private TextBox textBoxRaffleDescription;
        private Label label5;
        private Label label6;
        private Label label7;
        private TextBox textBoxRaffleTicketPrice;
        private Label label8;
        private Button btnCreateRaffle;
        private DateTimePicker dateTimePickerRaffleInitialDate;
        private DateTimePicker dateTimePickerRaffleDate;
        private Button buttonCloseApp;
    }
}