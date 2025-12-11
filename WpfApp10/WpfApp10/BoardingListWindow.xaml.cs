using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;
using WpfApp10.Models;

namespace WpfApp10
{
    /// <summary>
    /// Interaction logic for BoardingListWindow.xaml
    /// </summary>
    public partial class BoardingListWindow : Window
    {
        public BoardingListWindow()
        {
            InitializeComponent();
        }

        public BoardingListWindow(Flight selectedFlight)
        {
            SelectedFlight = selectedFlight;
        }

        public Flight SelectedFlight { get; }
    }
}
