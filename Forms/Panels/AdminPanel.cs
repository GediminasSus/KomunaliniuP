using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Forms.Panels.Tabs;
using KomunaliniuP.Model;
using KomunaliniuP.Service;



namespace KomunaliniuP.Forms
{
    public partial class AdminPanel : UserControl
    {
        private ComTab _comTab;
        private UtilitiesTab _utilityTab;
        private UsersTab _usersTab;


        public AdminPanel(User user)
        {
            InitializeComponent();

            var db = new DbConnection(AppConfig.ConnectionString);
            var ComRepo = new CommunityRep(db);
            var UtiRepo = new UtilityRep(db);
            var ComService = new CommunityServ(ComRepo);
            var UtiService = new UtilityServ(UtiRepo);
            var UserRepo = new UserRep(db);
            var UserService = new UserServ(UserRepo);

            _utilityTab = new UtilitiesTab(dataGridViewUti, UtiService);
            _comTab = new ComTab(dataGridViewCom, ComService);
            _usersTab = new UsersTab(dataGridViewAdminUser, UserService);
        }


        private void BtnRefreshCom_Click(object sender, EventArgs e)
        {
            _comTab.LoadAll();
        }

        private void BtnUtiRefresh_Click(object sender, EventArgs e)
        {
            _utilityTab.LoadAll();
        }

        private void BtnAdminUserRefresh_Click(object sender, EventArgs e)
        {
            _usersTab.Load(checkBoxAdminAdmin.Checked, checkBoxAdminMan.Checked, checkBoxAdminUser.Checked);
        }

        private void BtnComSearch_Click(object sender, EventArgs e)
        {
            _comTab.Search(TextBoxComSearch.Text);
        }

        private void BtnComSort_Click(object sender, EventArgs e)
        {
            var sort = ComboSortHelper.GetSort(comboBoxComSort, SortMaps.Community, Sort.ComNameAsc);

            _comTab.LoadAll(sort);
        }

        private void BtnUtiSort_Click(object sender, EventArgs e)
        {
            var sort = ComboSortHelper.GetSort(comboBoxUtiSort, SortMaps.Utility, Sort.UtiNameAsc);
            _utilityTab.LoadAll(sort);
        }

        private void BtnUtiSearch_Click(object sender, EventArgs e)
        {
            _utilityTab.Search(textBoxUtiSearch.Text);
        }

        private void BtnAdminUserSearch_Click(object sender, EventArgs e)
        {
            _usersTab.Search(
            textBoxAdminUserSearch.Text,
            checkBoxAdminAdmin.Checked,
            checkBoxAdminMan.Checked,
            checkBoxAdminUser.Checked
            );
        }

        private void BtnAdmUserCrt_Click(object sender, EventArgs e)
        {
            using (var form = new AddUser())
            {
                form.ShowDialog();
            }
        }

        private void BtnAdminUserDelete_Click(object sender, EventArgs e)
        {
            using (var form = new DeleteUser())
            {
                form.ShowDialog();
            }
        }

        private void BtnComModify_Click_1(object sender, EventArgs e)
        {
            using (var form = new ModifyCommunity())
            {
                form.ShowDialog();
            }
        }

        private void BtnUtiEdit_Click(object sender, EventArgs e)
        {
            using (var form = new ModifyUtility())
            {
                form.ShowDialog();
            }
        }
    }
}
