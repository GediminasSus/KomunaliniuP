using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repository;
using KomunaliniuP.Service;
using KomunaliniuP.UI;

namespace KomunaliniuP.Forms
{
    public partial class AddUser : Form
    {
        private readonly UserServ _userServ;
        private readonly CommunityServ _comServ;

        public AddUser()
        {
            InitializeComponent();
            Text = "Naujo vartotojo kūrimas";

            var db = new DbConnection(AppConfig.ConnectionString);


            _userServ = new UserServ(new UserRep(db));
            _comServ = new CommunityServ(new CommunityRep(db));

            LoadCommunities();
        }

        private void LoadCommunities()
        {
            FormRunner.Run(() =>
            {
                var list = _comServ.GetAll();

                cmbAddUserUti.DataSource = null;
                cmbAddUserUti.DisplayMember = "Name";
                cmbAddUserUti.ValueMember = "Id";
                cmbAddUserUti.DataSource = list;

                if (list.Count > 0)
                    cmbAddUserUti.SelectedIndex = 0;
            });
        }


        private void BtnAddUserGenerate_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                var name = Input.Required(textBoxAddUserName, "Vardas");
                var surname = Input.Required(textBoxAddUserSName, "Pavardė");

                var login = _userServ.GenerateLogin(name);
                textBoxAddUserLgn.Text = login;

                textBoxAddUserPass.Text = surname;
            });
        }

        private void BtnAddUserCreate_Click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {
                var name = Input.Required(textBoxAddUserName, "Vardas");
                var surname = Input.Required(textBoxAddUserSName, "Pavardė");
                var phone = Input.Phone(textBoxAddUserPnumber, "Tel. numeris");
                var email = Input.Email(textBoxAddUserEmail, "El. paštas");
                var login = Input.Required(textBoxAddUserLgn, "Prisijungimo vardas");
                var pass = Input.Required(textBoxAddUserPass, "Slaptažodis");

                bool isManager = checkBoxAddUserRole.Checked;

                if (cmbAddUserUti.SelectedValue == null)
                    throw new ArgumentException("Pasirinkite bendriją.");

                int communityId = Convert.ToInt32(cmbAddUserUti.SelectedValue);

                _userServ.CreateUser(
                    name, surname, isManager,
                    communityId,
                    phone, email,
                    login, pass
                );

                UiAlerts.Info("Vartotojas sukurtas.");


                textBoxAddUserName.Clear();
                textBoxAddUserSName.Clear();
                textBoxAddUserPnumber.Clear();
                textBoxAddUserEmail.Clear();
                textBoxAddUserLgn.Clear();
                textBoxAddUserPass.Clear();
                checkBoxAddUserRole.Checked = false;
                cmbAddUserUti.SelectedIndex = 0;
            });
        }
    }
}
