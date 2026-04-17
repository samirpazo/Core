using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using Sunexpert.FreshProduction.Domain;
using SunExpert.Helper.Plugin;
using SunExpert.Security.Domain;
using SunExpertSAP.ApiHelper;
using SunExpertSAP.Entities;


namespace SunExpertSAP
{
    public partial class Packing : Form
    {
        public CredentialSap creadentialSap { get; set; }
        public ResponseApi atoken { get; set; }
        private string token = "";
        private string apipackig = "http://172.16.1.9:8184/api/Packing/pagination?";
        private string apipackigURL_BASE = "http://172.16.1.9:8184/api/Packing/pagination?";
        private string apilogin = "http://172.16.1.9:8184/api/account/Login";
        private string apiPackingURL_BASE = "http://172.16.1.9:8184/api/Packing/ValidateSAP?";

        public bool Procesing { get; set; }

        public Packing()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            btnLoading.Visible = false;
            cboDestiny.Items.Add("EUR");
            cboDestiny.Items.Add("USA");
            cboDestiny.Items.Add("KR");
            cboDestiny.Items.Add("ASI");

            //Task task = LoadPalletAsync();
            //Task task = LoginAsync();
            this.token = atoken.token;
        }

        private async Task LoginAsync()
        {
            SecApplicationUserCE userCE = new SecApplicationUserCE();
            userCE.UsrName = "csilva";
            userCE.UsrPassword = "CSILVA123";

            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute
            oReply = await Consumer.Execute<ResponseApi>(apilogin, ApiHelper.methodHttp.POST, userCE, "");
            //Poblamos el datagridview
            //this.dgvPallets.DataSource = oReply.Data;
            if (oReply.Data != null)
            {
                atoken = (ResponseApi)oReply.Data;
                token = ((ResponseApi)oReply.Data).token;
                //MessageBox.Show(((ResponseApi)oReply.Data).token);
                //MessageBox.Show(((ResponseApi)oReply.Data).tokenRefresh.ToString());
            }

            if (oReply.Data == null)
            {
                MessageBox.Show(oReply.StatusCode);

            }
        }

        private async Task LoadPalletAsync(int start, int length, string usrID)
        {
            //, SqlHelper.SqlParameter("Length", dt.length)
            //  , SqlHelper.SqlParameter("Start", dt.start)
            //  , SqlHelper.SqlParameter("Column", dt.orderColumn)
            //  , SqlHelper.SqlParameter("Dir", dt.orderDir)
            //  , SqlHelper.SqlParameter("Search", dt.searchText)
            //  //, SqlHelper.SqlParameter("FltID", obj.FltID)
            //  , SqlHelper.SqlParameter("TypeProcessingPlant", obj.TypeProcessingPlant)
            //  , SqlHelper.SqlParameter("TypeCrop", obj.TypeCrop)
            //  , SqlHelper.SqlParameter("VrtID", obj.VrtID)
            //  , SqlHelper.SqlParameter("TypeCultive", obj.TypeCultive)
            //  , SqlHelper.SqlParameter("cDateInitial", obj.cDateInitial)
            //  , SqlHelper.SqlParameter("cDateFin", obj.cDateFin)


            DataTableRequest dtr = new DataTableRequest();
            dtr.filter = new
            {
                ordAreProduction = cboDestiny.SelectedItem.ToString(),
                cDateInitial = dtpDateInitial.Value.ToString("yyyy-MM-dd"),
                cDateFin = dtpDateEnd.Value.ToString("yyyy-MM-dd")
            };

            dtr.length = length;
            dtr.start = start;
            dtr.searchText = txtSearch.Text.Trim();

            //Instanciamos un objeto Reply
            Reply oReply = new Reply();
            //poblamos el objeto con el método generic Execute

            apipackig = apipackigURL_BASE + $"requestID={usrID}";

            oReply = await Consumer.Execute<DataTableAdapterSap>(apipackig, ApiHelper.methodHttp.POST, dtr, token);
            //Poblamos el datagridview

            Procesing = false;
            btnSearch.Enabled = !Procesing;

            //Mostramos el statuscode devuelto, podemos añadirle lógica de validación
            if (oReply == null || oReply.StatusCode == "BadRequest")
            {
                MessageBox.Show(oReply.StatusCode);
                return;
            }
            if (oReply.Data == null)
            {
                MessageBox.Show(oReply.StatusCode);
                return;
            }

            var dts = ((DataTableAdapterSap)oReply.Data);

            var text = dts.data;

            lblTotal.Text = dts.recordsTotal.ToString();
            lblBeginPag.Text = (start + 1).ToString();
            lblEndPag.Text = (start + length - 1).ToString();
            //var list = (List<PrfPackingCE>)(dts.data);
            //var list = JsonConvert.DeserializeObject<List<PrfPackingCE>>(dts.data.ToString());

            this.dgvPallets.DataSource = text;

            this.btnSearch.Enabled = true;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (Procesing)
            {
                return;
            }
            if (cboDestiny.SelectedItem == null)
            {
                cboDestiny.Focus();
                MessageBox.Show("Seleccione Destino");

                return;
            }

            if (this.token == "")
            {
                MessageBox.Show("No Hay Token");

                return;
            }

            Procesing = true;
            btnSearch.Enabled = !Procesing;

            var userapi = JsonConvert.DeserializeObject<SecUser>(atoken.user.ToString());
            Task task = LoadPalletAsync(0, 10, userapi.UsrID.ToString());
        }

