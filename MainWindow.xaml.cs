using CommunityToolkit.WinUI.UI.Controls;
using DataGridColumnSort;
using Microsoft.UI.Xaml;
using System.Collections.Generic;
using System.Collections.ObjectModel;


namespace DataGridColumnSort
{
    public sealed partial class MainWindow : Window
    {
        public ObservableCollection<SampleItem> SampleItems { get; set; }

        public MainWindow()
        {
            this.InitializeComponent();

            SampleItems = new ObservableCollection<SampleItem>
            {
                new SampleItem { Number = 1, Description = "Alpha" },
                new SampleItem { Number = 2, Description = "Bravo" },
                new SampleItem { Number = 3, Description = "Charlie" }
            };

            MyDataGrid.ItemsSource = SampleItems;
        }
    }
}