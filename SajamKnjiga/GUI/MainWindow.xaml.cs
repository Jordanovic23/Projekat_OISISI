using System.Collections.ObjectModel;
using System.Windows;
using Core.Model;
using Core.Observer;
using GUI.Controller;
using GUI.DTO;
using GUI.View;
using System.Windows.Controls;
using System.Windows.Threading;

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
        private readonly IzdavacController _izdavacController;

        // Osvezava datum i vreme u status baru svake sekunde (8.8)
        private readonly DispatcherTimer _satTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };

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
            PodesiStatusnuTraku();

            Width = SystemParameters.PrimaryScreenWidth * UDEO_EKRANA;
            Height = SystemParameters.PrimaryScreenHeight * UDEO_EKRANA;
            // Centriranje je podešeno u XAML-u: WindowStartupLocation="CenterScreen"

            App app = (App)Application.Current;
            _autorController = app.AutorController;
            _knjigaController = app.KnjigaController;
            _posetilacController = app.PosetilacController;
            _izdavacController = app.IzdavacController;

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

        // ===== Status bar (8.8) =====

        private void PodesiStatusnuTraku()
        {
            // Naziv aplikacije se uzima iz naslova prozora, da postoji na jednom mestu
            NazivAplikacijeText.Text = Title;
            OsveziDatumIVreme();

            _satTimer.Tick += (s, e) => OsveziDatumIVreme();
            _satTimer.Start();

            // Naziv aktivnog taba se ne postavlja ovde, vec bindingom u MainWindow.xaml (vidi komentar uz AktivniTabText)

        }

        private void OsveziDatumIVreme()
        {
            DateTime sada = DateTime.Now;
            DatumVremeText.Text = $"{sada:dd.MM.yyyy}   {sada:HH:mm:ss}";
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

        private void Sacuvaj_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Svi posetioci su sacuvani.", "Save", 
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        // Pretraga je tacka 8.19 (posle KT2); polje i dugme postoje jer ih trazi 8.7
        private void Pretraga_Click(object sender, RoutedEventArgs e)
        {
            NijeImplementirano();
        }

        private void OtvoriPosetioce_Click(object sender, RoutedEventArgs e) => GlavniTabovi.SelectedItem = TabPosetioci;
        private void OtvoriKnjige_Click(object sender, RoutedEventArgs e) => GlavniTabovi.SelectedItem = TabKnjige;
        private void OtvoriAutore_Click(object sender, RoutedEventArgs e) => GlavniTabovi.SelectedItem = TabAutori;

        private void OtvoriIzdavace_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show(this, "Prikaz izdavaca jos nije implementiran.", "Izdavaci",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Zatvori_Click(object sender, RoutedEventArgs e) => Close();
        private void About_Click(object sender, RoutedEventArgs e) 
        {
            string tekst =
                "Sajam Knjiga, verzija 1.0\n\n" +
                "Aplikacija za evidentiranje posetilaca, autora, knjiga i izdavaca na sajmu knjiga.\n\n" +
                "Bogdan Rakic: student 3. godine fakulteta tehnickih nauka\n" +
                "Aleksa Antic: student 3. godine fakulteta tehnickih nauka";
            MessageBox.Show(this, tekst, "About", MessageBoxButton.OK, MessageBoxImage.Information);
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

        // ----- Posetioci i knjige (Student 1) -----
        private void DodajPosetioca() 
        {
            var dijalog = new PosetilacWindow(_posetilacController) { Owner = this };
            dijalog.ShowDialog();
        }
        

        // 8.11: izmena oznacenog posetioca, dijalog centriran u odnosu na glavni prozor
        private void IzmeniPosetioca()
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(this, "Označite posetioca u tabeli koga želite da izmenite.", "Izmena posetioca",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Forma dobija NOVI DTO napravljen iz podataka u Core-u, a ne red iz tabele.
            // Tako se tabela ne menja dok korisnik kuca, nego tek kad potvrdi
            // (a ako klikne Odustani, ostaje kako je bila).
            Posetilac? posetilac = _posetilacController.GetById(SelectedPosetilac.Id);
            if (posetilac == null) return;
            PosetilacDTO zaIzmenu = new PosetilacDTO(posetilac, _posetilacController.GetAdresa(posetilac));

            PosetilacWindow dijalog = new PosetilacWindow(_posetilacController, zaIzmenu) { Owner = this };
            dijalog.ShowDialog();
            // Tabelu ne osvezavamo rucno: PosetilacDAO javlja promenu i poziva Update() (Observer)
        }

        // Zajednicki dijalog za potvrdu brisanja (8.12, slika 7). Podrazumevano dugme je "Ne",
        // da Enter slucajno ne obrise entitet.
        private bool PotvrdiBrisanje(string pitanje, string naslov)
        {
            return MessageBox.Show(this, pitanje, naslov, MessageBoxButton.YesNo,
                MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;
        }

        // 8.12: brisanje oznacenog autora uz potvrdu
        private void ObrisiAutora()
        {
            if (SelectedAutor == null)
            {
                MessageBox.Show(this, "Označite autora u tabeli koga želite da obrišete.", "Brisanje autora",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!PotvrdiBrisanje($"Da li ste sigurni da želite da obrišete autora {SelectedAutor.Ime} {SelectedAutor.Prezime}?\n" +
                                 "Njegove knjige ostaju u sistemu, a ako je šef nekog izdavača, izdavač ostaje bez šefa.",
                                 "Brisanje autora"))
                return;

            try
            {
                _autorController.Remove(SelectedAutor.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        // 8.12: brisanje oznacene knjige uz potvrdu
        private void ObrisiKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show(this, "Označite knjigu u tabeli koju želite da obrišete.", "Brisanje knjige",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!PotvrdiBrisanje($"Da li ste sigurni da želite da obrišete knjigu \"{SelectedKnjiga.Naziv}\"?\n" +
                                 "Biće obrisane i njene kupovine i stavke na listama želja.", "Brisanje knjige"))
                return;

            try
            {
                _knjigaController.Remove(SelectedKnjiga.Id);
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private void ObrisiPosetioca()
        {
            if (SelectedPosetilac == null)
            {
                MessageBox.Show(this, "Označite posetioca u tabeli koga želite da obrišete.", "Brisanje posetioca",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!PotvrdiBrisanje($"Da li ste sigurni da želite da obrišete posetioca {SelectedPosetilac.Ime} {SelectedPosetilac.Prezime}?\n" +
                                 "Biće obrisane i njegove kupovine i lista želja.", "Brisanje posetioca"))
                return;

            try
            {
                _posetilacController.Remove(SelectedPosetilac.Id);
                // Tabelu ne osvezavamo rucno: PosetilacDAO javlja promenu i poziva Update() (Observer)
            }
            catch (InvalidOperationException ex)
            {
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DodajKnjigu()
        {
            KnjigaWindow dijalog = new KnjigaWindow(_knjigaController, _izdavacController) { Owner = this };
            dijalog.ShowDialog();
            // Tabelu ne osvezavamo rucno: KnjigaDAO javlja promenu i poziva Update() (Observer)
        }
        private void IzmeniKnjigu()
        {
            if (SelectedKnjiga == null)
            {
                MessageBox.Show(this, "Oznacite knjigu u tabeli koju zelite da izmenite.", "Izmena knjige",
                    MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            // Forma dobija NOVI DTO napravljen iz podataka u Core-u, a ne red iz tabele
            // (isti razlog kao kod autora i posetilaca)
            Knjiga? knjiga = _knjigaController.GetById(SelectedKnjiga.Id);
            if (knjiga == null) return;
            KnjigaDTO zaIzmenu = new KnjigaDTO(knjiga);

            KnjigaWindow dijalog = new KnjigaWindow(_knjigaController, _izdavacController, zaIzmenu) { Owner = this };
            dijalog.ShowDialog();
        }

        private void NijeImplementirano()
        {
            MessageBox.Show("Ova funkcionalnost još nije implementirana.", "Obaveštenje",
                MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}