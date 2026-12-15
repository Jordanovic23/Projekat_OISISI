namespace Core.Observer
{
    // Preuzeto sa vezbi (Termin 6 - Observer, CRUDExample)
    // DAO klase imaju svoj Subject i javljaju posmatračima (npr. glavnom prozoru)
    // svaki put kada se podaci promene, da bi se tabele osvežile.
    public class Subject
    {
        private readonly List<IObserver> _observers = new List<IObserver>();

        public void Subscribe(IObserver observer)
        {
            if (!_observers.Contains(observer))
                _observers.Add(observer);
        }

        public void Unsubscribe(IObserver observer)
        {
            _observers.Remove(observer);
        }

        public void NotifyObservers()
        {
            // Kopija liste, da posmatrač može da se odjavi tokom obaveštavanja
            foreach (IObserver observer in _observers.ToList())
                observer.Update();
        }
    }
}