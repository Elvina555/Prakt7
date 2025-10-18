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
using System.IO;

namespace prakt7
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Doctor CurrentDoctor { get; set; } = new Doctor();
        public Patient CurrentPatient { get; set; } = new Patient();

        public MainWindow()
        {
            InitializeComponent();
            DataContext = this;
            UpdateStatistics();
        }

        private void CreateDoctor(object sender, RoutedEventArgs e)
        {
            if (PasswordConfirm.Text != CurrentDoctor.Password)
            {
                MessageBox.Show("Пароли не совпадают!");
                return;
            }

            CurrentDoctor.Id = CurrentDoctor.GenerateDoctorId();
            CurrentDoctor.SaveToFile();
            MessageBox.Show($"Аккаунт создан! ID врача: {CurrentDoctor.Id}");
            UpdateStatistics();
        }

        private void ЕntranceDoctor(object sender, RoutedEventArgs e)
        {
            var loadedDoctor = CurrentDoctor.LoadFromFile(CurrentDoctor.Id);
            if (loadedDoctor != null)
            {
                if (loadedDoctor.Password == CurrentDoctor.Password)
                {
                    CurrentDoctor.LastName = loadedDoctor.LastName;
                    CurrentDoctor.FirstName = loadedDoctor.FirstName;
                    CurrentDoctor.MiddleName = loadedDoctor.MiddleName;
                    CurrentDoctor.Specialty = loadedDoctor.Specialty;
                    MessageBox.Show($"Успешный вход!");
                }
                else
                {
                    MessageBox.Show("Неверный пароль!");
                }
            }
            else
            {
                MessageBox.Show("Врач не найден!");
            }
        }

        private void PoiskPatient(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Введите ID пациента!");
                return;
            }

            var loadedPatient = CurrentPatient.LoadFromFile(CurrentPatient.Id);
            if (loadedPatient != null)
            {
                CurrentPatient.LastName = loadedPatient.LastName;
                CurrentPatient.FirstName = loadedPatient.FirstName;
                CurrentPatient.BirthDate = loadedPatient.BirthDate;
                CurrentPatient.LastAppointment = loadedPatient.LastAppointment;
                CurrentPatient.DoctorId = loadedPatient.DoctorId;
                CurrentPatient.Diagnosis = loadedPatient.Diagnosis;
                CurrentPatient.Recommendations = loadedPatient.Recommendations;
                MessageBox.Show($"Пациент найден: {CurrentPatient.FirstName} {CurrentPatient.LastName}");
            }
            else
            {
                MessageBox.Show("Пациент не найден!");
            }
        }

        private void SozdaniePatient(object sender, RoutedEventArgs e)
        {
            CurrentPatient.Id = CurrentPatient.GeneratePatientId();
            CurrentPatient.SaveToFile();
            MessageBox.Show($"Пациент создан! ID: {CurrentPatient.Id}");
            UpdateStatistics();
        }

        private void ObnovleniePatient(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }
            CurrentPatient.SaveToFile();
            MessageBox.Show("Данные обновлены!");
        }

        private void SaveAppointment(object sender, RoutedEventArgs e)
        {
            if (CurrentPatient.Id == 0)
            {
                MessageBox.Show("Сначала найдите пациента!");
                return;
            }

            if (CurrentDoctor.Id == 0)
            {
                MessageBox.Show("Сначала войдите как врач!");
                return;
            }

            CurrentPatient.DoctorId = CurrentDoctor.Id;
            CurrentPatient.LastAppointment = DateTime.Now;
            CurrentPatient.SaveToFile();
            MessageBox.Show("Прием сохранен!");
        }

        private void UpdateStatistics()
        {
   
                int doctorFiles = Directory.GetFiles(".", "IDD_*.json").Length;
                int patientFiles = Directory.GetFiles(".", "IDP_*.json").Length;
                SystemInfo.Text = $"Всего врачей: {doctorFiles}  Всего пациентов: {patientFiles}";
        }

        private void SbrosPatient(object sender, RoutedEventArgs e)
        {
            CurrentPatient.LastName = "";
            CurrentPatient.FirstName = "";
            CurrentPatient.BirthDate = DateTime.Now;
            CurrentPatient.LastAppointment = DateTime.Now;
            CurrentPatient.DoctorId = 0;
        }
    }
}
