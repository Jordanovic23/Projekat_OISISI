using System.Collections.Generic;
using System.Linq;
using Core.Model;
using Core.Observer;
using Core.Storage;


namespace Core.DAO
{
    public class ListaZeljaDAO
    {
        private readonly Storage<ListaZelja> _storage;
        private readonly List<ListaZelja> _listaZelja;

        // Posmatrači se obaveštavaju posle svake izmene podataka
        public Subject Subject { get; } = new Subject();

        public ListaZeljaDAO()
        {
            _storage = new Storage<ListaZelja>("lista_zelja.csv");
            _listaZelja = _storage.Load();
        }

        public List<ListaZelja> GetAll()
        {
            return new List<ListaZelja>(_listaZelja);
        }

        public ListaZelja? GetById(int id)
        {
            return _listaZelja.FirstOrDefault(l => l.Id == id);
        }

        public List<ListaZelja> GetByPosetilacId(int posetilacId)
        {
            return _listaZelja
                .Where(l => l.PosetilacId == posetilacId)
                .ToList();
        }

        public List<ListaZelja> GetByKnjigaId(int knjigaId)
        {
            return _listaZelja
                .Where(l => l.KnjigaId == knjigaId)
                .ToList();
        }

        public ListaZelja? Remove(int id)
        {
            ListaZelja? lista_zelja = GetById(id);
            if (lista_zelja == null)
            {
                return null;
            }
            _listaZelja.Remove(lista_zelja);
            _storage.Save(_listaZelja);
            Subject.NotifyObservers();
            return lista_zelja;
        }

        public ListaZelja? Add(ListaZelja novaListaZelja)
        {
            bool postoji = _listaZelja.Any(l => l.PosetilacId == novaListaZelja.PosetilacId && l.KnjigaId == novaListaZelja.KnjigaId);
            if (postoji)
            {
                return null;
            }
            novaListaZelja.Id = GenerateId();
            _listaZelja.Add(novaListaZelja);
            _storage.Save(_listaZelja);
            Subject.NotifyObservers();
            return novaListaZelja;
        }

        public ListaZelja? Remove(int posetilacId, int knjigaId)
        {
            var listaZelja = _listaZelja.FirstOrDefault(l => l.PosetilacId == posetilacId && l.KnjigaId == knjigaId);
            if (listaZelja == null)
            {
                return null;
            }
            _listaZelja.Remove(listaZelja);
            _storage.Save(_listaZelja);
            Subject.NotifyObservers();
            return listaZelja;
        }

        public int RemoveByPosetilacId(int posetilacId)
        {
            int obrisano = _listaZelja.RemoveAll(l => l.PosetilacId == posetilacId);
            if (obrisano > 0)
            {
                _storage.Save(_listaZelja);
                Subject.NotifyObservers();
            }
            return obrisano;
        }

        public int RemoveByKnjigaId(int knjigaId)
        {
            int obrisano = _listaZelja.RemoveAll(l => l.KnjigaId == knjigaId);
            if (obrisano > 0)
            {
                _storage.Save(_listaZelja);
                Subject.NotifyObservers();
            }
            return obrisano;
        }

        private int GenerateId()
        {
            if (_listaZelja.Count == 0)
                return 1;
            else
                return _listaZelja.Max(l => l.Id) + 1;
        }



    }
}