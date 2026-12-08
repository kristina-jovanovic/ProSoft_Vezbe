namespace Server
{
    partial class Form1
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
            btnPokreni = new Button();
            btnZaustavi = new Button();
            lblPoruka = new Label();
            SuspendLayout();
            // 
            // btnPokreni
            // 
            btnPokreni.Location = new Point(150, 159);
            btnPokreni.Name = "btnPokreni";
            btnPokreni.Size = new Size(112, 34);
            btnPokreni.TabIndex = 0;
            btnPokreni.Text = "Pokreni";
            btnPokreni.UseVisualStyleBackColor = true;
            btnPokreni.Click += btnPokreni_Click;
            // 
            // btnZaustavi
            // 
            btnZaustavi.Enabled = false;
            btnZaustavi.Location = new Point(374, 159);
            btnZaustavi.Name = "btnZaustavi";
            btnZaustavi.Size = new Size(112, 34);
            btnZaustavi.TabIndex = 1;
            btnZaustavi.Text = "Zaustavi";
            btnZaustavi.UseVisualStyleBackColor = true;
            btnZaustavi.Click += btnZaustavi_Click;
            // 
            // lblPoruka
            // 
            lblPoruka.AutoSize = true;
            lblPoruka.Location = new Point(190, 245);
            lblPoruka.Name = "lblPoruka";
            lblPoruka.Size = new Size(258, 25);
            lblPoruka.TabIndex = 2;
            lblPoruka.Text = "Ceka se na pokretanje servera...";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(664, 407);
            Controls.Add(lblPoruka);
            Controls.Add(btnZaustavi);
            Controls.Add(btnPokreni);
            Name = "Form1";
            Text = "Server";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPokreni;
        private Button btnZaustavi;
        private Label lblPoruka;
    }
}
