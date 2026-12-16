using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using Core.Model;

namespace GUI.DTO
{
    // DTO za autora, po uzoru na VehicleDTO sa vezbi (Termin 5/7/8).
    // Spaja autora i njegovu adresu (veza 1-1) u jedan objekat koji koristi prozor.
    // IDataErrorInfo: validacija polja forme, kao u ValidationExample sa vezbi 8.
    public class AutorDTO : INotifyPropertyChanged, IDataErrorInfo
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

        // String a ne int: tako i neispravan unos (npr. "abc") stigne do validacije
        private string _godineIskustva = "";
        public string GodineIskustva { get => _godineIskustva; set => Postavi(ref _godineIskustva, value); }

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
            _godineIskustva = autor.GodineIskustva.ToString();

            if (adresa != null)
            {
                _ulica = adresa.Ulica;
                _broj = adresa.Broj;
                _grad = adresa.Grad;
                _drzava = adresa.Drzava;
            }
        }

        // Pravi model za Core sloj (pri dodavanju i izmeni). Poziva se samo kad je IsValid == true.
        public Autor ToAutor()
        {
            DateOnly datum = DateOnly.FromDateTime(DatumRodjenja!.Value);
            return new Autor(Id, Ime.Trim(), Prezime.Trim(), datum, 0, Telefon.Trim(),
                             Email.Trim(), BrojLK.Trim(), int.Parse(GodineIskustva.Trim()));
        }

        public Adresa ToAdresa()
        {
            return new Adresa(0, Ulica.Trim(), Broj.Trim(), Grad.Trim(), Drzava.Trim());
        }

        // ===== Validacija (IDataErrorInfo, po uzoru na vezbe 8) =====

        private static readonly Regex _samoSlova = new Regex(@"^[\p{L}][\p{L} '\-]*$");
        private static readonly Regex _telefonRegex = new Regex(@"^\+?[0-9]{6,15}$");
        private static readonly Regex _emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
        private static readonly Regex _brojLKRegex = new Regex(@"^[0-9]{9}$");

        private static readonly string[] _validiranaPolja =
        {
            nameof(Ime), nameof(Prezime), nameof(DatumRodjenja), nameof(Telefon), nameof(Email),
            nameof(BrojLK), nameof(GodineIskustva), nameof(Ulica), nameof(Broj), nameof(Grad), nameof(Drzava)
        };

        // Greska za ceo objekat (ne koristimo, greske su po poljima)
        public string Error => string.Empty;

        // WPF poziva ovo za svako polje; prazan string = polje je ispravno
        public string this[string columnName]
        {
            get
            {
                switch (columnName)
                {
                    case nameof(Ime):
                        return ProveriTekst(Ime, "Ime", _samoSlova, "Ime sme da sadrži samo slova.");
                    case nameof(Prezime):
                        return ProveriTekst(Prezime, "Prezime", _samoSlova, "Prezime sme da sadrži samo slova.");
                    case nameof(DatumRodjenja):
                        if (DatumRodjenja == null) return "Datum rođenja je obavezan.";
                        if (DatumRodjenja.Value.Date > DateTime.Today) return "Datum ne sme biti u budućnosti.";
                        return string.Empty;
                    case nameof(Telefon):
                        return ProveriTekst(Telefon, "Telefon", _telefonRegex, "Telefon: 6-15 cifara, može početi sa +.");
                    case nameof(Email):
                        return ProveriTekst(Email, "E-mail", _emailRegex, "E-mail nije u ispravnom formatu.");
                    case nameof(BrojLK):
                        return ProveriTekst(BrojLK, "Broj lične karte", _brojLKRegex, "Broj lične karte ima tačno 9 cifara.");
                    case nameof(GodineIskustva):
                        if (string.IsNullOrWhiteSpace(GodineIskustva)) return "Godine iskustva su obavezne.";
                        if (!int.TryParse(GodineIskustva.Trim(), out int godine) || godine < 0 || godine > 80)
                            return "Unesite ceo broj od 0 do 80.";
                        return string.Empty;
                    case nameof(Ulica):
                        return ProveriTekst(Ulica, "Ulica", null, null);
                    case nameof(Broj):
                        return ProveriTekst(Broj, "Broj", null, null);
                    case nameof(Grad):
                        return ProveriTekst(Grad, "Grad", _samoSlova, "Grad sme da sadrži samo slova.");
                    case nameof(Drzava):
                        return ProveriTekst(Drzava, "Država", _samoSlova, "Država sme da sadrži samo slova.");
                }
                return string.Empty;
            }
        }

        // Zajednicka provera za tekstualna polja: obavezno, bez ';' (kvari CSV), opciono format
        private static string ProveriTekst(string vrednost, string naziv, Regex? format, string? porukaFormat)
        {
            if (string.IsNullOrWhiteSpace(vrednost)) return $"{naziv} je obavezno polje.";
            if (vrednost.Contains(';')) return "Znak ';' nije dozvoljen.";
            if (format != null && !format.IsMatch(vrednost.Trim())) return porukaFormat ?? "Neispravan format.";
            return string.Empty;
        }

        // True ako su sva polja ispravna; za ovo je vezano dugme Potvrdi
        public bool IsValid => _validiranaPolja.All(polje => string.IsNullOrEmpty(this[polje]));

        // ===== INotifyPropertyChanged =====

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
            // Svaka promena polja moze promeniti i to da li je cela forma ispravna
            OnPropertyChanged(nameof(IsValid));
        }
    }
}