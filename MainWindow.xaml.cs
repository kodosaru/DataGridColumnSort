using Microsoft.UI.Xaml;
using System.Collections.ObjectModel;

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
    }

    public class DataItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
    }
}