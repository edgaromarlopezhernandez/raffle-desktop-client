namespace Raffle.Windows
{
    partial class SelectRaffleView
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
            cmbboxSelectRaffle = new ComboBox();
            btnContinue = new Button();
            btnExit = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(127, 47);
            label1.Name = "label1";
            label1.Size = new Size(222, 15);
            label1.TabIndex = 0;
            label1.Text = "Selecciona la rifa que deseas administrar:";
            // 
            // cmbboxSelectRaffle
            // 
            cmbboxSelectRaffle.FormattingEnabled = true;
            cmbboxSelectRaffle.Location = new Point(127, 108);
            cmbboxSelectRaffle.Name = "cmbboxSelectRaffle";
            cmbboxSelectRaffle.Size = new Size(222, 23);
            cmbboxSelectRaffle.TabIndex = 1;
            // 
            // btnContinue
            // 
            btnContinue.Location = new Point(73, 172);
            btnContinue.Name = "btnContinue";
            btnContinue.Size = new Size(157, 34);
            btnContinue.TabIndex = 2;
            btnContinue.Text = "Continuar";
            btnContinue.UseVisualStyleBackColor = true;
            btnContinue.Click += btnContinue_Click;
            // 
            // btnExit
            // 
            btnExit.Location = new Point(267, 172);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(157, 34);
            btnExit.TabIndex = 3;
            btnExit.Text = "Regresar";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // SelectRaffle
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(482, 251);
            Controls.Add(btnExit);
            Controls.Add(btnContinue);
            Controls.Add(cmbboxSelectRaffle);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "SelectRaffle";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SelectRaffle";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox cmbboxSelectRaffle;
        private Button btnContinue;
        private Button btnExit;
    }
}