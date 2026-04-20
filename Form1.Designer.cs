namespace TCP_Test
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            tabControl = new TabControl();
            tabPage_Server = new TabPage();
            groupBox_Connections = new GroupBox();
            btn_DisconnectSelected = new Button();
            btn_RefreshConnections = new Button();
            listView_Connections = new ListView();
            columnHeader_IP = new ColumnHeader();
            columnHeader_Port = new ColumnHeader();
            columnHeader_Status = new ColumnHeader();
            columnHeader_HeartBeat = new ColumnHeader();
            groupBox_ServerControl = new GroupBox();
            label_ServerIP = new Label();
            btn_StopServer = new Button();
            btn_StartServer = new Button();
            txt_Port = new TextBox();
            label_Port = new Label();
            tabPage_Send = new TabPage();
            btn_ClearLog = new Button();
            txt_Log = new TextBox();
            txt_BroadcastMessage = new TextBox();
            groupBox_Multiple = new GroupBox();
            btn_SendToMultiple = new Button();
            checkedListBox_IPs = new CheckedListBox();
            groupBox_PTP = new GroupBox();
            btn_SendTo = new Button();
            comboBox_TargetIP = new ComboBox();
            label_TargetIP = new Label();
            groupBox_Broadcast = new GroupBox();
            btn_Broadcast = new Button();
            tabPage_HeartBeat = new TabPage();
            groupBox_HeartBeatSettings = new GroupBox();
            btn_ApplyHeartBeat = new Button();
            txt_HeartBeatMessage = new TextBox();
            label_HeartBeatMessage = new Label();
            checkBox_EnableHeartBeat = new CheckBox();
            comboBox_ConnectionIP = new ComboBox();
            label_ConnectionIP = new Label();
            tabPage_Client = new TabPage();
            groupBox_ClientMessages = new GroupBox();
            btn_SendClientMessage = new Button();
            txt_ClientMessage = new TextBox();
            txt_ClientReceive = new TextBox();
            label_ClientSend = new Label();
            label_ClientReceive = new Label();
            groupBox_ClientControl = new GroupBox();
            listView_clients = new FlowLayoutPanel();
            btn_DeleteClient = new Button();
            btn_AddClient = new Button();
            btn_DisconnectClient = new Button();
            btn_ConnectClient = new Button();
            tabControl.SuspendLayout();
            tabPage_Server.SuspendLayout();
            groupBox_Connections.SuspendLayout();
            groupBox_ServerControl.SuspendLayout();
            tabPage_Send.SuspendLayout();
            groupBox_Multiple.SuspendLayout();
            groupBox_PTP.SuspendLayout();
            groupBox_Broadcast.SuspendLayout();
            tabPage_HeartBeat.SuspendLayout();
            groupBox_HeartBeatSettings.SuspendLayout();
            tabPage_Client.SuspendLayout();
            groupBox_ClientMessages.SuspendLayout();
            groupBox_ClientControl.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tabPage_Server);
            tabControl.Controls.Add(tabPage_Send);
            tabControl.Controls.Add(tabPage_HeartBeat);
            tabControl.Controls.Add(tabPage_Client);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Margin = new Padding(2, 3, 2, 3);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(778, 510);
            tabControl.TabIndex = 0;
            // 
            // tabPage_Server
            // 
            tabPage_Server.Controls.Add(groupBox_Connections);
            tabPage_Server.Controls.Add(groupBox_ServerControl);
            tabPage_Server.Location = new Point(4, 26);
            tabPage_Server.Margin = new Padding(2, 3, 2, 3);
            tabPage_Server.Name = "tabPage_Server";
            tabPage_Server.Padding = new Padding(2, 3, 2, 3);
            tabPage_Server.Size = new Size(770, 480);
            tabPage_Server.TabIndex = 0;
            tabPage_Server.Text = "服务器控制";
            tabPage_Server.UseVisualStyleBackColor = true;
            // 
            // groupBox_Connections
            // 
            groupBox_Connections.Controls.Add(btn_DisconnectSelected);
            groupBox_Connections.Controls.Add(btn_RefreshConnections);
            groupBox_Connections.Controls.Add(listView_Connections);
            groupBox_Connections.Location = new Point(7, 144);
            groupBox_Connections.Margin = new Padding(2, 3, 2, 3);
            groupBox_Connections.Name = "groupBox_Connections";
            groupBox_Connections.Padding = new Padding(2, 3, 2, 3);
            groupBox_Connections.Size = new Size(759, 330);
            groupBox_Connections.TabIndex = 1;
            groupBox_Connections.TabStop = false;
            groupBox_Connections.Text = "连接列表";
            // 
            // btn_DisconnectSelected
            // 
            btn_DisconnectSelected.Location = new Point(109, 289);
            btn_DisconnectSelected.Margin = new Padding(2, 3, 2, 3);
            btn_DisconnectSelected.Name = "btn_DisconnectSelected";
            btn_DisconnectSelected.Size = new Size(93, 34);
            btn_DisconnectSelected.TabIndex = 2;
            btn_DisconnectSelected.Text = "断开选中";
            btn_DisconnectSelected.UseVisualStyleBackColor = true;
            btn_DisconnectSelected.Click += Btn_DisconnectSelected_Click;
            // 
            // btn_RefreshConnections
            // 
            btn_RefreshConnections.Location = new Point(5, 289);
            btn_RefreshConnections.Margin = new Padding(2, 3, 2, 3);
            btn_RefreshConnections.Name = "btn_RefreshConnections";
            btn_RefreshConnections.Size = new Size(93, 34);
            btn_RefreshConnections.TabIndex = 1;
            btn_RefreshConnections.Text = "刷新列表";
            btn_RefreshConnections.UseVisualStyleBackColor = true;
            btn_RefreshConnections.Click += Btn_RefreshConnections_Click;
            // 
            // listView_Connections
            // 
            listView_Connections.Columns.AddRange(new ColumnHeader[] { columnHeader_IP, columnHeader_Port, columnHeader_Status, columnHeader_HeartBeat });
            listView_Connections.FullRowSelect = true;
            listView_Connections.GridLines = true;
            listView_Connections.Location = new Point(5, 22);
            listView_Connections.Margin = new Padding(2, 3, 2, 3);
            listView_Connections.Name = "listView_Connections";
            listView_Connections.Size = new Size(751, 256);
            listView_Connections.TabIndex = 0;
            listView_Connections.UseCompatibleStateImageBehavior = false;
            listView_Connections.View = View.Details;
            // 
            // columnHeader_IP
            // 
            columnHeader_IP.Text = "IP地址";
            columnHeader_IP.Width = 200;
            // 
            // columnHeader_Port
            // 
            columnHeader_Port.Text = "端口";
            columnHeader_Port.Width = 100;
            // 
            // columnHeader_Status
            // 
            columnHeader_Status.Text = "连接状态";
            columnHeader_Status.Width = 100;
            // 
            // columnHeader_HeartBeat
            // 
            columnHeader_HeartBeat.Text = "心跳状态";
            columnHeader_HeartBeat.Width = 100;
            // 
            // groupBox_ServerControl
            // 
            groupBox_ServerControl.Controls.Add(label_ServerIP);
            groupBox_ServerControl.Controls.Add(btn_StopServer);
            groupBox_ServerControl.Controls.Add(btn_StartServer);
            groupBox_ServerControl.Controls.Add(txt_Port);
            groupBox_ServerControl.Controls.Add(label_Port);
            groupBox_ServerControl.Location = new Point(6, 5);
            groupBox_ServerControl.Margin = new Padding(2, 3, 2, 3);
            groupBox_ServerControl.Name = "groupBox_ServerControl";
            groupBox_ServerControl.Padding = new Padding(2, 3, 2, 3);
            groupBox_ServerControl.Size = new Size(233, 133);
            groupBox_ServerControl.TabIndex = 0;
            groupBox_ServerControl.TabStop = false;
            groupBox_ServerControl.Text = "服务器控制";
            // 
            // label_ServerIP
            // 
            label_ServerIP.AutoSize = true;
            label_ServerIP.Location = new Point(16, 105);
            label_ServerIP.Name = "label_ServerIP";
            label_ServerIP.Size = new Size(58, 17);
            label_ServerIP.TabIndex = 4;
            label_ServerIP.Text = "服务器IP:";
            // 
            // btn_StopServer
            // 
            btn_StopServer.Enabled = false;
            btn_StopServer.Location = new Point(117, 68);
            btn_StopServer.Margin = new Padding(2, 3, 2, 3);
            btn_StopServer.Name = "btn_StopServer";
            btn_StopServer.Size = new Size(93, 34);
            btn_StopServer.TabIndex = 3;
            btn_StopServer.Text = "停止服务器";
            btn_StopServer.UseVisualStyleBackColor = true;
            btn_StopServer.Click += Btn_StopServer_Click;
            // 
            // btn_StartServer
            // 
            btn_StartServer.Location = new Point(16, 68);
            btn_StartServer.Margin = new Padding(2, 3, 2, 3);
            btn_StartServer.Name = "btn_StartServer";
            btn_StartServer.Size = new Size(93, 34);
            btn_StartServer.TabIndex = 2;
            btn_StartServer.Text = "启动服务器";
            btn_StartServer.UseVisualStyleBackColor = true;
            btn_StartServer.Click += Btn_StartServer_Click;
            // 
            // txt_Port
            // 
            txt_Port.Location = new Point(62, 30);
            txt_Port.Margin = new Padding(2, 3, 2, 3);
            txt_Port.Name = "txt_Port";
            txt_Port.Size = new Size(79, 23);
            txt_Port.TabIndex = 1;
            txt_Port.Text = "8080";
            // 
            // label_Port
            // 
            label_Port.AutoSize = true;
            label_Port.Location = new Point(16, 32);
            label_Port.Margin = new Padding(2, 0, 2, 0);
            label_Port.Name = "label_Port";
            label_Port.Size = new Size(35, 17);
            label_Port.TabIndex = 0;
            label_Port.Text = "端口:";
            // 
            // tabPage_Send
            // 
            tabPage_Send.Controls.Add(btn_ClearLog);
            tabPage_Send.Controls.Add(txt_Log);
            tabPage_Send.Controls.Add(txt_BroadcastMessage);
            tabPage_Send.Controls.Add(groupBox_Multiple);
            tabPage_Send.Controls.Add(groupBox_PTP);
            tabPage_Send.Controls.Add(groupBox_Broadcast);
            tabPage_Send.Location = new Point(4, 26);
            tabPage_Send.Margin = new Padding(2, 3, 2, 3);
            tabPage_Send.Name = "tabPage_Send";
            tabPage_Send.Padding = new Padding(2, 3, 2, 3);
            tabPage_Send.Size = new Size(770, 480);
            tabPage_Send.TabIndex = 1;
            tabPage_Send.Text = "消息发送";
            tabPage_Send.UseVisualStyleBackColor = true;
            // 
            // btn_ClearLog
            // 
            btn_ClearLog.Location = new Point(7, 438);
            btn_ClearLog.Margin = new Padding(2, 3, 2, 3);
            btn_ClearLog.Name = "btn_ClearLog";
            btn_ClearLog.Size = new Size(93, 34);
            btn_ClearLog.TabIndex = 4;
            btn_ClearLog.Text = "清空日志";
            btn_ClearLog.UseVisualStyleBackColor = true;
            btn_ClearLog.Click += Btn_ClearLog_Click;
            // 
            // txt_Log
            // 
            txt_Log.Location = new Point(2, 6);
            txt_Log.Margin = new Padding(2, 3, 2, 3);
            txt_Log.Multiline = true;
            txt_Log.Name = "txt_Log";
            txt_Log.ReadOnly = true;
            txt_Log.ScrollBars = ScrollBars.Both;
            txt_Log.Size = new Size(492, 426);
            txt_Log.TabIndex = 3;
            // 
            // txt_BroadcastMessage
            // 
            txt_BroadcastMessage.Location = new Point(498, 6);
            txt_BroadcastMessage.Margin = new Padding(2, 3, 2, 3);
            txt_BroadcastMessage.Multiline = true;
            txt_BroadcastMessage.Name = "txt_BroadcastMessage";
            txt_BroadcastMessage.Size = new Size(264, 86);
            txt_BroadcastMessage.TabIndex = 0;
            // 
            // groupBox_Multiple
            // 
            groupBox_Multiple.Controls.Add(btn_SendToMultiple);
            groupBox_Multiple.Controls.Add(checkedListBox_IPs);
            groupBox_Multiple.Location = new Point(498, 256);
            groupBox_Multiple.Margin = new Padding(2, 3, 2, 3);
            groupBox_Multiple.Name = "groupBox_Multiple";
            groupBox_Multiple.Padding = new Padding(2, 3, 2, 3);
            groupBox_Multiple.Size = new Size(268, 216);
            groupBox_Multiple.TabIndex = 2;
            groupBox_Multiple.TabStop = false;
            groupBox_Multiple.Text = "批量发送";
            // 
            // btn_SendToMultiple
            // 
            btn_SendToMultiple.Location = new Point(171, 176);
            btn_SendToMultiple.Margin = new Padding(2, 3, 2, 3);
            btn_SendToMultiple.Name = "btn_SendToMultiple";
            btn_SendToMultiple.Size = new Size(93, 34);
            btn_SendToMultiple.TabIndex = 2;
            btn_SendToMultiple.Text = "批量发送";
            btn_SendToMultiple.UseVisualStyleBackColor = true;
            btn_SendToMultiple.Click += Btn_SendToMultiple_Click;
            // 
            // checkedListBox_IPs
            // 
            checkedListBox_IPs.CheckOnClick = true;
            checkedListBox_IPs.FormattingEnabled = true;
            checkedListBox_IPs.Location = new Point(4, 22);
            checkedListBox_IPs.Margin = new Padding(2, 3, 2, 3);
            checkedListBox_IPs.Name = "checkedListBox_IPs";
            checkedListBox_IPs.Size = new Size(260, 148);
            checkedListBox_IPs.TabIndex = 0;
            // 
            // groupBox_PTP
            // 
            groupBox_PTP.Controls.Add(btn_SendTo);
            groupBox_PTP.Controls.Add(comboBox_TargetIP);
            groupBox_PTP.Controls.Add(label_TargetIP);
            groupBox_PTP.Location = new Point(498, 155);
            groupBox_PTP.Margin = new Padding(2, 3, 2, 3);
            groupBox_PTP.Name = "groupBox_PTP";
            groupBox_PTP.Padding = new Padding(2, 3, 2, 3);
            groupBox_PTP.Size = new Size(268, 95);
            groupBox_PTP.TabIndex = 1;
            groupBox_PTP.TabStop = false;
            groupBox_PTP.Text = "点对点发送 (PTP)";
            // 
            // btn_SendTo
            // 
            btn_SendTo.Location = new Point(171, 57);
            btn_SendTo.Margin = new Padding(2, 3, 2, 3);
            btn_SendTo.Name = "btn_SendTo";
            btn_SendTo.Size = new Size(93, 34);
            btn_SendTo.TabIndex = 3;
            btn_SendTo.Text = "发送";
            btn_SendTo.UseVisualStyleBackColor = true;
            btn_SendTo.Click += Btn_SendTo_Click;
            // 
            // comboBox_TargetIP
            // 
            comboBox_TargetIP.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_TargetIP.FormattingEnabled = true;
            comboBox_TargetIP.Location = new Point(78, 26);
            comboBox_TargetIP.Margin = new Padding(2, 3, 2, 3);
            comboBox_TargetIP.Name = "comboBox_TargetIP";
            comboBox_TargetIP.Size = new Size(186, 25);
            comboBox_TargetIP.TabIndex = 1;
            // 
            // label_TargetIP
            // 
            label_TargetIP.AutoSize = true;
            label_TargetIP.Location = new Point(16, 28);
            label_TargetIP.Margin = new Padding(2, 0, 2, 0);
            label_TargetIP.Name = "label_TargetIP";
            label_TargetIP.Size = new Size(46, 17);
            label_TargetIP.TabIndex = 0;
            label_TargetIP.Text = "目标IP:";
            // 
            // groupBox_Broadcast
            // 
            groupBox_Broadcast.Controls.Add(btn_Broadcast);
            groupBox_Broadcast.Location = new Point(498, 98);
            groupBox_Broadcast.Margin = new Padding(2, 3, 2, 3);
            groupBox_Broadcast.Name = "groupBox_Broadcast";
            groupBox_Broadcast.Padding = new Padding(2, 3, 2, 3);
            groupBox_Broadcast.Size = new Size(268, 51);
            groupBox_Broadcast.TabIndex = 0;
            groupBox_Broadcast.TabStop = false;
            groupBox_Broadcast.Text = "广播发送";
            // 
            // btn_Broadcast
            // 
            btn_Broadcast.Location = new Point(171, 11);
            btn_Broadcast.Margin = new Padding(2, 3, 2, 3);
            btn_Broadcast.Name = "btn_Broadcast";
            btn_Broadcast.Size = new Size(93, 34);
            btn_Broadcast.TabIndex = 1;
            btn_Broadcast.Text = "广播发送";
            btn_Broadcast.UseVisualStyleBackColor = true;
            btn_Broadcast.Click += Btn_Broadcast_Click;
            // 
            // tabPage_HeartBeat
            // 
            tabPage_HeartBeat.Controls.Add(groupBox_HeartBeatSettings);
            tabPage_HeartBeat.Location = new Point(4, 26);
            tabPage_HeartBeat.Margin = new Padding(2, 3, 2, 3);
            tabPage_HeartBeat.Name = "tabPage_HeartBeat";
            tabPage_HeartBeat.Size = new Size(770, 480);
            tabPage_HeartBeat.TabIndex = 2;
            tabPage_HeartBeat.Text = "心跳设置";
            tabPage_HeartBeat.UseVisualStyleBackColor = true;
            // 
            // groupBox_HeartBeatSettings
            // 
            groupBox_HeartBeatSettings.Controls.Add(btn_ApplyHeartBeat);
            groupBox_HeartBeatSettings.Controls.Add(txt_HeartBeatMessage);
            groupBox_HeartBeatSettings.Controls.Add(label_HeartBeatMessage);
            groupBox_HeartBeatSettings.Controls.Add(checkBox_EnableHeartBeat);
            groupBox_HeartBeatSettings.Controls.Add(comboBox_ConnectionIP);
            groupBox_HeartBeatSettings.Controls.Add(label_ConnectionIP);
            groupBox_HeartBeatSettings.Location = new Point(6, 5);
            groupBox_HeartBeatSettings.Margin = new Padding(2, 3, 2, 3);
            groupBox_HeartBeatSettings.Name = "groupBox_HeartBeatSettings";
            groupBox_HeartBeatSettings.Padding = new Padding(2, 3, 2, 3);
            groupBox_HeartBeatSettings.Size = new Size(389, 212);
            groupBox_HeartBeatSettings.TabIndex = 0;
            groupBox_HeartBeatSettings.TabStop = false;
            groupBox_HeartBeatSettings.Text = "心跳设置";
            // 
            // btn_ApplyHeartBeat
            // 
            btn_ApplyHeartBeat.Location = new Point(117, 153);
            btn_ApplyHeartBeat.Margin = new Padding(2, 3, 2, 3);
            btn_ApplyHeartBeat.Name = "btn_ApplyHeartBeat";
            btn_ApplyHeartBeat.Size = new Size(93, 34);
            btn_ApplyHeartBeat.TabIndex = 5;
            btn_ApplyHeartBeat.Text = "应用设置";
            btn_ApplyHeartBeat.UseVisualStyleBackColor = true;
            btn_ApplyHeartBeat.Click += Btn_ApplyHeartBeat_Click;
            // 
            // txt_HeartBeatMessage
            // 
            txt_HeartBeatMessage.Location = new Point(117, 110);
            txt_HeartBeatMessage.Margin = new Padding(2, 3, 2, 3);
            txt_HeartBeatMessage.Name = "txt_HeartBeatMessage";
            txt_HeartBeatMessage.Size = new Size(234, 23);
            txt_HeartBeatMessage.TabIndex = 4;
            txt_HeartBeatMessage.Text = "HeartBeat";
            // 
            // label_HeartBeatMessage
            // 
            label_HeartBeatMessage.AutoSize = true;
            label_HeartBeatMessage.Location = new Point(16, 113);
            label_HeartBeatMessage.Margin = new Padding(2, 0, 2, 0);
            label_HeartBeatMessage.Name = "label_HeartBeatMessage";
            label_HeartBeatMessage.Size = new Size(59, 17);
            label_HeartBeatMessage.TabIndex = 3;
            label_HeartBeatMessage.Text = "心跳内容:";
            // 
            // checkBox_EnableHeartBeat
            // 
            checkBox_EnableHeartBeat.AutoSize = true;
            checkBox_EnableHeartBeat.Location = new Point(117, 76);
            checkBox_EnableHeartBeat.Margin = new Padding(2, 3, 2, 3);
            checkBox_EnableHeartBeat.Name = "checkBox_EnableHeartBeat";
            checkBox_EnableHeartBeat.Size = new Size(99, 21);
            checkBox_EnableHeartBeat.TabIndex = 2;
            checkBox_EnableHeartBeat.Text = "启用心跳检测";
            checkBox_EnableHeartBeat.UseVisualStyleBackColor = true;
            // 
            // comboBox_ConnectionIP
            // 
            comboBox_ConnectionIP.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBox_ConnectionIP.FormattingEnabled = true;
            comboBox_ConnectionIP.Location = new Point(117, 34);
            comboBox_ConnectionIP.Margin = new Padding(2, 3, 2, 3);
            comboBox_ConnectionIP.Name = "comboBox_ConnectionIP";
            comboBox_ConnectionIP.Size = new Size(156, 25);
            comboBox_ConnectionIP.TabIndex = 1;
            comboBox_ConnectionIP.SelectedIndexChanged += ComboBox_ConnectionIP_SelectedIndexChanged;
            // 
            // label_ConnectionIP
            // 
            label_ConnectionIP.AutoSize = true;
            label_ConnectionIP.Location = new Point(16, 37);
            label_ConnectionIP.Margin = new Padding(2, 0, 2, 0);
            label_ConnectionIP.Name = "label_ConnectionIP";
            label_ConnectionIP.Size = new Size(70, 17);
            label_ConnectionIP.TabIndex = 0;
            label_ConnectionIP.Text = "选择连接IP:";
            // 
            // tabPage_Client
            // 
            tabPage_Client.Controls.Add(groupBox_ClientMessages);
            tabPage_Client.Controls.Add(groupBox_ClientControl);
            tabPage_Client.Location = new Point(4, 26);
            tabPage_Client.Margin = new Padding(2, 3, 2, 3);
            tabPage_Client.Name = "tabPage_Client";
            tabPage_Client.Padding = new Padding(2, 3, 2, 3);
            tabPage_Client.Size = new Size(770, 480);
            tabPage_Client.TabIndex = 4;
            tabPage_Client.Text = "客户端测试";
            tabPage_Client.UseVisualStyleBackColor = true;
            // 
            // groupBox_ClientMessages
            // 
            groupBox_ClientMessages.Controls.Add(btn_SendClientMessage);
            groupBox_ClientMessages.Controls.Add(txt_ClientMessage);
            groupBox_ClientMessages.Controls.Add(txt_ClientReceive);
            groupBox_ClientMessages.Controls.Add(label_ClientSend);
            groupBox_ClientMessages.Controls.Add(label_ClientReceive);
            groupBox_ClientMessages.Location = new Point(247, 6);
            groupBox_ClientMessages.Margin = new Padding(2, 3, 2, 3);
            groupBox_ClientMessages.Name = "groupBox_ClientMessages";
            groupBox_ClientMessages.Padding = new Padding(2, 3, 2, 3);
            groupBox_ClientMessages.Size = new Size(519, 470);
            groupBox_ClientMessages.TabIndex = 1;
            groupBox_ClientMessages.TabStop = false;
            groupBox_ClientMessages.Text = "客户端消息";
            // 
            // btn_SendClientMessage
            // 
            btn_SendClientMessage.Location = new Point(395, 281);
            btn_SendClientMessage.Margin = new Padding(2, 3, 2, 3);
            btn_SendClientMessage.Name = "btn_SendClientMessage";
            btn_SendClientMessage.Size = new Size(120, 40);
            btn_SendClientMessage.TabIndex = 4;
            btn_SendClientMessage.Text = "发送";
            btn_SendClientMessage.UseVisualStyleBackColor = true;
            btn_SendClientMessage.Click += Btn_SendClientMessage_Click;
            // 
            // txt_ClientMessage
            // 
            txt_ClientMessage.Location = new Point(4, 327);
            txt_ClientMessage.Margin = new Padding(2, 3, 2, 3);
            txt_ClientMessage.Multiline = true;
            txt_ClientMessage.Name = "txt_ClientMessage";
            txt_ClientMessage.Size = new Size(512, 137);
            txt_ClientMessage.TabIndex = 3;
            // 
            // txt_ClientReceive
            // 
            txt_ClientReceive.Location = new Point(4, 43);
            txt_ClientReceive.Margin = new Padding(2, 3, 2, 3);
            txt_ClientReceive.Multiline = true;
            txt_ClientReceive.Name = "txt_ClientReceive";
            txt_ClientReceive.ReadOnly = true;
            txt_ClientReceive.ScrollBars = ScrollBars.Both;
            txt_ClientReceive.Size = new Size(511, 215);
            txt_ClientReceive.TabIndex = 2;
            // 
            // label_ClientSend
            // 
            label_ClientSend.AutoSize = true;
            label_ClientSend.Location = new Point(4, 281);
            label_ClientSend.Margin = new Padding(2, 0, 2, 0);
            label_ClientSend.Name = "label_ClientSend";
            label_ClientSend.Size = new Size(59, 17);
            label_ClientSend.TabIndex = 1;
            label_ClientSend.Text = "发送消息:";
            // 
            // label_ClientReceive
            // 
            label_ClientReceive.AutoSize = true;
            label_ClientReceive.Location = new Point(4, 23);
            label_ClientReceive.Margin = new Padding(2, 0, 2, 0);
            label_ClientReceive.Name = "label_ClientReceive";
            label_ClientReceive.Size = new Size(59, 17);
            label_ClientReceive.TabIndex = 0;
            label_ClientReceive.Text = "接收消息:";
            // 
            // groupBox_ClientControl
            // 
            groupBox_ClientControl.Controls.Add(listView_clients);
            groupBox_ClientControl.Controls.Add(btn_DeleteClient);
            groupBox_ClientControl.Controls.Add(btn_AddClient);
            groupBox_ClientControl.Controls.Add(btn_DisconnectClient);
            groupBox_ClientControl.Controls.Add(btn_ConnectClient);
            groupBox_ClientControl.Location = new Point(12, 6);
            groupBox_ClientControl.Margin = new Padding(2, 3, 2, 3);
            groupBox_ClientControl.Name = "groupBox_ClientControl";
            groupBox_ClientControl.Padding = new Padding(2, 3, 2, 3);
            groupBox_ClientControl.Size = new Size(231, 470);
            groupBox_ClientControl.TabIndex = 0;
            groupBox_ClientControl.TabStop = false;
            groupBox_ClientControl.Text = "客户端控制";
            // 
            // listView_clients
            // 
            listView_clients.Location = new Point(5, 68);
            listView_clients.Name = "listView_clients";
            listView_clients.Size = new Size(220, 396);
            listView_clients.TabIndex = 8;
            // 
            // btn_DeleteClient
            // 
            btn_DeleteClient.Location = new Point(172, 22);
            btn_DeleteClient.Margin = new Padding(2, 3, 2, 3);
            btn_DeleteClient.Name = "btn_DeleteClient";
            btn_DeleteClient.Size = new Size(53, 40);
            btn_DeleteClient.TabIndex = 7;
            btn_DeleteClient.Text = "删除";
            btn_DeleteClient.UseVisualStyleBackColor = true;
            btn_DeleteClient.Click += Btn_DeleteClient_Click;
            // 
            // btn_AddClient
            // 
            btn_AddClient.Location = new Point(116, 22);
            btn_AddClient.Margin = new Padding(2, 3, 2, 3);
            btn_AddClient.Name = "btn_AddClient";
            btn_AddClient.Size = new Size(53, 40);
            btn_AddClient.TabIndex = 6;
            btn_AddClient.Text = "添加";
            btn_AddClient.UseVisualStyleBackColor = true;
            btn_AddClient.Click += Btn_AddClient_Click;
            // 
            // btn_DisconnectClient
            // 
            btn_DisconnectClient.Enabled = false;
            btn_DisconnectClient.Location = new Point(60, 22);
            btn_DisconnectClient.Margin = new Padding(2, 3, 2, 3);
            btn_DisconnectClient.Name = "btn_DisconnectClient";
            btn_DisconnectClient.Size = new Size(53, 40);
            btn_DisconnectClient.TabIndex = 5;
            btn_DisconnectClient.Text = "断开";
            btn_DisconnectClient.UseVisualStyleBackColor = true;
            btn_DisconnectClient.Click += Btn_DisconnectClient_Click;
            // 
            // btn_ConnectClient
            // 
            btn_ConnectClient.Location = new Point(4, 22);
            btn_ConnectClient.Margin = new Padding(2, 3, 2, 3);
            btn_ConnectClient.Name = "btn_ConnectClient";
            btn_ConnectClient.Size = new Size(53, 40);
            btn_ConnectClient.TabIndex = 4;
            btn_ConnectClient.Text = "连接";
            btn_ConnectClient.UseVisualStyleBackColor = true;
            btn_ConnectClient.Click += Btn_ConnectClient_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(778, 510);
            Controls.Add(tabControl);
            Margin = new Padding(2, 3, 2, 3);
            MaximumSize = new Size(794, 549);
            MinimumSize = new Size(794, 549);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "TCP服务器测试工具";
            tabControl.ResumeLayout(false);
            tabPage_Server.ResumeLayout(false);
            groupBox_Connections.ResumeLayout(false);
            groupBox_ServerControl.ResumeLayout(false);
            groupBox_ServerControl.PerformLayout();
            tabPage_Send.ResumeLayout(false);
            tabPage_Send.PerformLayout();
            groupBox_Multiple.ResumeLayout(false);
            groupBox_PTP.ResumeLayout(false);
            groupBox_PTP.PerformLayout();
            groupBox_Broadcast.ResumeLayout(false);
            tabPage_HeartBeat.ResumeLayout(false);
            groupBox_HeartBeatSettings.ResumeLayout(false);
            groupBox_HeartBeatSettings.PerformLayout();
            tabPage_Client.ResumeLayout(false);
            groupBox_ClientMessages.ResumeLayout(false);
            groupBox_ClientMessages.PerformLayout();
            groupBox_ClientControl.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // 所有控件字段声明（设计器自动生成，无需修改）
        private TabControl tabControl;
        private TabPage tabPage_Server;
        private TabPage tabPage_Send;
        private TabPage tabPage_HeartBeat;
        private TabPage tabPage_Client;
        private GroupBox groupBox_ServerControl;
        private Button btn_StopServer;
        private Button btn_StartServer;
        private TextBox txt_Port;
        private Label label_Port;
        private GroupBox groupBox_Connections;
        private ListView listView_Connections;
        private ColumnHeader columnHeader_IP;
        private ColumnHeader columnHeader_Port;
        private ColumnHeader columnHeader_Status;
        private ColumnHeader columnHeader_HeartBeat;
        private Button btn_RefreshConnections;
        private Button btn_DisconnectSelected;
        private GroupBox groupBox_Broadcast;
        private Button btn_Broadcast;
        private TextBox txt_BroadcastMessage;
        private GroupBox groupBox_PTP;
        private Button btn_SendTo;
        private ComboBox comboBox_TargetIP;
        private Label label_TargetIP;
        private GroupBox groupBox_Multiple;
        private Button btn_SendToMultiple;
        private CheckedListBox checkedListBox_IPs;
        private GroupBox groupBox_HeartBeatSettings;
        private Button btn_ApplyHeartBeat;
        private TextBox txt_HeartBeatMessage;
        private Label label_HeartBeatMessage;
        private CheckBox checkBox_EnableHeartBeat;
        private ComboBox comboBox_ConnectionIP;
        private Label label_ConnectionIP;
        private Label label_ServerIP;

        // 客户端测试相关控件
        private GroupBox groupBox_ClientControl;
        private GroupBox groupBox_ClientMessages;
        private Button btn_ConnectClient;
        private Button btn_DisconnectClient;
        private Label label_ClientIP;
        private Label label_ClientPort;
        private TextBox txt_ClientMessage;
        private TextBox txt_ClientReceive;
        private Button btn_SendClientMessage;
        private Label label_ClientSend;
        private Label label_ClientReceive;
        private Button btn_ClearLog;
        private TextBox txt_Log;
        private Button btn_AddClient;
        private Button btn_DeleteClient;
        private FlowLayoutPanel listView_clients;
    }
}