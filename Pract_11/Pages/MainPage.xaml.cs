using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Win32;
using System.Collections.ObjectModel;
using Pract_11.Models;

namespace Pract_11.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public ObservableCollection<FileClass> list { get; set; } = new();

        public FileReader allText { get; set; } = new();//как заставить меняться в форме
        public FileClass? SelectedS { get; set; } = new();

        DocumentFacade df { get; set; } = new();

        string curF = "";

        public MainPage()
        {
            InitializeComponent();

            Combox.SelectedIndex = 0;

            DataContext = this;
        }

        private void Choose_Mag(object sender, RoutedEventArgs e)
        {
            curF = df.GetFolder();
            list .Clear();
            var l = df.GetList(curF);

            foreach (var item in l)
            {
                list.Add(item);
            }
        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (SelectedS == null)
                return;

            string role = "";

            if (Combox.SelectedIndex == 0)
                role = "«Гость»";
            else
                role = "«Редактор»";

            allText.Textes = df.ReadDoc(SelectedS,role);

            if (allText.Textes == "")
            {
                SelectedS = null;

                listes.SelectedItem = null;
            }
        }
    }
}
