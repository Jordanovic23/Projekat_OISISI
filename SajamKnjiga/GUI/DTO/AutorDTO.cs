using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace GUI.DTO
{
    // DTO za autora, po uzoru na VehicleDTO sa vezbi (Termin 5/7).
    // Spaja autora i njegovu adresu (veza 1-1) u jedan objekat koji koristi prozor.
    public class AutorDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _ime = "";
        public string Ime { get => _ime; set => Postavi(ref _ime, value); }

        private string _prezime = "";
        public string Prezime { get => _prezime; set => Postavi(ref _prezime, value); }

        // DateTime? jer DatePicker u formi radi sa DateTime, a ne sa DateOnly
        private DateTime? _datumRodjenja;
        public DateTime? DatumRodjenja { get => _datumRodjenja; set => Postavi(ref _datumRodjenja, value); }

        private string _telefon = "";
        public string Telefon { get => _telefon; set => Postavi(ref _telefon, value); }

        private string _email = "";
        public string Email { get => _email; set => Postavi(ref _email, value); }

        private string _brojLK = "";
        public string BrojLK { get => _brojLK; set => Postavi(ref _brojLK, value); }

        private int _godineIskustva;
        public int GodineIskustva { get => _godineIskustva; set => Postavi(ref _godineIskustva, value); }

        // Adresa autora
        private string _ulica = "";
        public string Ulica { get => _ulica; set => Postavi(ref _ulica, value); }

        private string _broj = "";
        public string Broj { get => _broj; set => Postavi(ref _broj, value); }

        private string _grad = "";
        public string Grad { get => _grad; set => Postavi(ref _grad, value); }

        private string _drzava = "";
        public string Drzava { get => _drzava; set => Postavi(ref _drzava, value); }

        public AutorDTO() { }

        public AutorDTO(Autor autor, Adresa? adresa)
        {
            Id = autor.Id;
            _ime = autor.Ime;
            _prezime = autor.Prezime;
            _datumRodjenja = autor.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            _telefon = autor.Telefon;
            _email = autor.Email;
            _brojLK = autor.BrojLK;
            _godineIskustva = autor.GodineIskustva;

            if (adresa != null)
            {
                _ulica = adresa.Ulica;
                _broj = adresa.Broj;
                _grad = adresa.Grad;
                _drzava = adresa.Drzava;
            }
        }

        // Pravi model za Core sloj (pri dodavanju i izmeni)
        public Autor ToAutor()
        {
            DateOnly datum = DatumRodjenja.HasValue ? DateOnly.FromDateTime(DatumRodjenja.Value) : default;
            return new Autor(Id, Ime.Trim(), Prezime.Trim(), datum, 0, Telefon.Trim(),
                             Email.Trim(), BrojLK.Trim(), GodineIskustva);
        }

        public Adresa ToAdresa()
        {
            return new Adresa(0, Ulica.Trim(), Broj.Trim(), Grad.Trim(), Drzava.Trim());
        }

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? naziv = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(naziv));
        }

        // Postavi novu vrednost i javi prozoru samo ako se vrednost stvarno promenila
        private void Postavi<T>(ref T polje, T vrednost, [CallerMemberName] string? naziv = null)
        {
            if (EqualityComparer<T>.Default.Equals(polje, vrednost)) return;
            polje = vrednost;
            OnPropertyChanged(naziv);
        }
    }
}