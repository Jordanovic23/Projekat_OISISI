using System.Windows;
using GUI.Controller;
using GUI.DTO;

namespace GUI.View
{
    // Dijalog za dodavanje (8.10) i izmenu (8.11) autora,
    // po uzoru na AddVehicle sa vezbi (Termin 8 - ValidationExample)
    public partial class AutorWindow : Window
    {
        private readonly AutorController _autorController;

        // true = izmena postojeceg autora, false = dodavanje novog
        private readonly bool _izmena;

        // Forma je vezana za ovaj DTO ({Binding Autor.Ime} ...)
        public AutorDTO Autor { get; }

        // Dodavanje: prazna forma
        public AutorWindow(AutorController autorController) : this(autorController, null)
        {
        }

        // Izmena: forma popunjena podacima postojeceg autora
        public AutorWindow(AutorController autorController, AutorDTO? postojeciAutor)
        {
            InitializeComponent();
            _autorController = autorController;
            _izmena = postojeciAutor != null;
            Autor = postojeciAutor ?? new AutorDTO();
            Title = _izmena ? "Izmena autora" : "Dodavanje autora";
            DataContext = this;
        }

        private void Potvrdi_Click(object sender, RoutedEventArgs e)
        {
            if (!Autor.IsValid) return;

            try
            {
                if (_izmena)
                    _autorController.Update(Autor.ToAutor(), Autor.ToAdresa());
                else
                    _autorController.Add(Autor.ToAutor(), Autor.ToAdresa());

                // Postavljanje DialogResult zatvara modalni dijalog
                DialogResult = true;
            }
            catch (InvalidOperationException ex)
            {
                // Npr. broj licne karte vec koristi drugi autor (provera u AutorService)
                MessageBox.Show(this, ex.Message, "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}