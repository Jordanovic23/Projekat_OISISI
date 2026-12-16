using System.Collections.ObjectModel;
using System.Windows;
using Core.Model;
using Core.Observer;
using GUI.Controller;
using GUI.DTO;
using GUI.View;

namespace GUI
{
    // Glavni prozor je posmatrac (Observer): kad se autori ili knjige promene,
    // DAO pozove Update() i tabele se osveze.
    public partial class MainWindow : Window, IObserver
    {
        // Spec 8.5: prozor inicijalno zauzima 3/4 sirine i visine ekrana
        private const double UDEO_EKRANA = 0.75;

        private readonly AutorController _autorController;
        private readonly KnjigaController _knjigaController;
        private readonly PosetilacController _posetilacController;

        // Kolekcije koje su vezane za tabele (ItemsSource u XAML-u)
        public ObservableCollection<AutorDTO> Autori { get; } = new ObservableCollection<AutorDTO>();
        public ObservableCollection<KnjigaDTO> Knjige { get; } = new ObservableCollection<KnjigaDTO>();
        public ObservableCollection<PosetilacDTO> Posetioci { get; } = new ObservableCollection<PosetilacDTO>();
        // Označeni red u tabeli (SelectedItem u XAML-u), treba za izmenu i brisanje
        public AutorDTO? SelectedAutor { get; set; }
        public KnjigaDTO? SelectedKnjiga { get; set; }
        public PosetilacDTO? SelectedPosetilac { get; set; }

        public MainWindow()
        {
            InitializeComponent();

            Width = SystemParameters.PrimaryScreenWidth * UDEO_EKRANA;
            Height = SystemParameters.PrimaryScreenHeight * UDEO_EKRANA;
            // Centriranje je podešeno u XAML-u: WindowStartupLocation="CenterScreen"

            App app = (App)Application.Current;
            _autorController = app.AutorController;
            _knjigaController = app.KnjigaController;
            _posetilacController = app.PosetilacController;

            // Prijava na promene: prozor -> kontroler -> servis -> DAO.Subject
            _autorController.Subscribe(this);
            _knjigaController.Subscribe(this);
            _posetilacController.Subscribe(this);

            // Binding-zi u XAML-u ({Binding Autori} ...) traže podatke u ovom objektu
            DataContext = this;

            Update();
        }

        // Poziva ga Subject iz DAO-a posle svake izmene podataka
        public void Update()
        {
            OsveziAutore();
            OsveziKnjige();
            OsveziPosetioce();
        }

        private void OsveziAutore()
        {
            Autori.Clear();
            foreach (Autor autor in _autorController.GetAll())
            {
                Autori.Add(new AutorDTO(autor, _autorController.GetAdresa(autor)));
            }
        }

        private void OsveziKnjige()
        {
            Knjige.Clear();
            foreach (Knjiga knjiga in _knjigaController.GetAll())
            {
                Knjige.Add(new KnjigaDTO(knjiga));
            }
        }

        private void OsveziPosetioce()
        {
            Posetioci.Clear();
            foreach (Posetilac posetilac in _posetilacController.GetAll())
            {
                Posetioci.Add(new PosetilacDTO(posetilac, _posetilacController.GetAdresa(posetilac)));
            }
        }

        // ===== Toolbar (8.7) =====
        // Iste metode koristi i meni (Student 1): File > New, Edit > Edit, Edit > Delete

        private void Dodaj_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedItem == TabAutori)
                DodajAutora();
            else if (GlavniTabovi.SelectedItem == TabKnjige)
                DodajKnjigu();
            else
                DodajPosetioca();
        }

        private void Izmeni_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedItem == TabAutori)
                IzmeniAutora();
            else if (GlavniTabovi.SelectedItem == TabKnjige)
                IzmeniKnjigu();
            else
                IzmeniPosetioca();
        }

        private void Obrisi_Click(object sender, RoutedEventArgs e)
        {
            if (GlavniTabovi.SelectedItem == TabAutori)
                ObrisiAutora();
            else if (GlavniTabovi.SelectedItem == TabKnjige)
                ObrisiKnjigu();
            else
                ObrisiPosetioca();
        }

        // Pretraga je tacka 8.19 (posle KT2); polje i dugme postoje jer ih trazi 8.7
        private void Pretraga_Click(object sender, RoutedEventArgs e)
        {
            NijeImplementirano();
        }

        // ----- Autori i knjige (Student 2) -----
        private void DodajAutora()
        {
            AutorWindow dijalog = new AutorWindow(_autorController) { Owner = this };
            dijalog.ShowDialog();
            // Tabelu ne osvezavamo rucno: AutorDAO javlja promenu i poziva Update() (Observer)
        }
        // 8.11: izmena oznacenog autora, dijalog centriran u odnosu na glavni prozor
        private void IzmeniAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(this, "Označite autora u tabeli koga želite da izmenite.", "Izmena autora",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Forma dobija NOVI DTO napravljen iz podataka u Core-u, a ne red iz tabele.
            // Tako se tabela ne menja dok korisnik kuca, nego tek kad potvrdi
            // (a ako klikne Odustani, ostaje kako je bila).
            Autor? autor = _autorController.GetById(SelectedAutor.Id);
            if (autor == null) return;
            AutorDTO zaIzmenu = new AutorDTO(autor, _autorController.GetAdresa(autor));

            AutorWindow dijalog = new AutorWindow(_autorController, zaIzmenu) { Owner = this };
            dijalog.ShowDialog();
            // Tabelu ne osvezavamo rucno: AutorDAO javlja promenu i poziva Update() (Observer)
        }
        private void ObrisiAutora() => NijeImplementirano();  // korak 7
        private void ObrisiKnjigu() => NijeImplementirano();  // korak 7

        // ----- Posetioci i knjige (Student 1) -----
        private void DodajPosetioca() => NijeImplementirano();
        private void IzmeniPosetioca() => NijeImplementirano();
        private void ObrisiPosetioca() => NijeImplementirano();
        private void DodajKnjigu() => NijeImplementirano();
        private void IzmeniKnjigu() => NijeImplementirano();

        private void NijeImplementirano()
        {
            MessageBox.Show("Ova funkcionalnost još nije implementirana.", "Obaveštenje",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}