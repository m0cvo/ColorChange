using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace ColorChange
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        String day = DateTime.Now.DayOfWeek.ToString(); // Uncomment this line to use the current day of the week

        // Uncomment the line below and comment out the line above to test with a specific day
        //string day = "Sunday"; // Change this to test different days

        public MainWindow()
        {
            InitializeComponent();
        }

        public void ChangeColor(object sender, RoutedEventArgs e)
        {
            switch (day)
            {
                case "Monday":
                    backGround.Background = Brushes.Red;
                    break;
                case "Tuesday":
                    backGround.Background = Brushes.Orange;
                    break;
                case "Wednesday":
                    backGround.Background = Brushes.Yellow;
                    break;
                case "Thursday":
                    backGround.Background = Brushes.Green;
                    break;
                case "Friday":
                    backGround.Background = Brushes.Blue;
                    break;
                case "Saturday":
                    backGround.Background = Brushes.Indigo;
                    break;
                case "Sunday":
                    backGround.Background = Brushes.Violet;
                    break;
            }
        }

        private void backGround_Loaded(object sender, RoutedEventArgs e)
        {
            // Set the initial background color based on the current day
            ChangeColor(sender, e);
        }

        private void ExitBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}