namespace TCP_Test
{
    partial class ClientSetting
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
            txt_ClientPort = new TextBox();
            txt_ClientIP = new TextBox();
            label_ClientPort = new Label();
            label_ClientIP = new Label();
            button1 = new Button();
            button2 = new Button();
            err_txt = new Label();
            checkBox_EnableHeartBeat = new CheckBox();
            SuspendLayout();
            // 
            // txt_ClientPort
            // 
            txt_ClientPort.Location = new Point(71, 46);
            txt_ClientPort.Margin = new Padding(2, 3, 2, 3);
            txt_ClientPort.Name = "txt_ClientPort";
            txt_ClientPort.Size = new Size(100, 23);
            txt_ClientPort.TabIndex = 7;
            txt_ClientPort.Text = "8080";
            // 
            // txt_ClientIP
            // 
            txt_ClientIP.Location = new Point(71, 6);
            txt_ClientIP.Margin = new Padding(2, 3, 2, 3);
            txt_ClientIP.Name = "txt_ClientIP";
            txt_ClientIP.Size = new Size(150, 23);
            txt_ClientIP.TabIndex = 6;
            txt_ClientIP.Text = "127.0.0.1";
            // 
            // label_ClientPort
            // 
            label_ClientPort.AutoSize = true;
            label_ClientPort.Location = new Point(11, 49);
            label_ClientPort.Margin = new Padding(2, 0, 2, 0);
            label_ClientPort.Name = "label_ClientPort";
            label_ClientPort.Size = new Size(35, 17);
            label_ClientPort.TabIndex = 5;
            label_ClientPort.Text = "端口:";
            // 
            // label_ClientIP
            // 
            label_ClientIP.AutoSize = true;
            label_ClientIP.Location = new Point(11, 9);
            label_ClientIP.Margin = new Padding(2, 0, 2, 0);
            label_ClientIP.Name = "label_ClientIP";
            label_ClientIP.Size = new Size(58, 17);
            label_ClientIP.TabIndex = 4;
            label_ClientIP.Text = "服务器IP:";
            // 
            // button1
            // 
            button1.Location = new Point(34, 123);
            button1.Name = "button1";
            button1.Size = new Size(77, 37);
            button1.TabIndex = 8;
            button1.Text = "确认";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(130, 123);
            button2.Name = "button2";
            button2.Size = new Size(77, 37);
            button2.TabIndex = 9;
            button2.Text = "取消";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // err_txt
            // 
            err_txt.AutoSize = true;
            err_txt.ForeColor = Color.Red;
            err_txt.Location = new Point(11, 99);
            err_txt.Name = "err_txt";
            err_txt.Size = new Size(43, 17);
            err_txt.TabIndex = 10;
            err_txt.Text = "-------";
            // 
            // checkBox_EnableHeartBeat
            // 
            checkBox_EnableHeartBeat.AutoSize = true;
            checkBox_EnableHeartBeat.Location = new Point(11, 75);
            checkBox_EnableHeartBeat.Margin = new Padding(2, 3, 2, 3);
            checkBox_EnableHeartBeat.Name = "checkBox_EnableHeartBeat";
            checkBox_EnableHeartBeat.Size = new Size(99, 21);
            checkBox_EnableHeartBeat.TabIndex = 11;
            checkBox_EnableHeartBeat.Text = "启用心跳检测";
            checkBox_EnableHeartBeat.UseVisualStyleBackColor = true;
            checkBox_EnableHeartBeat.CheckedChanged += checkBox_EnableHeartBeat_CheckedChanged;
            // 
            // ClientSetting
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(248, 172);
            Controls.Add(checkBox_EnableHeartBeat);
            Controls.Add(err_txt);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(txt_ClientPort);
            Controls.Add(txt_ClientIP);
            Controls.Add(label_ClientPort);
            Controls.Add(label_ClientIP);
            Name = "ClientSetting";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ClientSetting";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txt_ClientPort;
        private TextBox txt_ClientIP;
        private Label label_ClientPort;
        private Label label_ClientIP;
        private Button button1;
        private Button button2;
        private Label err_txt;
        private CheckBox checkBox_EnableHeartBeat;
    }
}