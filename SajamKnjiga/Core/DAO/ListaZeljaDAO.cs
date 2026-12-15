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