using Infragistics.Windows.DataPresenter;
using System;
using System.Windows;
using XamDataGrid_ActualPosition_CS.ViewModel;

namespace XamDataGrid_ActualPosition_CS
{
    /// <summary>
    /// MainWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            MainViewModel vm = new MainViewModel();
            this.DataContext = vm;
        }

        private void button_Click(object sender, RoutedEventArgs e)
        {
            FieldCollection fields = xamDataGrid1.FieldLayouts[0].Fields;
            for (int index = 0; index < fields.Count; index++)
            {
                Console.WriteLine("列名:{0}  インデックス:{1}", fields[index].Name, fields[index].ActualPosition.Column);
            }
            Console.WriteLine(" --- ");
        }
    }
}
