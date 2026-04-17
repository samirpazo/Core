using System;
using System.Configuration;
using System.Windows.Forms;
using Newtonsoft.Json;
using SunExpert.Framework.Encrypt;
using SunExpert.Security.Domain;
using SunExpertSAP.ApiHelper;
using SunExpertSAP.Entities;

namespace SunExpertSAP
{
    public partial class FormParent : Form
    {
        public ResponseApi atoken { get; set; }
        public CredentialSap userSAP { get; set; }



        Packing packing;
        FormLogin loginForm;


        public FormParent()
        {
            InitializeComponent();
        }

        private void btnFormPacking_Click(object sender, EventArgs e)
        {
            if (packing == null || packing.IsDisposed)
            {
                packing = new Packing();
            }
            packing.MdiParent = this;
            packing.atoken = atoken;
            packing.creadentialSap = this.userSAP;


            if (packing.creadentialSap.userSAP == "" || packing.creadentialSap.passwordSAP == "")
            {
                MessageBox.Show("Por Favor colocar sus credenciales de SAP");
                return;
            }

            // Display the child form.
            packing.Show();
        }

        private async void SunExpertSap_Load(object sender, EventArgs e)
        {
            this.userSAP = new CredentialSap();
            if (atoken == null)
            {
                MessageBox.Show("No tienes credenciales");
                return;
            }

            if (atoken.user == null)
            {
                MessageBox.Show("No tienes credenciales");
                this.Hide();
                FormLogin login = new FormLogin();
                login.Show();
                return;
            }

            this.lblBdSap.Text = ConfigurationManager.AppSettings["SAP_COMPANY"].ToString();

            var userapi = JsonConvert.DeserializeObject<SecApplicationUserCE>(atoken.user.ToString());


            string apicredentialSapURLBASE = "http://172.16.1.9:8184/api/userSAP/SecUserSAPCEByUser?";
            string apicredentialSap = $"UssUserID={userapi.UsrID}&requestID={userapi.UsrID}";

            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute
            oReply = await Consumer.Execute<SecUserSAPCE>(apicredentialSapURLBASE + apicredentialSap, ApiHelper.methodHttp.POST, "", atoken.token);
            //Poblamos el datagridview

            if (oReply.Data == null)
            {
                MessageBox.Show("No tienes credenciales de SAP");
                return;
            }

            if (oReply.StatusCode == "BadRequest")
            {
                MessageBox.Show("No tienes credenciales de SAP");
                return;
            }

            var apiUserSap = (SecUserSAPCE)oReply.Data;

            userSAP.userSAP = apiUserSap.UssUserCode;
            userSAP.passwordSAP = Encrypter.Decrypt(apiUserSap.UssPassword);


            this.txtUserSAP.Text = userSAP.userSAP;
            this.txtPasswordSAP.Text = userSAP.passwordSAP;
        }

        private void tsmiClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FormParent_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnSaveCredentialSAp_Click(object sender, EventArgs e)
        {
            this.userSAP.userSAP = txtUserSAP.Text.Trim();
            this.userSAP.passwordSAP = txtPasswordSAP.Text.Trim();

        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            txtPasswordSAP.UseSystemPasswordChar = !txtPasswordSAP.UseSystemPasswordChar;
        }
    }
}
