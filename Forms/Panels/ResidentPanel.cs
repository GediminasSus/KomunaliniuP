using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Model;
using KomunaliniuP.Service;
using KomunaliniuP.UI;
using System.Data;

namespace KomunaliniuP.Forms
{
    public partial class ResidentPanel : UserControl
    {
        private readonly User _user;
        private readonly ResidentViewServ _service;
        private readonly ResidentViewRep _repo;
        private DataTable? _table;

        public ResidentPanel(User user)
        {
            InitializeComponent();

            _user = user;

            var db = new DbConnection(AppConfig.ConnectionString);
            var repo = new ResidentViewRep(db);
            _service = new ResidentViewServ(repo);

            FormRunner.Run(() =>
            {
                LoadForCurrentResident();
            });
        }

        private void LoadForCurrentResident()
        {
                _table = _service.GetForUser(_user.Id);
                dataGridView1User.AutoGenerateColumns = true;
                dataGridView1User.DataSource = null;
                dataGridView1User.DataSource = _table;
                decimal total = 0m;
                foreach (DataRow row in _table.Rows)
                {
                    if (row["price_per_resident"] != DBNull.Value)
                        total += Convert.ToDecimal(row["price_per_resident"]);
                }

                labelTotal.Text = $"Suma vienam gyventojui: {total:0.00}";
        }

        private void BtnUserRefresh_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                LoadForCurrentResident();
            });
        }
    }
}
