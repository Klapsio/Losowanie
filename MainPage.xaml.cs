using System.Collections.ObjectModel;
using System.ComponentModel.Design;

namespace drawingSystem
{
    public partial class MainPage : ContentPage
    {
        public ObservableCollection<string> StudentsList { get; set; } = new ObservableCollection<string> ();

        public MainPage()
        {
            InitializeComponent();
            StudentListView.ItemsSource = StudentsList;
        }

        string FolderPath = FileSystem.AppDataDirectory;

        private void onLoadClicked(object sender, EventArgs e)
        {
            string classSymbol = ClassEntry.Text;
            string path = Path.Combine(FolderPath, $"{classSymbol}.txt");
            if (File.Exists(path)) {
                var loaded = File.ReadAllLines(path);
                StudentsList.Clear();
                foreach (var student in loaded)
                    StudentsList.Add(student);
                }else
                {
                    DisplayAlert("Błąd", "Błąd", "OK");
                }
            }
            private void onAddClicked(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(StudentEntry.Text))
            {
                StudentsList.Add(StudentEntry.Text);
                StudentEntry.Text = string.Empty;
            }
        }

        private void OnDrawClicked(object sender, EventArgs e)
        {
            if(StudentsList.Count > 0)
            {
                Random random = new Random();
                int index = random.Next(StudentsList.Count);
                resultLabel.Text = StudentsList[index]; 
            }    
        }

        private void onSaveClicked(object sender, EventArgs e)
        {
            string classSymbol = ClassEntry.Text;
            if (string.IsNullOrWhiteSpace(classSymbol)) return;

            string path = Path.Combine(FolderPath, $"{classSymbol}.txt");
            File.WriteAllLines(path, StudentsList);
            DisplayAlert("Ścieżka", FileSystem.AppDataDirectory, "OK");
            DisplayAlert("Sukces", "Lista zapisana pomyślnie!", "OK");
        }

        private void OnClassSymbolTextChanged(object sender, EventArgs e)
        {
            StudentsList.Clear();
        }

        private async void OnStudentTapped(object sender, ItemTappedEventArgs e)
        {
            if (e.Item is string student)
            {
                string newName = await DisplayPromptAsync("Edycja", "Nowe imię i nazwisko:", initialValue: student);

                if (!string.IsNullOrWhiteSpace(newName))
                {
                    int index = StudentsList.IndexOf(student);
                    StudentsList[index] = newName;
                }
            }
        }

    }

}
