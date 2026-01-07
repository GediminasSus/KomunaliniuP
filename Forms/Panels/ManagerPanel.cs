using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using System.Data;

namespace KomunaliniuP.Forms
{
    public partial class ManagerPanel : UserControl
    {
        private readonly DataGridView _grid;
        private readonly ManViewServ _service;
        private readonly Model.User _user;
        private DataTable? _table;

        public ManagerPanel(Model.User user)
        {
            InitializeComponent();
            _user = user;
            var db = new DbConnection(AppConfig.ConnectionString);
            var repo = new ManViewRep(db);
            _service = new ManViewServ(repo);
        }

        public void LoadAll() => LoadAll(Sort.ManComNameAsc);

        public void LoadAll(Sort sort)
        {
            var table = _service.GetAll(sort);
            dataGridViewMan.AutoGenerateColumns = true;
            dataGridViewMan.DataSource = null;
            dataGridViewMan.DataSource = table;
        }

        private void BtnManFilter_Click(object sender, EventArgs e)
        {
            var sort = ComboSortHelper.GetSort(comboBoxManFilter, SortMaps.Manager, Sort.ManComNameAsc);
            LoadAll(sort);
        }

        private void BtnRefreshManView_Click(object sender, EventArgs e)
        {
            LoadAll();
        }

        private void BtnManSearch_Click(object sender, EventArgs e)
        {
            var like = SearchHelper.ToLikeContains(textBoxManSearch.Text);

            _table = _service.Search(like);
            dataGridViewMan.DataSource = null;
            dataGridViewMan.DataSource = _table;
        }

        private void BtnManComEdit_Click(object sender, EventArgs e)
        {
            using (var form = new ModifyComUti())
            {
                form.ShowDialog();
            }
        }
    }
}
