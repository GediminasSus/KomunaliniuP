using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using KomunaliniuP.UI;


namespace KomunaliniuP.Forms
{
    public partial class ModifyComUti : Form
    {
        private readonly UtilityServ _utilityServ;
        private readonly PriceServ _priceServ;
        private int? _loadedCommunityId;

        public ModifyComUti()
        {
            InitializeComponent();
            Text = "Bendrijos paslaugų kainų redagavimas";
            var db = new DbConnection(AppConfig.ConnectionString);
            _utilityServ = new UtilityServ(new UtilityRep(db));
            _priceServ = new PriceServ(new PriceRep(db));

            txtCommunityName.ReadOnly = true;

            LoadServicesToCombo();
            cmbService.SelectedIndexChanged += cmbService_SelectedIndexChanged;
        }
        private void LoadServicesToCombo()
        {
            FormRunner.Run(() =>
            {
                var list = _utilityServ.GetAll(); 

                cmbService.DataSource = null;
                cmbService.DisplayMember = "Name";
                cmbService.ValueMember = "Id";
                cmbService.DataSource = list;

                if (list.Count > 0)
                    cmbService.SelectedIndex = 0;
            });
        }
        private void btnLoad_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                int communityId = Input.RequiredInt(txtCommunityId, "ID");

                var table = _priceServ.GetCommunityById(communityId);
                if (table.Rows.Count == 0)
                {
                    _loadedCommunityId = null;
                    throw new ArgumentException("Tokios bendrijos nėra.");
                }

                var row = table.Rows[0];
                txtCommunityName.Text = row["name"].ToString();

                _loadedCommunityId = communityId;

                LoadPriceForSelectedService();
            });
        }

        private void cmbService_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (_loadedCommunityId == null) return;

            FormRunner.Run(() =>
            {
                LoadPriceForSelectedService();
            });
        }

        private void LoadPriceForSelectedService()
        {
            if (_loadedCommunityId == null) return;
            if (cmbService.SelectedValue == null) return;

            int communityId = _loadedCommunityId.Value;
            int serviceId = Convert.ToInt32(cmbService.SelectedValue);

            var price = _priceServ.GetPrice(communityId, serviceId);

            if (price == null)
            {
                txtPrice.Text = ""; 
                btnAdd.Enabled = true;
                btnUpdate.Enabled = false;
                btnDelete.Enabled = false;
            }
            else
            {
                txtPrice.Text = price.Value.ToString("0.00");
                btnAdd.Enabled = false;
                btnUpdate.Enabled = true;
                btnDelete.Enabled = true;
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedCommunityId == null)
                    throw new ArgumentException("Pirma užkraukite bendriją.");

                if (cmbService.SelectedValue == null)
                    throw new ArgumentException("Pasirinkite paslaugą.");

                int communityId = _loadedCommunityId.Value;
                int serviceId = Convert.ToInt32(cmbService.SelectedValue);
                decimal price = Input.RequiredDecimal(txtPrice, "Kaina");

                _priceServ.AddPrice(communityId, serviceId, price);
                UiAlerts.Info("Paslauga pridėta bendrijai.");

                LoadPriceForSelectedService();
            });
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedCommunityId == null)
                    throw new ArgumentException("Pirma užkraukite bendriją.");

                if (cmbService.SelectedValue == null)
                    throw new ArgumentException("Pasirinkite paslaugą.");

                int communityId = _loadedCommunityId.Value;
                int serviceId = Convert.ToInt32(cmbService.SelectedValue);
                decimal price = Input.RequiredDecimal(txtPrice, "Kaina");

                _priceServ.UpdatePrice(communityId, serviceId, price);
                UiAlerts.Info("Kaina pakeista.");

                LoadPriceForSelectedService();
            });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedCommunityId == null)
                    throw new ArgumentException("Pirma užkraukite bendriją.");

                if (cmbService.SelectedValue == null)
                    throw new ArgumentException("Pasirinkite paslaugą.");

                int communityId = _loadedCommunityId.Value;
                int serviceId = Convert.ToInt32(cmbService.SelectedValue);

                var confirm = MessageBox.Show(
                    "Ar tikrai norite ištrinti šią paslaugą iš bendrijos?",
                    "Patvirtinimas",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes) return;

                _priceServ.DeletePrice(communityId, serviceId);
                UiAlerts.Info("Paslauga pašalinta iš bendrijos.");

                LoadPriceForSelectedService();
            });
        }
    }
}
