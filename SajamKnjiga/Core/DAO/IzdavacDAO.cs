using System;
using System.Collections.Generic;
using System.Text;
using Core.Model;
using Core.Observer;
using Core.Storage;

namespace Core.DAO
{
    public class IzdavacDAO
    {
        private readonly List<Izdavac> _izdavaci;
        private readonly Storage<Izdavac> _storage;

        // Posmatrači se obaveštavaju posle svake izmene podataka
        public Subject Subject { get; } = new Subject();

        public IzdavacDAO()
        {
            _storage = new Storage<Izdavac>("izdavaci.csv");
            _izdavaci = _storage.Load();
        }

        private int GenerateId()
        {
            if (_izdavaci.Count == 0)
                return 1;
            else
                return _izdavaci.Max(i => i.Id) + 1;
        }

        public List<Izdavac> GetAll()
        {
            return new List<Izdavac>(_izdavaci);
        }

        public Izdavac? GetById(int id)
        {
            return _izdavaci.FirstOrDefault(i => i.Id == id);
        }

        public Izdavac? GetBySifra(string sifra)
        {
            return _izdavaci.FirstOrDefault(i => i.Sifra == sifra);
        }

        public Izdavac? Add(Izdavac izdavac)
        {
            bool postoji = _izdavaci.Any(i => i.Sifra == izdavac.Sifra);
            if (postoji)
            {