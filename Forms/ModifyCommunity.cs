using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using KomunaliniuP.UI;

namespace KomunaliniuP.Forms
{
    public partial class ModifyCommunity : Form
    {
        private readonly CommunityServ _serv;
        private int? _loadedId;

        public ModifyCommunity()
        {
            InitializeComponent();
            Text = "Bendrijos redagavimas";

            var db = new DbConnection(AppConfig.ConnectionString);
            _serv = new CommunityServ(new CommunityRep(db));
        }
        private void BtnModComLoad_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                int id = Input.RequiredInt(textBoxModComId, "ID");
                var table = _serv.GetById(id);

                if (table.Rows.Count == 0)
                {
                    _loadedId = null;
                    throw new ArgumentException("Tokios bendrijos nėra.");
                }

                var row = table.Rows[0];

                textBoxModComName.Text = row["name"].ToString();
                textBoxModComAdress.Text = row["address"].ToString();
                textBoxModComNameEdit.Text = textBoxModComName.Text;
                textBoxModComAdressEdit.Text = textBoxModComAdress.Text;

                _loadedId = id;
            });
        }

        private void BtnModComDelete_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedId == null)
                    throw new ArgumentException("Pirma užkraukite bendriją.");

                int id = _loadedId.Value;

                var confirm = MessageBox.Show(
                    $"Ar tikrai norite ištrinti bendriją ID={id}?\n\nBus ištrinti ir vartotojai bei kainos.",
                    "Patvirtinimas",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                _serv.DeleteCascade(id);

                UiAlerts.Info("Bendrija ištrinta (kartu su vartotojais ir kainomis).");

                textBoxModComId.Clear();
                textBoxModComName.Clear();
                textBoxModComAdress.Clear();
                textBoxModComNameEdit.Clear();
                textBoxModComAdressEdit.Clear();
                _loadedId = null;
            });
        }

        private void BtnModComSave_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedId == null)
                    throw new ArgumentException("Pirma užkraukite bendriją.");

                int id = _loadedId.Value;
                var newName = Input.Required(textBoxModComNameEdit, "Naujas pavadinimas");
                var newAddress = Input.Required(textBoxModComAdressEdit, "Naujas adresas");

                _serv.Update(id, newName, newAddress);

                UiAlerts.Info("Pakeitimai išsaugoti.");


                textBoxModComId.Text = id.ToString();
                BtnModComLoad_Click(sender, e);
            });
        }

        private void BtnModComNew_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                var name = Input.Required(textBoxModComNameEdit, "Pavadinimas");
                var address = Input.Required(textBoxModComAdressEdit, "Adresas");

                _serv.Create(name, address);

                UiAlerts.Info("Bendrija sukurta.");

                textBoxModComId.Clear();
                textBoxModComName.Clear();
                textBoxModComAdress.Clear();
                textBoxModComNameEdit.Clear();
                textBoxModComAdressEdit.Clear();
                _loadedId = null;
            });
        }
    }
}
