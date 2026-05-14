namespace MrezniPomocnik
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
            this.tabControlMain = new System.Windows.Forms.TabControl();
            this.tabIPv4 = new System.Windows.Forms.TabPage();
            this.tabIPv6 = new System.Windows.Forms.TabPage();
            this.tabExtras = new System.Windows.Forms.TabPage();
            this.lbl1 = new System.Windows.Forms.Label();
            this.lbl2 = new System.Windows.Forms.Label();
            this.txtIPv4Address = new System.Windows.Forms.TextBox();
            this.txtIPv4CIDR = new System.Windows.Forms.TextBox();
            this.btnIPv4Calculate = new System.Windows.Forms.Button();
            this.lblResultNetwork = new System.Windows.Forms.Label();
            this.lblResultBroadcast = new System.Windows.Forms.Label();
            this.lblResultFirstHost = new System.Windows.Forms.Label();
            this.lblResultLastHost = new System.Windows.Forms.Label();
            this.lbl3 = new System.Windows.Forms.Label();
            this.txtIPv6Input = new System.Windows.Forms.TextBox();
            this.btnIPv6Shorten = new System.Windows.Forms.Button();
            this.lblResultIPv6Shortened = new System.Windows.Forms.Label();
            this.tabControlMain.SuspendLayout();
            this.tabIPv4.SuspendLayout();
            this.tabIPv6.SuspendLayout();
            this.SuspendLayout();
            // 
            // tabControlMain
            // 
            this.tabControlMain.Controls.Add(this.tabIPv4);
            this.tabControlMain.Controls.Add(this.tabIPv6);
            this.tabControlMain.Controls.Add(this.tabExtras);
            this.tabControlMain.Location = new System.Drawing.Point(12, 12);
            this.tabControlMain.Name = "tabControlMain";
            this.tabControlMain.SelectedIndex = 0;
            this.tabControlMain.Size = new System.Drawing.Size(776, 426);
            this.tabControlMain.TabIndex = 4;
            // 
            // tabIPv4
            // 
            this.tabIPv4.BackColor = System.Drawing.Color.Gold;
            this.tabIPv4.Controls.Add(this.lblResultLastHost);
            this.tabIPv4.Controls.Add(this.lblResultFirstHost);
            this.tabIPv4.Controls.Add(this.lblResultBroadcast);
            this.tabIPv4.Controls.Add(this.lblResultNetwork);
            this.tabIPv4.Controls.Add(this.btnIPv4Calculate);
            this.tabIPv4.Controls.Add(this.txtIPv4CIDR);
            this.tabIPv4.Controls.Add(this.txtIPv4Address);
            this.tabIPv4.Controls.Add(this.lbl2);
            this.tabIPv4.Controls.Add(this.lbl1);
            this.tabIPv4.Location = new System.Drawing.Point(4, 25);
            this.tabIPv4.Name = "tabIPv4";
            this.tabIPv4.Padding = new System.Windows.Forms.Padding(3);
            this.tabIPv4.Size = new System.Drawing.Size(768, 397);
            this.tabIPv4.TabIndex = 0;
            this.tabIPv4.Text = "IPv4";
            // 
            // tabIPv6
            // 
            this.tabIPv6.BackColor = System.Drawing.Color.Gold;
            this.tabIPv6.Controls.Add(this.lblResultIPv6Shortened);
            this.tabIPv6.Controls.Add(this.btnIPv6Shorten);
            this.tabIPv6.Controls.Add(this.txtIPv6Input);
            this.tabIPv6.Controls.Add(this.lbl3);
            this.tabIPv6.Location = new System.Drawing.Point(4, 25);
            this.tabIPv6.Name = "tabIPv6";
            this.tabIPv6.Padding = new System.Windows.Forms.Padding(3);
            this.tabIPv6.Size = new System.Drawing.Size(768, 397);
            this.tabIPv6.TabIndex = 1;
            this.tabIPv6.Text = "IPv6";
            // 
            // tabExtras
            // 
            this.tabExtras.Location = new System.Drawing.Point(4, 25);
            this.tabExtras.Name = "tabExtras";
            this.tabExtras.Size = new System.Drawing.Size(768, 397);
            this.tabExtras.TabIndex = 2;
            this.tabExtras.Text = "Extras";
            this.tabExtras.UseVisualStyleBackColor = true;
            // 
            // lbl1
            // 
            this.lbl1.AutoSize = true;
            this.lbl1.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl1.Location = new System.Drawing.Point(7, 7);
            this.lbl1.Name = "lbl1";
            this.lbl1.Size = new System.Drawing.Size(96, 24);
            this.lbl1.TabIndex = 0;
            this.lbl1.Text = "IP Adresa:";
            // 
            // lbl2
            // 
            this.lbl2.AutoSize = true;
            this.lbl2.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl2.Location = new System.Drawing.Point(46, 60);
            this.lbl2.Name = "lbl2";
            this.lbl2.Size = new System.Drawing.Size(57, 24);
            this.lbl2.TabIndex = 1;
            this.lbl2.Text = "CIDR:";
            // 
            // txtIPv4Address
            // 
            this.txtIPv4Address.Location = new System.Drawing.Point(109, 7);
            this.txtIPv4Address.Name = "txtIPv4Address";
            this.txtIPv4Address.Size = new System.Drawing.Size(100, 22);
            this.txtIPv4Address.TabIndex = 2;
            this.txtIPv4Address.TextChanged += new System.EventHandler(this.txtIPv4Address_TextChanged);
            // 
            // txtIPv4CIDR
            // 
            this.txtIPv4CIDR.Location = new System.Drawing.Point(109, 62);
            this.txtIPv4CIDR.Name = "txtIPv4CIDR";
            this.txtIPv4CIDR.Size = new System.Drawing.Size(100, 22);
            this.txtIPv4CIDR.TabIndex = 3;
            // 
            // btnIPv4Calculate
            // 
            this.btnIPv4Calculate.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIPv4Calculate.Location = new System.Drawing.Point(109, 111);
            this.btnIPv4Calculate.Name = "btnIPv4Calculate";
            this.btnIPv4Calculate.Size = new System.Drawing.Size(100, 32);
            this.btnIPv4Calculate.TabIndex = 4;
            this.btnIPv4Calculate.Text = "Izracunaj";
            this.btnIPv4Calculate.UseVisualStyleBackColor = true;
            this.btnIPv4Calculate.Click += new System.EventHandler(this.btnIPv4Calculate_Click);
            // 
            // lblResultNetwork
            // 
            this.lblResultNetwork.AutoSize = true;
            this.lblResultNetwork.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultNetwork.Location = new System.Drawing.Point(13, 170);
            this.lblResultNetwork.Name = "lblResultNetwork";
            this.lblResultNetwork.Size = new System.Drawing.Size(48, 18);
            this.lblResultNetwork.TabIndex = 5;
            this.lblResultNetwork.Text = "label3";
            // 
            // lblResultBroadcast
            // 
            this.lblResultBroadcast.AutoSize = true;
            this.lblResultBroadcast.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultBroadcast.Location = new System.Drawing.Point(13, 198);
            this.lblResultBroadcast.Name = "lblResultBroadcast";
            this.lblResultBroadcast.Size = new System.Drawing.Size(48, 18);
            this.lblResultBroadcast.TabIndex = 6;
            this.lblResultBroadcast.Text = "label4";
            // 
            // lblResultFirstHost
            // 
            this.lblResultFirstHost.AutoSize = true;
            this.lblResultFirstHost.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultFirstHost.Location = new System.Drawing.Point(13, 229);
            this.lblResultFirstHost.Name = "lblResultFirstHost";
            this.lblResultFirstHost.Size = new System.Drawing.Size(48, 18);
            this.lblResultFirstHost.TabIndex = 7;
            this.lblResultFirstHost.Text = "label5";
            // 
            // lblResultLastHost
            // 
            this.lblResultLastHost.AutoSize = true;
            this.lblResultLastHost.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultLastHost.Location = new System.Drawing.Point(13, 260);
            this.lblResultLastHost.Name = "lblResultLastHost";
            this.lblResultLastHost.Size = new System.Drawing.Size(48, 18);
            this.lblResultLastHost.TabIndex = 8;
            this.lblResultLastHost.Text = "label6";
            // 
            // lbl3
            // 
            this.lbl3.AutoSize = true;
            this.lbl3.Font = new System.Drawing.Font("Microsoft YaHei", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lbl3.Location = new System.Drawing.Point(7, 7);
            this.lbl3.Name = "lbl3";
            this.lbl3.Size = new System.Drawing.Size(61, 24);
            this.lbl3.TabIndex = 0;
            this.lbl3.Text = "label1";
            // 
            // txtIPv6Input
            // 
            this.txtIPv6Input.Location = new System.Drawing.Point(123, 7);
            this.txtIPv6Input.Name = "txtIPv6Input";
            this.txtIPv6Input.Size = new System.Drawing.Size(100, 22);
            this.txtIPv6Input.TabIndex = 1;
            // 
            // btnIPv6Shorten
            // 
            this.btnIPv6Shorten.AutoSize = true;
            this.btnIPv6Shorten.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(89)))), ((int)(((byte)(89)))), ((int)(((byte)(89)))));
            this.btnIPv6Shorten.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnIPv6Shorten.ForeColor = System.Drawing.Color.White;
            this.btnIPv6Shorten.Location = new System.Drawing.Point(10, 44);
            this.btnIPv6Shorten.Margin = new System.Windows.Forms.Padding(0);
            this.btnIPv6Shorten.Name = "btnIPv6Shorten";
            this.btnIPv6Shorten.Size = new System.Drawing.Size(234, 50);
            this.btnIPv6Shorten.TabIndex = 2;
            this.btnIPv6Shorten.Text = "Skrati";
            this.btnIPv6Shorten.UseVisualStyleBackColor = false;
            // 
            // lblResultIPv6Shortened
            // 
            this.lblResultIPv6Shortened.AutoSize = true;
            this.lblResultIPv6Shortened.Font = new System.Drawing.Font("Roboto", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblResultIPv6Shortened.Location = new System.Drawing.Point(7, 104);
            this.lblResultIPv6Shortened.Name = "lblResultIPv6Shortened";
            this.lblResultIPv6Shortened.Size = new System.Drawing.Size(48, 18);
            this.lblResultIPv6Shortened.TabIndex = 3;
            this.lblResultIPv6Shortened.Text = "label2";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tabControlMain);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tabControlMain.ResumeLayout(false);
            this.tabIPv4.ResumeLayout(false);
            this.tabIPv4.PerformLayout();
            this.tabIPv6.ResumeLayout(false);
            this.tabIPv6.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TabControl tabControlMain;
        private System.Windows.Forms.TabPage tabIPv4;
        private System.Windows.Forms.Label lblResultLastHost;
        private System.Windows.Forms.Label lblResultFirstHost;
        private System.Windows.Forms.Label lblResultBroadcast;
        private System.Windows.Forms.Label lblResultNetwork;
        private System.Windows.Forms.Button btnIPv4Calculate;
        private System.Windows.Forms.TextBox txtIPv4CIDR;
        private System.Windows.Forms.TextBox txtIPv4Address;
        private System.Windows.Forms.Label lbl2;
        private System.Windows.Forms.Label lbl1;
        private System.Windows.Forms.TabPage tabIPv6;
        private System.Windows.Forms.Label lblResultIPv6Shortened;
        private System.Windows.Forms.Button btnIPv6Shorten;
        private System.Windows.Forms.TextBox txtIPv6Input;
        private System.Windows.Forms.Label lbl3;
        private System.Windows.Forms.TabPage tabExtras;
    }
}

