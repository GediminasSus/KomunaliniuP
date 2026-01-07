using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using KomunaliniuP.UI;
using System.Data;

namespace KomunaliniuP.Forms
{
    public partial class ModifyUtility : Form
    {
        private readonly UtilityServ _serv;
        private int? _loadedId;
        public ModifyUtility()
        {
            InitializeComponent();
            Text = "Paslaugos redagavimas";

            var db = new DbConnection(AppConfig.ConnectionString);
            _serv = new UtilityServ(new UtilityRep(db));
        }

        private void BtnModUtiLoad_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                int id = Input.RequiredInt(textBoxModUtiId, "ID");
                DataTable table = _serv.GetById(id);

                if (table.Rows.Count == 0)
                {
                    _loadedId = null;
                    throw new ArgumentException("Tokios paslaugos nėra.");
                }

                var row = table.Rows[0];
                textBoxModUtiOldName.Text = row["name"].ToString();

                textBoxModUtiName.Text = textBoxModUtiOldName.Text;

                _loadedId = id;
            });
        }

        private void BtnModUtiDelete_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedId == null)
                    throw new ArgumentException("Pirma užkraukite paslaugą.");

                int id = _loadedId.Value;

                var confirm = MessageBox.Show(
                    $"Ar tikrai norite ištrinti paslaugą ID={id}?\n\nBus ištrintos ir susijusios kainos (prices).",
                    "Patvirtinimas",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (confirm != DialogResult.Yes)
                    return;

                _serv.DeleteCascade(id);

                UiAlerts.Info("Paslauga ištrinta (kartu su kainomis).");

                textBoxModUtiId.Clear();
                textBoxModUtiOldName.Clear();
                textBoxModUtiName.Clear();
                _loadedId = null;
            });
        }

        private void BtnModUtiSave_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedId == null)
                    throw new ArgumentException("Pirma užkraukite paslaugą.");

                int id = _loadedId.Value;
                var newName = Input.Required(textBoxModUtiName, "Naujas pavadinimas");

                _serv.Update(id, newName);
                UiAlerts.Info("Išsaugota.");

                textBoxModUtiId.Text = id.ToString();
                BtnModUtiLoad_Click(sender, e);
            });
        }

        private void BtnModUtiNew_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                var name = Input.Required(textBoxModUtiName, "Pavadinimas");
                _serv.Create(name);

                UiAlerts.Info("Paslauga sukurta.");

                textBoxModUtiId.Clear();
                textBoxModUtiOldName.Clear();
                textBoxModUtiName.Clear();
                _loadedId = null;
            });
        }
    }
}
