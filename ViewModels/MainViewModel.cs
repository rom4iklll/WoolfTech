using System.Windows.Controls;
using WoolfTech.Views.Pages;

namespace WoolfTech.ViewModels
{
    /// <summary>
    /// Менеджер страниц
    /// </summary>
    public class MainViewModel
    {
        private Page _dashboardPage = new DashboardPage();

        #region Текущая страница
        private Page _currentPage;
        public Page CurrentPage
        {
            get => _currentPage;
            set => _currentPage = value;
        }
        #endregion

        public MainViewModel()
        {
            CurrentPage = _dashboardPage;
        }
    }
}
