namespace Raffle.Windows
{
    partial class PrincipalView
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
            label3 = new Label();
            btnCreate = new Button();
            btnSelectRaffle = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tempus Sans ITC", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(301, 38);
            label1.Name = "label1";
            label1.Size = new Size(180, 42);
            label1.TabIndex = 0;
            label1.Text = "Sorteo App";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(168, 191);
            label2.Name = "label2";
            label2.Size = new Size(124, 15);
            label2.TabIndex = 1;
            label2.Text = "Crear un sorteo nuevo";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(543, 191);
            label3.Name = "label3";
            label3.Size = new Size(167, 15);
            label3.TabIndex = 2;
            label3.Text = "Administra un sorteo existente";
            // 
            // btnCreate
            // 
            btnCreate.Location = new Point(168, 241);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(124, 31);
            btnCreate.TabIndex = 3;
            btnCreate.Text = "Crear";
            btnCreate.UseVisualStyleBackColor = true;
            btnCreate.Click += btnCreate_Click;
            // 
            // btnSelectRaffle
            // 
            btnSelectRaffle.Location = new Point(566, 241);
            btnSelectRaffle.Name = "btnSelectRaffle";
            btnSelectRaffle.Size = new Size(124, 31);
            btnSelectRaffle.TabIndex = 4;
            btnSelectRaffle.Text = "Escoger";
            btnSelectRaffle.UseVisualStyleBackColor = true;
            btnSelectRaffle.Click += btnSelectRaffle_Click;
            // 
            // PrincipalView
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(814, 370);
            Controls.Add(btnSelectRaffle);
            Controls.Add(btnCreate);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "PrincipalView";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sorteo App";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Button btnCreate;
        private Button btnSelectRaffle;
    }
}