using KomunaliniuP.Common;
using KomunaliniuP.Data;
using KomunaliniuP.Data.Repsitory;
using KomunaliniuP.Model;
using KomunaliniuP.Service;
using KomunaliniuP.UI;
using System;


namespace KomunaliniuP.Forms
{
    public partial class LoginPanel : UserControl
    {
        public event Action<User>? LoginSucceeded;
        private readonly Authentication _Authentication;
        public LoginPanel()
        {
            InitializeComponent();
            var db = new DbConnection(AppConfig.ConnectionString);
            var userRepo = new UserRepository(db);
            _Authentication = new Authentication(userRepo);
        }


        private void btnLgn_click(object sender, EventArgs e)
        {
            FormRunner.Run(() =>
            {

                var user = _Authentication.Login(
                BoxLgnName.Text.Trim(),
                BoxLgnPassw.Text
            );

                LoginSucceeded?.Invoke(user);
            });
        }
    }
}
