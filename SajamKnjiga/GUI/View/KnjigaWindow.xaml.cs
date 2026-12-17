using System.Windows;
using Core.Model;
using GUI.Controller;
using GUI.DTO;

namespace GUI.View
{
    // Dijalog za dodavanje (8.10) i izmenu (8.11) knjige, isto kao AutorWindow i PosetilacWindow,
    // po uzoru na AddVehicle sa vezbi (Termin 8 - ValidationExample)
    public partial class KnjigaWindow : Window
    {
        private readonly KnjigaController _knjigaController;

        // true = izmena postojece knjige, false = dodavanje nove
        private readonly bool _izmena;

        // Forma je vezana za ovaj DTO ({Binding Knjiga.Naziv} ...)
        public KnjigaDTO Knjiga { get; }

        // Izdavaci za ComboBox
        public List<Izdavac> Izdavaci { get; }

        // Dodavanje: prazna forma
        public KnjigaWindow(KnjigaController knjigaController, IzdavacController izdavacController)
            : this(knjigaController, izdavacController, null)
        {
        }

        // Izmena: forma popunjena podacima postojece knjige
        public KnjigaWindow(KnjigaController knjigaController, IzdavacController izdavacController, KnjigaDTO? postojecaKnjiga)
        {
            InitializeComponent();
            _knjigaController = knjigaController;
            _izmena = postojecaKnjiga != null;
            Knjiga = postojecaKnjiga ?? new KnjigaDTO();
            Izdavaci = izdavacController.GetAll();
            Title = _izmena ? "Izmena knjige" : "Dodavanje knjige";
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Knjiga.IsValid) return;

            try
            {
                if (_izmena)
                    _knjigaController.Update(Knjiga.ToKnjiga());
                else
                    _knjigaController.Add(Knjiga.ToKnjiga());

                // Postavljanje DialogResult zatvara modalni dijalog
                DialogResult = true;
            }
            catch (InvalidOperationException ex)
            {
                // Npr. ISBN vec koristi druga knjiga (provera u KnjigaService)
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}