using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.WinUI.UI.Controls;
using System.ComponentModel;

namespace DataGridColumnSort
{
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<DataItem> SampleData { get; set; }

        public MainWindow()
        {
            this.InitializeComponent();
            InitializeData();
        }

        private void InitializeData()
        {
            SampleData = new ObservableCollection<DataItem>
            {
                new DataItem { Id = 3, Name = "Charlie" },
                new DataItem { Id = 1, Name = "Alice" },
                new DataItem { Id = 2, Name = "Bob" }
            };
        }

        private void MyDataGrid_Sorting(object sender, DataGridColumnEventArgs e)
        {
            // Get the property to sort by from the Tag
            string sortBy = e.Column.Tag?.ToString();
            if (string.IsNullOrEmpty(sortBy)) return;

            // Determine sort direction
            ListSortDirection direction = ListSortDirection.Ascending;
            if (e.Column.SortDirection == DataGridSortDirection.Ascending)
            {
                direction = ListSortDirection.Descending;
                e.Column.SortDirection = DataGridSortDirection.Descending;
            }
            else
            {
                direction = ListSortDirection.Ascending;
                e.Column.SortDirection = DataGridSortDirection.Ascending;
            }

            // Clear sort direction from other columns
            foreach (var column in MyDataGrid.Columns)
            {
                if (column != e.Column)
                {
                    column.SortDirection = null;
                }
            }

            // Get sorted list
            System.Collections.Generic.List<DataItem> sortedData;
            if (direction == ListSortDirection.Ascending)
            {
                switch (sortBy)
                {
                    case "Id":
                        sortedData = SampleData.OrderBy(x => x.Id).ToList();
                        break;
                    case "Name":
                        sortedData = SampleData.OrderBy(x => x.Name).ToList();
                        break;
                    default:
                        return;
                }
            }
            else
            {
                switch (sortBy)
                {
                    case "Id":
                        sortedData = SampleData.OrderByDescending(x => x.Id).ToList();
                        break;
                    case "Name":
                        sortedData = SampleData.OrderByDescending(x => x.Name).ToList();
                        break;
                    default:
                        return;
                }
            }

            // Clear and repopulate the ObservableCollection
            SampleData.Clear();
            foreach (var item in sortedData)
            {
                SampleData.Add(item);
            }
        }
    }
}