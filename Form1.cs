using KupaKuper_TcpIp.TCP_IP;

namespace TCP_Test
{
    public partial class Form1 : Form
    {
        private TCP_Server _server;
        private System.Windows.Forms.Timer _refreshTimer;

        //客户端相关
        private Dictionary<string, TCP_Client> _clients = new();
        private Dictionary<string, string> _clientsText = new();
        private string ClientIP = "10.100.208.109";
        private string ClientPort = "8080";
        private TCP_Client CunnectClient;
        private string CunnectClientText;

        public Form1()
        {
            InitializeComponent();
            InitializeEvents();
            //InitializeTimer();
        }

        /// <summary>
        /// 初始化事件绑定
        /// </summary>
        private void InitializeEvents()
        {

        }

        /// <summary>
        /// 初始化定时器，用于刷新连接列表
        /// </summary>
        private void InitializeTimer()
        {
            _refreshTimer = new System.Windows.Forms.Timer();
            _refreshTimer.Interval = 2000; // 2秒刷新一次
            _refreshTimer.Tick += (s, e) => RefreshConnections();
            _refreshTimer.Start();
        }

        #region 服务器控制

        /// <summary>
        /// 启动服务器
        /// </summary>
        private async void Btn_StartServer_Click(object sender, EventArgs e)
        {
            try
            {
                if (!int.TryParse(txt_Port.Text, out int port))
                {
                    MessageBox.Show("请输入有效的端口号！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                _server = new TCP_Server(port);
                _server.HaveNewConnection += (connection) =>
                {
                    connection.OnMessageReceive += (message) =>
                    {
                        Log($"(收到消息来自 {connection.IP}:{connection.Port}):\n {message}");
                        string ReceiveMessage = AnalysisMessage.Analysis(message);
                        if (!string.IsNullOrEmpty(ReceiveMessage))
                        {
                            _server.SendTo($"{connection.IP}:{connection.Port}", ReceiveMessage);
                            Log($"({connection.IP}:{connection.Port} 触发<{message.Split(',')[0]}>指令)-回复:\n {ReceiveMessage}");
                        }
                    };
                    Log($"新连接: {connection.IP}:{connection.Port}");
                    RefreshConnections();
                };
                _server.HaveConnectionClose += (connection) =>
                {
                    Log($"连接断开: {connection.IP}:{connection.Port}");
                    RefreshConnections();
                };
                _ = Task.Run(async () => await _server.StartAsync());

                btn_StartServer.Enabled = false;
                btn_StopServer.Enabled = true;
                txt_Port.Enabled = false;

                // 等待服务器启动完成，然后更新 IP 显示
                await Task.Delay(100);
                this.Invoke(new Action(() =>
                {
                    label_ServerIP.Text = $"服务器IP: {_server.ServerIP}";
                }));

                Log($"服务器已启动，监听端口: {port}，IP: {_server.ServerIP}");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动服务器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 停止服务器
        /// </summary>
        private async void Btn_StopServer_Click(object sender, EventArgs e)
        {
            try
            {
                if (_server != null)
                {
                    await _server.StopAsync();
                    _server = null;
                }

                btn_StartServer.Enabled = true;
                btn_StopServer.Enabled = false;
                txt_Port.Enabled = true;

                // 清空服务器 IP 显示
                this.Invoke(new Action(() =>
                {
                    label_ServerIP.Text = "服务器IP:";
                }));

                Log("服务器已停止");
                ClearConnections();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停止服务器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

        #region 连接管理

        /// <summary>
        /// 刷新连接列表
        /// </summary>
        private void Btn_RefreshConnections_Click(object sender, EventArgs e)
        {
            RefreshConnections();
        }

        /// <summary>
        /// 刷新连接列表
        /// </summary>
        private void RefreshConnections()
        {
            if (_server == null) return;

            this.Invoke(new Action(() =>
            {
                var connections = _server.GetConnections();

                listView_Connections.Items.Clear();
                comboBox_TargetIP.Items.Clear();
                comboBox_ConnectionIP.Items.Clear();
                checkedListBox_IPs.Items.Clear();

                foreach (var kvp in connections)
                {
                    var ip = kvp.Key;
                    var connection = kvp.Value;

                    var item = new ListViewItem(new[]
                    {
                        ip,
                        connection.Port.ToString(),
                        connection.IsConnected ? "已连接" : "已断开",
                        connection.OpenHeartBeat ? "启用" : "禁用"
                    });
                    listView_Connections.Items.Add(item);

                    comboBox_TargetIP.Items.Add(ip);
                    comboBox_ConnectionIP.Items.Add(ip);
                    checkedListBox_IPs.Items.Add(ip);
                }
            }));
        }

        /// <summary>
        /// 清空连接列表
        /// </summary>
        private void ClearConnections()
        {
            this.Invoke(new Action(() =>
            {
                listView_Connections.Items.Clear();
                comboBox_TargetIP.Items.Clear();
                comboBox_ConnectionIP.Items.Clear();
                checkedListBox_IPs.Items.Clear();
            }));
        }

        /// <summary>
        /// 断开选中的连接
        /// </summary>
        private void Btn_DisconnectSelected_Click(object sender, EventArgs e)
        {
            if (listView_Connections.SelectedItems.Count == 0)
            {
                MessageBox.Show("请先选择一个连接！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var selectedItem = listView_Connections.SelectedItems[0];
            var ip = selectedItem.SubItems[0].Text;

            // 这里可以实现断开特定连接的逻辑
            Log($"请求断开连接: {ip}");
        }

        #endregion

        #region 消息发送

        /// <summary>
        /// 广播发送
        /// </summary>
        private void Btn_Broadcast_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                MessageBox.Show("服务器未启动！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var message = txt_BroadcastMessage.Text;
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("请输入要发送的消息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _server.Broadcast(message);
            Log($"广播消息: {message}");
        }

        /// <summary>
        /// 点对点发送
        /// </summary>
        private void Btn_SendTo_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                MessageBox.Show("服务器未启动！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBox_TargetIP.SelectedItem == null)
            {
                MessageBox.Show("请选择目标IP！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ip = comboBox_TargetIP.SelectedItem.ToString();
            var message = txt_BroadcastMessage.Text;

            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("请输入要发送的消息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            bool result = _server.SendTo(ip, message);
            Log($"向 {ip} 发送消息: {message} - {(result ? "成功" : "失败")}");
        }

        /// <summary>
        /// 批量发送
        /// </summary>
        private void Btn_SendToMultiple_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                MessageBox.Show("服务器未启动！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var selectedIPs = checkedListBox_IPs.CheckedItems.Cast<string>().ToList();
            if (selectedIPs.Count == 0)
            {
                MessageBox.Show("请至少选择一个IP！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var message = txt_BroadcastMessage.Text;
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("请输入要发送的消息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            _server.SendToMultiple(selectedIPs, message);
            Log($"向 {selectedIPs.Count} 个客户端批量发送消息: {message}");
        }

        #endregion

        #region 心跳设置

        /// <summary>
        /// 选择连接IP变化
        /// </summary>
        private void ComboBox_ConnectionIP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBox_ConnectionIP.SelectedItem == null || _server == null) return;

            var ip = comboBox_ConnectionIP.SelectedItem.ToString();
            var connections = _server.GetConnections();

            if (connections.TryGetValue(ip, out var connection))
            {
                checkBox_EnableHeartBeat.Checked = connection.OpenHeartBeat;
                txt_HeartBeatMessage.Text = connection.HeartBeatMessage;
            }
        }

        /// <summary>
        /// 应用心跳设置
        /// </summary>
        private void Btn_ApplyHeartBeat_Click(object sender, EventArgs e)
        {
            if (_server == null)
            {
                MessageBox.Show("服务器未启动！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (comboBox_ConnectionIP.SelectedItem == null)
            {
                MessageBox.Show("请选择要设置的连接IP！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ip = comboBox_ConnectionIP.SelectedItem.ToString();
            var connections = _server.GetConnections();

            if (connections.TryGetValue(ip, out var connection))
            {
                connection.OpenHeartBeat = checkBox_EnableHeartBeat.Checked;
                connection.HeartBeatMessage = txt_HeartBeatMessage.Text;

                Log($"已更新 {ip} 的心跳设置: 启用={connection.OpenHeartBeat}, 消息={connection.HeartBeatMessage}");
            }
        }

        #endregion

        #region 日志

        /// <summary>
        /// 记录日志
        /// </summary>
        private void Log(string message)
        {
            this.Invoke(new Action(() =>
            {
                var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                txt_Log.AppendText($"[{timestamp}] {message}{Environment.NewLine}");
            }));
        }

        /// <summary>
        /// 清空日志
        /// </summary>
        private void Btn_ClearLog_Click(object sender, EventArgs e)
        {
            txt_Log.Clear();
        }

        #endregion

        #region 客户端控制

        /// <summary>
        /// 添加客户端
        /// </summary>
        private void Btn_AddClient_Click(object sender, EventArgs e)
        {
            try
            {
                ClientSetting setting = new ClientSetting(ClientIP, ClientPort);
                setting.ShowDialog();
                if (setting.DialogResult == DialogResult.Cancel) return;
                ClientIP = setting.ClientIP;
                ClientPort = setting.ClientPort;
                if (!int.TryParse(ClientPort, out int serverPort))
                {
                    MessageBox.Show("请输入有效的端口号！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 创建新客户端
                var client = new TCP_Client(ClientIP, serverPort);
                int clientId = _clients.Count + 1;
                client.ClientId = clientId;
                client.OpenHeartBeat = setting.OpenHeart;
                string key = $"{client.ServerIP}:{client.ClientId}";

                // 绑定事件
                client.ConnectedChanged += (connected) =>
                {
                    this.Invoke(new Action(() =>
                    {
                        UpdateClientList();
                        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _clientsText[key]+=($"[{timestamp}] 客户端 {key} 连接状态: {(connected ? "已连接" : "已断开")}{Environment.NewLine}");
                        if (CunnectClient == client) UppdataLog(key);
                    }));
                };
                client.OnMessageReceive += (message) =>
                {
                    this.Invoke(new Action(() =>
                    {
                        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _clientsText[key] += ($"[{timestamp}] 客户端 {key} 接收:{Environment.NewLine} {message}{Environment.NewLine}");
                        if (CunnectClient == client) UppdataLog(key);
                    }));
                };
                client.OnError += (error) =>
                {
                    this.Invoke(new Action(() =>
                    {
                        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        _clientsText[key] += ($"[{timestamp}] 客户端 {key} 错误:{Environment.NewLine} {error}{Environment.NewLine}");
                        if (CunnectClient == client) UppdataLog(key);
                    }));
                };

                // 添加到客户端列表
                _clients.TryAdd(key, client);
                _clientsText.TryAdd(key, "");
                UpdateClientList();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加客户端失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 删除客户端
        /// </summary>
        private async void Btn_DeleteClient_Click(object sender, EventArgs e)
        {
            if (CunnectClient == null)
            {
                MessageBox.Show("请选择要删除的客户端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var client = CunnectClient;

                if (client != null)
                {
                    // 断开连接
                    if (client.IsConnected)
                    {
                        await client.DisconnectAsync();
                    }

                    // 从列表中移除
                    string key = $"{client.ServerIP}:{client.ClientId}";
                    _clients.Remove(key);
                    UpdateClientList();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除客户端失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 连接服务器
        /// </summary>
        private async void Btn_ConnectClient_Click(object sender, EventArgs e)
        {
            if (CunnectClient == null)
            {
                MessageBox.Show("请选择要连接的客户端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var client = CunnectClient;

                if (client != null && !client.IsConnected)
                {
                    await client.ConnectAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"连接服务器失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 断开连接
        /// </summary>
        private async void Btn_DisconnectClient_Click(object sender, EventArgs e)
        {
            if (CunnectClient == null)
            {
                MessageBox.Show("请选择要断开的客户端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var client = CunnectClient;

                if (client != null && client.IsConnected)
                {
                    await client.DisconnectAsync();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"断开连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 发送客户端消息
        /// </summary>
        private async void Btn_SendClientMessage_Click(object sender, EventArgs e)
        {
            if (CunnectClient == null)
            {
                MessageBox.Show("请选择要发送消息的客户端！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var message = txt_ClientMessage.Text;
            if (string.IsNullOrEmpty(message))
            {
                MessageBox.Show("请输入要发送的消息！", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var client = CunnectClient;

                if (client != null && client.IsConnected)
                {
                    string key = $"{client.ServerIP}:{client.ClientId}";
                    var result = await client.SendMessageAsync(message);
                    if (result)
                    {
                        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                        LogClient(key,$"[{timestamp}] 客户端 {key} 发送:{Environment.NewLine} {message}{Environment.NewLine}");
                    }
                    else
                    {
                        LogClient(key,$"客户端 {key} 发送消息失败{Environment.NewLine}");
                    }
                }
                else
                {
                    MessageBox.Show("客户端未连接！", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"发送消息失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// 更新客户端列表
        /// </summary>
        private void UpdateClientList()
        {
            this.Invoke(new Action(() =>
            {
                listView_clients.Controls.Clear();
                foreach (var client in _clients.Values)
                {
                    Button but = new()
                    {
                        Width = listView_clients.Width - 5,
                        Height = 30,
                        Text = $"{client.ServerIP}:{client.ClientId}--{(client.IsConnected ? "已连接" : "已断开")}",
                        Tag = $"{client.ServerIP}:{client.ClientId}",
                    };
                    but.Click += (sender, e) =>
                    {
                        if (sender is Button button)
                        {
                            if (CunnectClient != null)
                            {
                                string key = $"{CunnectClient.ServerIP}:{CunnectClient.ClientId}";
                                if (button.Tag.ToString() == key) return;
                            }

                            if (_clients.TryGetValue(button.Tag.ToString(), out var cunnectClient))
                                CunnectClient = cunnectClient;
                            if (_clientsText.TryGetValue(button.Tag.ToString(), out var cunnectClientText))
                            {
                                CunnectClientText = cunnectClientText;
                            }
                            txt_ClientReceive.Text = CunnectClientText;
                            txt_ClientReceive.SelectionStart = this.txt_ClientReceive.Text.Length;
                            txt_ClientReceive.SelectionLength = 0;
                            txt_ClientReceive.ScrollToCaret();
                            ShowClientsButton();
                        }
                    };
                    listView_clients.Controls.Add(but);
                }
                ShowClientsButton();
            }));
        }

        private void ShowClientsButton()
        {
            if (CunnectClient == null) return;
            listView_clients.Invoke(() =>
            {
                string key = $"{CunnectClient.ServerIP}:{CunnectClient.ClientId}";

                foreach (var button in listView_clients.Controls)
                {
                    if (button is Button btn)
                    {
                        btn.BackColor = key == btn.Tag.ToString() ? Color.YellowGreen : Color.White;
                    }
                }
            });
            groupBox_ClientControl.Invoke(() =>
            {
                btn_ConnectClient.Enabled = !CunnectClient.IsConnected;
                btn_DisconnectClient.Enabled= CunnectClient.IsConnected;
            });
        }

        private void LogClient(string key,string msg)
        {
            _clientsText[key] += msg;
            UppdataLog(key);
        }

        private void UppdataLog(string key)
        {
            CunnectClientText = _clientsText[key];
            txt_ClientReceive.Text = CunnectClientText;
            txt_ClientReceive.SelectionStart = this.txt_ClientReceive.Text.Length;
            txt_ClientReceive.SelectionLength = 0;
            txt_ClientReceive.ScrollToCaret();
        }
        #endregion

        /// <summary>
        /// 窗口关闭时停止服务器和客户端
        /// </summary>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            _refreshTimer?.Stop();

            if (_server != null)
            {
                _ = Task.Run(async () => await _server.StopAsync());
            }

            // 断开所有客户端连接
            foreach (var client in _clients.Values)
            {
                if (client.IsConnected)
                {
                    _ = Task.Run(async () => await client.DisconnectAsync());
                }
            }
        }
    }
}
