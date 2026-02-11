namespace vjezba_biblioteka
{
    partial class Form1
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
            this.btn_Unsos = new System.Windows.Forms.Button();
            this.btn_Prikaz = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.btn_Izlaz = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btn_Unsos
            // 
            this.btn_Unsos.Location = new System.Drawing.Point(193, 23);
            this.btn_Unsos.Name = "btn_Unsos";
            this.btn_Unsos.Size = new System.Drawing.Size(345, 51);
            this.btn_Unsos.TabIndex = 0;
            this.btn_Unsos.Text = "Unos knjige";
            this.btn_Unsos.UseVisualStyleBackColor = true;
            this.btn_Unsos.Click += new System.EventHandler(this.btn_Unsos_Click);
            // 
            // btn_Prikaz
            // 
            this.btn_Prikaz.Location = new System.Drawing.Point(193, 80);
            this.btn_Prikaz.Name = "btn_Prikaz";
            this.btn_Prikaz.Size = new System.Drawing.Size(345, 50);
            this.btn_Prikaz.TabIndex = 1;
            this.btn_Prikaz.Text = "Prikaz knjiga";
            this.btn_Prikaz.UseVisualStyleBackColor = true;
            this.btn_Prikaz.Click += new System.EventHandler(this.btn_Prikaz_Click);
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(193, 136);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(345, 52);
            this.button3.TabIndex = 2;
            this.button3.Text = "Statistika žanrova";
            this.button3.UseVisualStyleBackColor = true;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            // 
            // btn_Izlaz
            // 
            this.btn_Izlaz.Location = new System.Drawing.Point(193, 194);
            this.btn_Izlaz.Name = "btn_Izlaz";
            this.btn_Izlaz.Size = new System.Drawing.Size(345, 51);
            this.btn_Izlaz.TabIndex = 3;
            this.btn_Izlaz.Text = "Izlaz";
            this.btn_Izlaz.UseVisualStyleBackColor = true;
            this.btn_Izlaz.Click += new System.EventHandler(this.button4_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(782, 553);
            this.Controls.Add(this.btn_Izlaz);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btn_Prikaz);
            this.Controls.Add(this.btn_Unsos);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Bibliotečni informacijski centar";
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Button btn_Unsos;
        private System.Windows.Forms.Button btn_Prikaz;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button btn_Izlaz;
    }
}

