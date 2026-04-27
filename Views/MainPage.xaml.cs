using System;
using System.IO;

namespace StudentRandomizer.Views
{
    public partial class MainPage : ContentPage
    {
        string folder = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

        public MainPage()
        {
            InitializeComponent();
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClassNameEntry.Text)) return;

            try
            {
                string sciezka = Path.Combine(folder, ClassNameEntry.Text + ".txt");

                File.WriteAllText(sciezka, StudentsEditor.Text);

                await DisplayAlert("Sukces", "Zapisano w Dokumentach jako " + ClassNameEntry.Text + ".txt", "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert("Błąd", ex.Message, "OK");
            }
        }

        private void OnLoadClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(ClassNameEntry.Text)) return;

            string sciezka = Path.Combine(folder, ClassNameEntry.Text + ".txt");

            if (File.Exists(sciezka))
            {
                StudentsEditor.Text = File.ReadAllText(sciezka);
            }
            else
            {
                DisplayAlert("Błąd", "Nie znaleziono takiego pliku w Dokumentach", "OK");
            }
        }

        private void OnDrawClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(StudentsEditor.Text)) return;

            string[] osoby = StudentsEditor.Text.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);

            if (osoby.Length > 0)
            {
                Random r = new Random();
                int numer = r.Next(osoby.Length);

                ResultLabel.Text = osoby[numer].Trim();
            }
        }
    }
}