using System.Collections.Generic;
using System.Linq;
using Core.Model;
using Core.Observer;
using Core.Storage;

namespace Core.DAO
{
    public class KnjigaDAO
    {
        private readonly Storage<Knjiga> _storage;
        private readonly List<Knjiga> _knjige;

        // Posmatrači se obaveštavaju posle svake izmene podataka
        public Subject Subject { get; } = new Subject();

        public KnjigaDAO()
        {
            _storage = new Storage<Knjiga>("knjige.csv");
            _knjige = _storage.Load();
        }
        public List<Knjiga> GetAll()
        {
            return new