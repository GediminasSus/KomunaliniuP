using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using KomunaliniuP.UI;
using System.Data;

namespace KomunaliniuP.Forms
{
    public partial class DeleteUser : Form
    {
        private readonly UserServ _userServ;
        private int? _loadedUserId; 

        public DeleteUser()
        {
            InitializeComponent();
            Text = "Vartotojo šalinimas";

            var db = new DbConnection(AppConfig.ConnectionString);
            _userServ = new UserServ(new UserRep(db));

            dgvDeleteUser.AutoGenerateColumns = true;
        }

        private void BtnDeleteUserLoad_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                int id = Input.RequiredInt(textBoxDeleteUserID, "ID");

                DataTable table = _userServ.GetUserById(id);

                dgvDeleteUser.DataSource = null;
                dgvDeleteUser.DataSource = table;

                if (table.Rows.Count == 0)
                {
                    _loadedUserId = null;
                    throw new AppException(ErrorCode.UserNotFound);
                }

                _loadedUserId = id;
            });
        }

        private void BtnDeleteUserDelete_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                if (_loadedUserId == null)
                    throw new ArgumentException("Pirma užkraukite vartotoją.");

                int id = _loadedUserId.Value;

                var confirm = MessageBox.Show(
                    $"Ar tikrai norite ištrinti vartotoją ID={id}?",
                    "Patvirtinimas",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirm != DialogResult.Yes)
                    return;

                _userServ.DeleteUser(id);

                UiAlerts.Info("Vartotojas ištrintas.");

                dgvDeleteUser.DataSource = null;
                textBoxDeleteUserID.Clear();
                _loadedUserId = null;
            });
        }
    }
}
