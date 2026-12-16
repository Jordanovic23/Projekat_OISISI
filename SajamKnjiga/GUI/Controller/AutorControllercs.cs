using Core.Model;
using Core.Observer;
using Core.Services;

namespace GUI.Controller
{
    // Kontroler (MVC) izmedju prozora i Core sloja, po uzoru na vezbe (Termin 7 - MVCExample).
    // Prozori ne koriste servise ni DAO direktno, vec samo kontroler.
    public class AutorController
    {
        private readonly AutorService _autorService;

        public AutorController(AutorService autorService)
        {
            _autorService = autorService;
        }

        public List<Autor> GetAll() => _autorService.GetAll();

        public Autor? GetById(int id) => _autorService.GetById(id);

        public Adresa? GetAdresa(Autor autor) => _autorService.GetAdresa(autor);

        public Autor Add(Autor autor, Adresa adresa) => _autorService.Add(autor, adresa);

        public Autor Update(Autor autor, Adresa adresa) => _autorService.Update(autor, adresa);

        public Autor Remove(int id) => _autorService.Remove(id);

        public void Subscribe(IObserver observer) => _autorService.Subscribe(observer);
    }
}