        private async Task<bool> ShowDetailAsync()
        {

            PrfPackingCE obj = new PrfPackingCE();

            obj.PltID = Convert.ToInt32(dgvPallets.CurrentRow.Cells["PltID"].Value.ToString());
            obj.PltNumberCorrelative = Convert.ToInt32(dgvPallets.CurrentRow.Cells["PltNumberCorrelative"].Value.ToString());
            obj.PltState = Convert.ToByte(dgvPallets.CurrentRow.Cells["PltState"].Value.ToString());
            obj.PltGrossWeight = Convert.ToDecimal(dgvPallets.CurrentRow.Cells["PltGrossWeight"].Value.ToString());
            obj.UwoOrderProductionID = Convert.ToInt32(dgvPallets.CurrentRow.Cells["UwoOrderProductionID"].Value.ToString());
            obj.OrdID = Convert.ToInt32(dgvPallets.CurrentRow.Cells["OrdID"].Value.ToString());
            obj.UwoCustomerName = dgvPallets.CurrentRow.Cells["UwoCustomerName"].Value.ToString();

            obj.RcfID = Convert.ToInt32(dgvPallets.CurrentRow.Cells["RcfID"].Value.ToString());
            obj.PltDate = Convert.ToDateTime(dgvPallets.CurrentRow.Cells["PltDate"].Value.ToString());
            obj.UwoMaterialListID = dgvPallets.CurrentRow.Cells["UwoMaterialListID"].Value.ToString();
            obj.UwoMaterialListNumberBoxes = Convert.ToInt32(dgvPallets.CurrentRow.Cells["UwoMaterialListNumberBoxes"].Value.ToString());
            obj.PltFruitxBoxe = Convert.ToInt32(dgvPallets.CurrentRow.Cells["PltFruitxBoxe"].Value.ToString());
            obj.TypeCaliberName = dgvPallets.CurrentRow.Cells["TypeCaliberName"].Value.ToString();
            obj.TypeCultiveName = dgvPallets.CurrentRow.Cells["TypeCultiveName"].Value.ToString();
            obj.TypeQualityPalletName = dgvPallets.CurrentRow.Cells["TypeQualityPalletName"].Value.ToString();
            obj.VrtName = dgvPallets.CurrentRow.Cells["VrtName"].Value.ToString();

            obj.PltWeightNet = Convert.ToDecimal(dgvPallets.CurrentRow.Cells["PltWeightNet"].Value.ToString());

            var userapi = JsonConvert.DeserializeObject<SecUser>(atoken.user.ToString());



            if (obj.PltState == 2)
            {
                MessageBox.Show("El Pallet " +
                           obj.PltNumberCorrelative.ToString() +
                            " Ya esta cargado en SAP",
                        "warning");
                return false;
            }
            if (obj.PltGrossWeight == 0)
            {
                MessageBox.Show("No se ha Pesado el Pallet ==> "
                    + obj.PltID
                        , "warning");
                return false;
            }

            FormDetail detail = new FormDetail(obj, atoken);
            detail.creadentialSap = this.creadentialSap;

            var modal = detail.ShowDialog();
            if (modal == DialogResult.OK)
            {
                dgvPallets.DataSource = true;
            }
            btnLoading.Visible = false;
            return true;
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (cboDestiny.SelectedItem == null)
            {
                cboDestiny.Focus();
                MessageBox.Show("Seleccione Destino");

                return;
            }
            Procesing = true;
            btnSearch.Enabled = !Procesing;
            var start = Convert.ToInt32(lblEndPag.Text) + 1;
            var fin = Convert.ToInt32(lblTotal.Text);

            if (start > fin)
            {

                return;
            }
            var userapi = JsonConvert.DeserializeObject<SecUser>(atoken.user.ToString());


            Task task = LoadPalletAsync(start, 10, userapi.UsrID.ToString());
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            if (Convert.ToInt32(lblBeginPag.Text) == 1)
            {
                MessageBox.Show("a cerp");
                return;
            }

            if (cboDestiny.SelectedItem == null)
            {
                cboDestiny.Focus();
                MessageBox.Show("Seleccione Destino");

                return;
            }
            Procesing = true;
            btnSearch.Enabled = !Procesing;

            var length = 10 + 1;

            var start = Convert.ToInt32(lblBeginPag.Text) - length;
            //var fin = Convert.ToInt32(lblTotal.Text);

            if (start <= 0)
            {
                start = 1;
            }

            var userapi = JsonConvert.DeserializeObject<SecUser>(atoken.user.ToString());
            Task task = LoadPalletAsync(start, 10, userapi.UsrID.ToString());
        }

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Convert.ToInt32(e.KeyChar) == 13)
            {
                this.btnSearch_Click(sender, e);

            }
        }

        private async void btnShowDetail_Click(object sender, EventArgs e)
        {
            btnLoading.Visible = true;
            var answer = await ShowDetailAsync();
        }
    }
}
