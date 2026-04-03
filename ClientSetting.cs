using System.ComponentModel;
using System.Net;
using System.Text.RegularExpressions;

namespace TCP_Test
{
    public partial class ClientSetting : Form
    {
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ClientIP
        {
            get
            {
                return this.txt_ClientIP.Text;
            }
            set
            {
                this.txt_ClientIP.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public string ClientPort
        {
            get
            {
                return this.txt_ClientPort.Text;
            }
            set
            {
                this.txt_ClientPort.Text = value;
            }
        }

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public bool OpenHeart;

        public ClientSetting(string Ip = "", string port = "")
        {
            InitializeComponent();
            if (!string.IsNullOrEmpty(Ip) && !string.IsNullOrEmpty(port))
            {
                this.ClientIP = Ip;
                this.ClientPort = port;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(ClientIP) && IsIPv4(ClientIP))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                err_txt.Text = "请输入正确的ip地址格式";
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
        public static bool IsIPv4(string input)
        {
            const string ipv4Pattern = @"^((25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)\.){3}(25[0-5]|2[0-4][0-9]|[01]?[0-9][0-9]?)$";
            return Regex.IsMatch(input, ipv4Pattern);
        }

        private void checkBox_EnableHeartBeat_CheckedChanged(object sender, EventArgs e)
        {
            OpenHeart=checkBox_EnableHeartBeat.Checked;
        }
    }
}
