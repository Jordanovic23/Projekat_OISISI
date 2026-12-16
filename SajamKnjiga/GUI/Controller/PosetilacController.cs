using Core.Model;
using Core.Observer;
using Core.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace GUI.Controller
{
    public class PosetilacController
    {
        private readonly PosetilacService _posetilacService;

        public PosetilacController(PosetilacService posetilacService)
        {
            _posetilacService = posetilacService;
        }

        public List<Posetilac> GetAll() => _posetilacService.GetAll();

        public Posetilac? GetById(int id) => _posetilacService.GetById(id);

        public Adresa? GetAdresa(Posetilac posetilac) => _posetilacService.GetAdresa(posetilac);

        public Posetilac Add(Posetilac posetilac, Adresa adresa) => _posetilacService.Add(posetilac, adresa);

        public Posetilac Update(Posetilac posetilac, Adresa adresa) => _posetilacService.Update(posetilac, adresa);

        public Posetilac Remove(int id) => _posetilacService.Remove(id);

        public void Subscribe(IObserver observer) => _posetilacService.Subscribe(observer);
    }
}
