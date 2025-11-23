namespace Eje4
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            this.txtUrl = new System.Windows.Forms.TextBox();
            this.txtChar = new System.Windows.Forms.TextBox();
            this.btnBusqueda = new System.Windows.Forms.Button();
            this.txtPos = new System.Windows.Forms.TextBox();
            this.btnPos = new System.Windows.Forms.Button();
            this.txtHttp = new System.Windows.Forms.TextBox();
            this.btnHttp = new System.Windows.Forms.Button();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.SuspendLayout();
            // 
            // txtUrl
            // 
            this.txtUrl.Location = new System.Drawing.Point(121, 54);
            this.txtUrl.Name = "txtUrl";
            this.txtUrl.Size = new System.Drawing.Size(317, 26);
            this.txtUrl.TabIndex = 0;
            // 
            // txtChar
            // 
            this.txtChar.Location = new System.Drawing.Point(48, 290);
            this.txtChar.Name = "txtChar";
            this.txtChar.Size = new System.Drawing.Size(152, 26);
            this.txtChar.TabIndex = 1;
            // 
            // btnBusqueda
            // 
            this.btnBusqueda.Location = new System.Drawing.Point(73, 322);
            this.btnBusqueda.Name = "btnBusqueda";
            this.btnBusqueda.Size = new System.Drawing.Size(100, 35);
            this.btnBusqueda.TabIndex = 2;
            this.btnBusqueda.Text = "Buscar";
            this.btnBusqueda.UseVisualStyleBackColor = true;
            this.btnBusqueda.Click += new System.EventHandler(this.btnBusqueda_Click);
            // 
            // txtPos
            // 
            this.txtPos.Location = new System.Drawing.Point(206, 290);
            this.txtPos.Name = "txtPos";
            this.txtPos.Size = new System.Drawing.Size(152, 26);
            this.txtPos.TabIndex = 3;
            // 
            // btnPos
            // 
            this.btnPos.Location = new System.Drawing.Point(230, 322);
            this.btnPos.Name = "btnPos";
            this.btnPos.Size = new System.Drawing.Size(100, 35);
            this.btnPos.TabIndex = 4;
            this.btnPos.Text = "Posicion";
            this.btnPos.UseVisualStyleBackColor = true;
            this.btnPos.Click += new System.EventHandler(this.btnPos_Click);
            // 
            // txtHttp
            // 
            this.txtHttp.Location = new System.Drawing.Point(364, 290);
            this.txtHttp.Name = "txtHttp";
            this.txtHttp.Size = new System.Drawing.Size(152, 26);
            this.txtHttp.TabIndex = 5;
            // 
            // btnHttp
            // 
            this.btnHttp.Location = new System.Drawing.Point(395, 322);
            this.btnHttp.Name = "btnHttp";
            this.btnHttp.Size = new System.Drawing.Size(100, 35);
            this.btnHttp.TabIndex = 6;
            this.btnHttp.Text = "Http";
            this.btnHttp.UseVisualStyleBackColor = true;
            this.btnHttp.Click += new System.EventHandler(this.btnHttp_Click);
            // 
            // listBox1
            // 
            this.listBox1.FormattingEnabled = true;
            this.listBox1.ItemHeight = 20;
            this.listBox1.Location = new System.Drawing.Point(48, 109);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(468, 144);
            this.listBox1.TabIndex = 7;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(572, 379);
            this.Controls.Add(this.listBox1);
            this.Controls.Add(this.btnHttp);
            this.Controls.Add(this.txtHttp);
            this.Controls.Add(this.btnPos);
            this.Controls.Add(this.txtPos);
            this.Controls.Add(this.btnBusqueda);
            this.Controls.Add(this.txtChar);
            this.Controls.Add(this.txtUrl);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "Form1";
            this.Text = "Busquedas";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtUrl;
        private System.Windows.Forms.TextBox txtChar;
        private System.Windows.Forms.Button btnBusqueda;
        private System.Windows.Forms.TextBox txtPos;
        private System.Windows.Forms.Button btnPos;
        private System.Windows.Forms.TextBox txtHttp;
        private System.Windows.Forms.Button btnHttp;
        private System.Windows.Forms.ListBox listBox1;
    }
}

