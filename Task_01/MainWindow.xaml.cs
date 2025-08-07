using System.Collections.ObjectModel;
using System.Windows;

namespace Task_01
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>   

    public partial class MainWindow : Window
    {
        public ObservableCollection<Problem> problems {get;} = new ObservableCollection<Problem>();
        public MainWindow()
        {
            InitializeComponent();
            DataContext=this;
            problems.Add(new Problem()
            {
                ProblemName = "Задача 1",
                Description = "Выполнить домашнее задание",
                Priority = 2,
                ProblemType = ProblemTypes.Work
            });
            problems.Add(new Problem()
            {
                ProblemName = "Задача 2",
                Description = "Полить цветы",
                Priority = 3,
                ProblemType = ProblemTypes.Home
            });
            problems.Add(new Problem()
            {
                ProblemName = "Задача 3",
                Description = "Приготовить ужин",
                Priority = 1,
                ProblemType = ProblemTypes.Home
            });
            // lstBox.ItemsSource = problems;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
             problems.Add(new Problem()
            {
                ProblemName = "Задача 4",
                Description = "Сделать отчет",
                Priority = 1,
                ProblemType = ProblemTypes.Work
            });
        }
    }
}