using KomunaliniuP.Common;
using KomunaliniuP.Service;
using KomunaliniuP.UI;
using System.Data;

namespace KomunaliniuP.Forms.Panels.Tabs
{
    public class UsersTab
    {
        private readonly DataGridView _grid;
        private readonly UserServ _service;

        public UsersTab(DataGridView grid, UserServ service)
        {
            _grid = grid;
            _service = service;
        }

        public void Load(bool showAdmins, bool showManagers, bool showResidents)
        {
            try
            {
                DataTable table = _service.GetUsers(showAdmins, showManagers, showResidents);
                _grid.AutoGenerateColumns = true;
                _grid.DataSource = table;
            }
            catch (AppException ex)
            {
                UiAlerts.Error(ErrorMessages.Get(ex.Code));
            }
            catch
            {
                UiAlerts.Error(ErrorMessages.Get(ErrorCode.Unknown));
            }
        }
        public void Search(string term, bool showAdmins, bool showManagers, bool showResidents)
        {
            try
            {
                var like = SearchHelper.ToLikeContains(term);
                DataTable table = _service.SearchUsers(like, showAdmins, showManagers, showResidents);
                _grid.AutoGenerateColumns = true;
                _grid.DataSource = null;
                _grid.DataSource = table;
            }
            catch (AppException ex)
            {
                UiAlerts.Error(ErrorMessages.Get(ex.Code));
            }
            catch
            {
                UiAlerts.Error(ErrorMessages.Get(ErrorCode.Unknown));
            }
        }
    }
}
