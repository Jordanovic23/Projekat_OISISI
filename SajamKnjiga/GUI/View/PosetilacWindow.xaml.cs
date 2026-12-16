using System.Windows;
using Core.Model;
using GUI.Controller;
using GUI.DTO;

namespace GUI.View
{
    // Dijalog za dodavanje (8.10) i izmenu (8.11) posetioca, isto kao AutorWindow,
    // po uzoru na AddVehicle sa vezbi (Termin 8 - ValidationExample)
    public partial class PosetilacWindow : Window
    {
        private readonly PosetilacController _posetilacController;

        // true = izmena postojeceg posetioca, false = dodavanje novog
        private readonly bool _izmena;

        // Forma je vezana za ovaj DTO ({Binding Posetilac.Ime} ...)
        public PosetilacDTO Posetilac { get; }

        // Vrednosti za ComboBox statusa
        public StatusPosetioca[] Statusi { get; } = Enum.GetValues<StatusPosetioca>();

        // Dodavanje: prazna forma
        public PosetilacWindow(PosetilacController posetilacController) : this(posetilacController, null)
        {
        }

        // Izmena: forma popunjena podacima postojeceg posetioca
        public PosetilacWindow(PosetilacController posetilacController, PosetilacDTO? postojeciPosetilac)
        {
            InitializeComponent();
            _posetilacController = posetilacController;
            _izmena = postojeciPosetilac != null;
            Posetilac = postojeciPosetilac ?? new PosetilacDTO();
            Title = _izmena ? "Izmena posetioca" : "Dodavanje posetioca";
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Posetilac.IsValid) return;

            try
            {
                if (_izmena)
                    _posetilacController.Update(Posetilac.ToPosetilac(), Posetilac.ToAdresa());
                else
                    _posetilacController.Add(Posetilac.ToPosetilac(), Posetilac.ToAdresa());

                // Postavljanje DialogResult zatvara modalni dijalog
                DialogResult = true;
            }
            catch (InvalidOperationException ex)
            {
                // Npr. broj clanske karte vec koristi drugi posetilac (provera u PosetilacService)
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}