using System;
using System.Collections.Generic;
using System.Text;
using Core.Model;
using Core.Observer;
using Core.Services;

namespace GUI.Controller
{
    public class IzdavacController
    {
        private readonly IzdavacService _izdavacService;

        public IzdavacController(IzdavacService izdavacService)
        {
            _izdavacService = izdavacService;
        }

        public List<Izdavac> GetAll () => _izdavacService.GetAll();

        public Izdavac? GetById(int id) => _izdavacService.GetById(id);

        public void Subscribe(IObserver observer) => _izdavacService.Subscribe(observer);
    }
}
