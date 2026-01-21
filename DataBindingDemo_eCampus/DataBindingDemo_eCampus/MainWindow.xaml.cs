using System.Windows;

namespace DataBindingDemo_eCampus
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Delete_Click(object sender, RoutedEventArgs e)
        {
            // EXACTLY how his works: remove selected item from the collection
            if (charactersListView.SelectedItem != null)
            {
                var people = (People)DataContext;
                people.Remove((Person)charactersListView.SelectedItem);
            }
            else
            {
                MessageBox.Show("Select a character to delete.");
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e)
        {
            // His lab does NOT open a form — it proves the function fires
            if (charactersListView.SelectedItem != null)
            {
                Person p = (Person)charactersListView.SelectedItem;

                MessageBox.Show(
                    $"Editing:\n\n{p.FirstName} {p.LastName}",
                    "Edit Clicked");
            }
            else
            {
                MessageBox.Show("Select a character to edit.");
            }
        }
    }
}
