using Core.Model;
using Core.Observer;
using Core.Services;

namespace GUI.Controller
{
    // Kontroler (MVC) izmedju prozora i Core sloja, po uzoru na vezbe (Termin 7 - MVCExample).
    public class KnjigaController
    {
        private readonly KnjigaService _knjigaService;

        public KnjigaController(KnjigaService knjigaService)
        {
            _knjigaService = knjigaService;
        }

        public List<Knjiga> GetAll() => _knjigaService.GetAll();

        public Knjiga? GetById(int id) => _knjigaService.GetById(id);

        public Knjiga Add(Knjiga knjiga) => _knjigaService.Add(knjiga);

        public Knjiga Update(Knjiga knjiga) => _knjigaService.Update(knjiga);

        public Knjiga Remove(int id) => _knjigaService.Remove(id);

        public void Subscribe(IObserver observer) => _knjigaService.Subscribe(observer);
    }
}