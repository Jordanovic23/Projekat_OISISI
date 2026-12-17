using System.Windows;
using Core.DAO;
using Core.Services;
using GUI.Controller;

namespace GUI
{
    public partial class App : Application
    {
        // Kontroleri koje koriste prozori. Prave se jednom, pri pokretanju.
        public AutorController AutorController { get; private set; } = null!;
        public KnjigaController KnjigaController { get; private set; } = null!;
        public PosetilacController PosetilacController { get; private set; } = null!;
        public IzdavacController IzdavacController { get; private set; } = null!;

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            try
            {
                NapraviKontrolere();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Greška pri učitavanju podataka:\n" + ex.Message,
                    "Greška", MessageBoxButton.OK, MessageBoxImage.Error);
                Shutdown();
                return;
            }

            MainWindow glavniProzor = new MainWindow();
            MainWindow = glavniProzor;
            glavniProzor.Show();
        }

        // Isto kao u konzolnoj aplikaciji: svaki DAO se pravi SAMO JEDNOM i deli izmedju servisa,
        // da bi svi radili nad istim podacima u memoriji.
        private void NapraviKontrolere()
        {
            var adresaDao = new AdresaDAO();
            var autorDao = new AutorDAO();
            var knjigaDao = new KnjigaDAO();
            var izdavacDao = new IzdavacDAO();
            var posetilacDao = new PosetilacDAO();
            var autorKnjigaDao = new AutorKnjigaDAO();
            var kupovinaDao = new KupovinaDAO();
            var listaZeljaDao = new ListaZeljaDAO();

            var autorService = new AutorService(autorDao, adresaDao, autorKnjigaDao, izdavacDao, knjigaDao);
            var knjigaService = new KnjigaService(knjigaDao, autorDao, izdavacDao, autorKnjigaDao, kupovinaDao, listaZeljaDao);
            var posetilacService = new PosetilacService(posetilacDao, adresaDao, kupovinaDao, listaZeljaDao, knjigaDao);
            var izdavacService = new IzdavacService(izdavacDao, knjigaDao, autorDao, autorKnjigaDao);

            AutorController = new AutorController(autorService);
            KnjigaController = new KnjigaController(knjigaService);
            PosetilacController = new PosetilacController(posetilacService);
            IzdavacController = new IzdavacController(izdavacService);
        }
    }
}