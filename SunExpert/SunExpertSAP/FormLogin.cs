using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using SunExpert.Framework.Encrypt;
using SunExpert.Security.Domain;
using SunExpertSAP.ApiHelper;

namespace SunExpertSAP
{
    public partial class FormLogin : Form
    {
        private string apilogin = "http://172.16.1.9:8184/api/account/Login";
        private ResponseApi atoken;


        public FormLogin()
        {
            InitializeComponent();
        }

        private void FormLogin_Load(object sender, EventArgs e)
        {

            //userCE.UsrName = "csilva";
            //userCE.UsrPassword = "CSILVA123";


        }

        private async Task<bool> LoginAsync(string UsrName, string UsrPassword)
        {
            bool answer = false;
            string encryptPassword = Encrypter.Encrypt(UsrPassword);

            SecApplicationUserCE userCE = new SecApplicationUserCE();

            userCE.UsrName = UsrName;              
            userCE.UsrPassword = encryptPassword;

            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute
            oReply = await Consumer.Execute<ResponseApi>(apilogin, ApiHelper.methodHttp.POST, userCE, "");
            //Poblamos el datagridview
            //this.dgvPallets.DataSource = oReply.Data;


            if (oReply.Data == null)
            {
                MessageBox.Show(oReply.StatusCode, "Aviso");
                answer = false;
                return false;
            }

            if (oReply.StatusCode == "BadRequest")
            {
                MessageBox.Show("Credenciales Incorrectas", "Aviso");
                answer = false;
                return false;
            }
            atoken = (ResponseApi)oReply.Data;
            //token = ((ResponseApi)oReply.Data).token;
            //MessageBox.Show(((ResponseApi)oReply.Data).token);
            //MessageBox.Show(((ResponseApi)oReply.Data).tokenRefresh.ToString());
            answer = true;
            return answer;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void btnEnter_Click(object sender, EventArgs e)
        {
            var usrName = txtUser.Text.Trim();
            var password = txtPassword.Text.Trim();

            if (usrName.Length == 0)
            {
                MessageBox.Show("Ingrese Usuario, Por Favor.");
                txtUser.Focus();
                return;
            }
            if (password.Length == 0)
            {
                MessageBox.Show("Ingrese Usuario, Por Favor.");
                txtPassword.Focus();
                return;
            }

            btnEnter.Enabled = false;

            var task = await LoginAsync(usrName, password);

            if (atoken == null)
            {
                MessageBox.Show("Surgio un inconveniente.");
                btnEnter.Enabled = true;
                return;
            }

            if (task)
            {
                this.Hide();
                FormParent formParent = new FormParent();
                formParent.atoken = atoken;
                formParent.Show();

            }

        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPassword.UseSystemPasswordChar = !txtPassword.UseSystemPasswordChar;
        }
    }
}
