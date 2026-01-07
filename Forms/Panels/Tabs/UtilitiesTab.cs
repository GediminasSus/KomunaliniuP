using KomunaliniuP.Common;
using KomunaliniuP.Service;
using KomunaliniuP.UI;


namespace KomunaliniuP.Forms.Panels.Tabs
{
    public class UtilitiesTab

    {
        private readonly DataGridView _grid;
        private readonly UtilityServ _service;

        public UtilitiesTab(DataGridView grid, UtilityServ service)
        {
            _grid = grid;
            _service = service;
        }
        public void LoadAll() => LoadAll(Sort.UtiNameAsc);

        public void LoadAll(Sort sort)
        {
            var list = _service.GetAll(sort);
            _grid.DataSource = null;
            _grid.DataSource = list;
        }
        public void Search(string term)
        {
            try
            {
                var like = SearchHelper.ToLikeContains(term);
                var list = _service.Search(like);
                _grid.DataSource = null;
                _grid.DataSource = list;
            }
            catch (AppException ex)
            {
                UiAlerts.Error(ErrorMessages.Get(ex.Code));
            }
        }

    }
}

