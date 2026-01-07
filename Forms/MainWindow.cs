using KomunaliniuP.Common;
using KomunaliniuP.Forms;
using KomunaliniuP.Model;


namespace KomunaliniuP
{
    public partial class MainWindow : Form
    {
        public MainWindow()
        {
            InitializeComponent();
            ShowLogin();
        }


        private void ShowLogin()
        {
            Text = "Komunalinių paslaugų valdymo sistema - Prisijungimas";
            var login = new LoginPanel();
            login.LoginSucceeded += user => ShowRolePanel(user);
            ShowView(login);
        }

        private void ShowRolePanel(User user)
        {
            Text = $"Komunalinių paslaugų valdymo sistema - Prisijungęs kaip {user.Name} {user.Surname} ({user.Role})";
            UserControl panel = user.Role switch
            {
                RoleType.Admin => new AdminPanel(user),
                RoleType.Manager => new ManagerPanel(user),
                RoleType.Resident => new ResidentPanel(user),
                _ => throw new AppException(ErrorCode.Unknown, $"Unknown role: {user.Role}")
            };

            ShowView(panel);
        }
        private void ShowView(UserControl view)
        {
            contentPanel.Controls.Clear();
            view.Dock = DockStyle.Fill;
            contentPanel.Controls.Add(view);
        }

    }
}
