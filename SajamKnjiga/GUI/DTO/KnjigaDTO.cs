using Core.Model;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace GUI.DTO
{
    // DTO za knjigu, po uzoru na VehicleDTO sa vezbi (Termin 5/7).
    public class KnjigaDTO : INotifyPropertyChanged, IDataErrorInfo
    {
        public int Id { get; set; }

        private string _isbn = "";
        public string Isbn { get => _isbn; set => Postavi(ref _isbn, value); }

        private string _naziv = "";
        public string Naziv { get => _naziv; set => Postavi(ref _naziv, value); }

        private string _zanr = "";
        public string Zanr { get => _zanr; set => Postavi(ref _zanr, value); }

        // brojevna polja u string, a ne int/decimal: tako i neispravan unos (abc) moze da se unese, a validacija ce da prijavi gresku.
        private string _godinaIzdanja = "";
        public string GodinaIzdanja { get => _godinaIzdanja; set => Postavi(ref _godinaIzdanja, value); }

        private string _cena = "";
        public string Cena { get => _cena; set => Postavi(ref _cena, value); }

        private string _brojStrana = "";
        public string BrojStrana { get => _brojStrana; set => Postavi(ref _brojStrana, value); }

        // null znaci da izdavac nije izabran
        private int? _izdavacId;
        public int? IzdavacId { get => _izdavacId; set => Postavi(ref _izdavacId, value); }

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            _isbn = knjiga.Sifra;
            _naziv = knjiga.Naziv;
            _zanr = knjiga.Zanr;
            _godinaIzdanja = knjiga.GodinaIzdanja.ToString();
            _cena = knjiga.Cena.ToString();
            _brojStrana = knjiga.BrojStrana.ToString();
            _izdavacId = knjiga.IzdavacId;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(Id, Isbn.Trim(), Naziv.Trim(), Zanr.Trim(),
                              int.Parse(GodinaIzdanja), ProcitajCenu(Cena)!.Value, int.Parse(BrojStrana), IzdavacId!.Value);
        }

        private static readonly Regex _samoSlova = new Regex(@"^[\p{L}][\p{L} '\-]*$");
        // ISBN: samo cifre i crtice (npr. 978-86-5056-507-6); broj cifara se proverava posebno
        private static readonly Regex _isbnRegex = new Regex(@"^[0-9][0-9-]*[0-9]$");
        // Cena: ceo broj ili sa jednom ili dve decimale; prihvata tacku i zarez, ali ne i separator hiljada
        private static readonly Regex _cenaRegex = new Regex(@"^\d+([.,]\d{1,2})?$");

        private const int NAJSTARIJA_GODINA = 1450;   // pocetak stampe, pretpostavljamo da nece biti starije knjige od toga :)
        private const int NAJVISE_STRANA = 10000;

        private static readonly string[] _validiranaPolja =
{
            nameof(Isbn), nameof(Naziv), nameof(Zanr), nameof(GodinaIzdanja),
            nameof(Cena), nameof(BrojStrana), nameof(IzdavacId)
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
                    case nameof(Isbn):
                        string greskaIsbn = ProveriTekst(Isbn, "ISBN", _isbnRegex, "ISBN sme da sadrži samo cifre i crtice.");
                        if (greskaIsbn != "") return greskaIsbn;
                        int cifara = Isbn.Count(char.IsDigit);
                        return cifara == 10 || cifara == 13 ? string.Empty : "ISBN ima 10 ili 13 cifara.";
                    case nameof(Naziv):
                        return ProveriTekst(Naziv, "Naziv", null, null);
                    case nameof(Zanr):
                        return ProveriTekst(Zanr, "Žanr", _samoSlova, "Žanr sme da sadrži samo slova.");
                    case nameof(GodinaIzdanja):
                        if (string.IsNullOrWhiteSpace(GodinaIzdanja)) return "Godina izdanja je obavezna.";
                        if (!int.TryParse(GodinaIzdanja.Trim(), out int godina)
                            || godina < NAJSTARIJA_GODINA || godina > DateTime.Today.Year)
                            return $"Unesite godinu od {NAJSTARIJA_GODINA} do {DateTime.Today.Year}.";
                        return string.Empty;
                    case nameof(Cena):
                        if (string.IsNullOrWhiteSpace(Cena)) return "Cena je obavezna.";
                        decimal? procitanaCena = ProcitajCenu(Cena);
                        if (procitanaCena == null) return "Cena: broj sa najviše dve decimale (npr. 1299.99), bez separatora hiljada.";
                        if (procitanaCena <= 0) return "Cena mora biti veća od 0.";
                        return string.Empty;
                    case nameof(BrojStrana):
                        if (string.IsNullOrWhiteSpace(BrojStrana)) return "Broj strana je obavezan.";
                        if (!int.TryParse(BrojStrana.Trim(), out int strana) || strana < 1 || strana > NAJVISE_STRANA)
                            return $"Unesite ceo broj od 1 do {NAJVISE_STRANA}.";
                        return string.Empty;
                    case nameof(IzdavacId):
                        return IzdavacId == null ? "Izaberite izdavača." : string.Empty;
                }
                return string.Empty;
            }
        }

        // Cena se cita nezavisno od jezika Windows-a: i "1299.99" i "1299,99" znace isto.
        // Vraca null ako unos nije u ispravnom formatu.
        private static decimal? ProcitajCenu(string unos)
        {
            string ociscen = unos.Trim();
            if (!_cenaRegex.IsMatch(ociscen)) return null;
            return decimal.Parse(ociscen.Replace(',', '.'), CultureInfo.InvariantCulture);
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


        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? naziv = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(naziv));
        }

        private void Postavi<T>(ref T polje, T vrednost, [CallerMemberName] string? naziv = null)
        {
            if (EqualityComparer<T>.Default.Equals(polje, vrednost)) return;
            polje = vrednost;
            OnPropertyChanged(naziv);

            OnPropertyChanged(nameof(IsValid));
        }
    }
}