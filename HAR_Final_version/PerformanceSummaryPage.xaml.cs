namespace HAR_Final_version
{
    public partial class PerformanceSummaryPage : ContentPage
    {
        private readonly PerformanceSummaryViewModel _viewModel;

        public PerformanceSummaryPage()
        {
            InitializeComponent();
            _viewModel = new PerformanceSummaryViewModel();
            BindingContext = _viewModel;
        }

        private void OnDaySelected(object sender, EventArgs e)
        {
            _viewModel.LoadDayData();
            _viewModel.SelectedTab = "Day";
        }

        private void OnWeekSelected(object sender, EventArgs e)
        {
            _viewModel.LoadWeekData();
            _viewModel.SelectedTab = "Week";
        }

        private void OnMonthSelected(object sender, EventArgs e)
        {
            _viewModel.LoadMonthData();
            _viewModel.SelectedTab = "Month";
        }
    }
}
