using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using Core.Model;

namespace GUI.DTO
{
    public class PosetilacDTO
    {
        public int Id { get; set; }

        private string _brojClanskeKarte = "";
        public string BrojClanskeKarte { get => _brojClanskeKarte; set => Postavi(ref _brojClanskeKarte, value); }

        private string _ime = "";
        public string Ime { get => _ime; set => Postavi(ref _ime, value); }

        private string _prezime = "";
        public string Prezime { get => _prezime; set => Postavi(ref _prezime, value); }


        private DateTime? _datumRodjenja;
        public DateTime? DatumRodjenja { get => _datumRodjenja; set => Postavi(ref _datumRodjenja, value); }

        private string _kontaktTelefon = "";
        public string KontaktTelefon { get => _kontaktTelefon; set => Postavi(ref _kontaktTelefon, value); }

        private string _email = "";
        public string Email { get => _email; set => Postavi(ref _email, value); }

        private int _trenutnaGodinaClanstva;
        public int TrenutnaGodinaClanstva { get => _trenutnaGodinaClanstva; set => Postavi(ref _trenutnaGodinaClanstva, value); }

        private StatusPosetioca _status;
        public StatusPosetioca Status { get => _status; set => Postavi(ref _status, value); }

        // Adresa posetioca. Svaka promena javlja i da se promenio AdresaPrikaz.
        private string _ulica = "";
        public string Ulica { get => _ulica; set { Postavi(ref _ulica, value); OnPropertyChanged(nameof(AdresaPrikaz)); } }

        private string _broj = "";
        public string Broj { get => _broj; set { Postavi(ref _broj, value); OnPropertyChanged(nameof(AdresaPrikaz)); } }

        private string _grad = "";
        public string Grad { get => _grad; set { Postavi(ref _grad, value); OnPropertyChanged(nameof(AdresaPrikaz)); } }

        private string _drzava = "";
        public string Drzava { get => _drzava; set { Postavi(ref _drzava, value); OnPropertyChanged(nameof(AdresaPrikaz)); } }

        // Kolona "Adresa" u tabeli (8.9)
        public string AdresaPrikaz => Ulica == "" ? "-" : $"{Ulica} {Broj}, {Grad}, {Drzava}";

        public PosetilacDTO() { }

        public PosetilacDTO(Posetilac posetilac, Adresa? adresa)
        {
            Id = posetilac.Id;
            _brojClanskeKarte = posetilac.BrojClanskeKarte;
            _ime = posetilac.Ime;
            _prezime = posetilac.Prezime;
            _datumRodjenja = posetilac.DatumRodjenja.ToDateTime(TimeOnly.MinValue);
            _kontaktTelefon = posetilac.KontaktTelefon;
            _email = posetilac.Email;
            _trenutnaGodinaClanstva = posetilac.TrenutnaGodinaClanstva;
            _status = posetilac.Status;

            if (adresa != null)
            {
                _ulica = adresa.Ulica;
                _broj = adresa.Broj;
                _grad = adresa.Grad;
                _drzava = adresa.Drzava;
            }
        }

        // Pravi model za Core sloj (pri dodavanju i izmeni). AdresaId postavlja servis.
        public Posetilac ToPosetilac()
        {
            DateOnly datum = DatumRodjenja.HasValue ? DateOnly.FromDateTime(DatumRodjenja.Value) : default;
            return new Posetilac(Id, Ime.Trim(), Prezime.Trim(), datum, 0, KontaktTelefon.Trim(),
                                 Email.Trim(), BrojClanskeKarte.Trim(), TrenutnaGodinaClanstva, Status);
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
