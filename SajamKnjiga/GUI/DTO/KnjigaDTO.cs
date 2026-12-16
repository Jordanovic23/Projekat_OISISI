using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace GUI.DTO
{
    // DTO za knjigu, po uzoru na VehicleDTO sa vezbi (Termin 5/7).
    public class KnjigaDTO : INotifyPropertyChanged
    {
        public int Id { get; set; }

        private string _isbn = "";
        public string Isbn { get => _isbn; set => Postavi(ref _isbn, value); }

        private string _naziv = "";
        public string Naziv { get => _naziv; set => Postavi(ref _naziv, value); }

        private string _zanr = "";
        public string Zanr { get => _zanr; set => Postavi(ref _zanr, value); }

        private int _godinaIzdanja;
        public int GodinaIzdanja { get => _godinaIzdanja; set => Postavi(ref _godinaIzdanja, value); }

        private decimal _cena;
        public decimal Cena { get => _cena; set => Postavi(ref _cena, value); }

        private int _brojStrana;
        public int BrojStrana { get => _brojStrana; set => Postavi(ref _brojStrana, value); }

        private int _izdavacId;
        public int IzdavacId { get => _izdavacId; set => Postavi(ref _izdavacId, value); }

        public KnjigaDTO() { }

        public KnjigaDTO(Knjiga knjiga)
        {
            Id = knjiga.Id;
            _isbn = knjiga.Sifra;
            _naziv = knjiga.Naziv;
            _zanr = knjiga.Zanr;
            _godinaIzdanja = knjiga.GodinaIzdanja;
            _cena = knjiga.Cena;
            _brojStrana = knjiga.BrojStrana;
            _izdavacId = knjiga.IzdavacId;
        }

        public Knjiga ToKnjiga()
        {
            return new Knjiga(Id, Isbn.Trim(), Naziv.Trim(), Zanr.Trim(),
                              GodinaIzdanja, Cena, BrojStrana, IzdavacId);
        }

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
        }
    }
}