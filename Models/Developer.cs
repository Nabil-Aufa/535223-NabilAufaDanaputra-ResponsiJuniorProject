namespace ResponsiJunpro.Models
{
    // ABSTRAKSI: class abstract tidak bisa dibuat objeknya langsung (new Developer() = error).
    // Ia hanya "cetakan umum" untuk class turunannya.
    public abstract class Developer
    {
        // ENKAPSULASI: field disimpan private (tidak bisa diakses langsung dari luar)...
        private int _idDev;
        private int _idProyek;
        private string _namaDev = "";
        private int _fiturSelesai;
        private int _jumlahBug;

        // ...dan hanya bisa diakses lewat property public yang punya validasi.
        public int IdDev
        {
            get => _idDev;
            set => _idDev = value;
        }

        public int IdProyek
        {
            get => _idProyek;
            set => _idProyek = value;
        }

        public string NamaProyek { get; set; } = "";

        public string NamaDev
        {
            get => _namaDev;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Nama developer tidak boleh kosong.");
                _namaDev = value.Trim();
            }
        }

        public int FiturSelesai
        {
            get => _fiturSelesai;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Fitur selesai tidak boleh negatif.");
                _fiturSelesai = value;
            }
        }

        public int JumlahBug
        {
            get => _jumlahBug;
            set
            {
                if (value < 0)
                    throw new ArgumentException("Jumlah bug tidak boleh negatif.");
                _jumlahBug = value;
            }
        }

        // ABSTRAKSI: method/property abstract hanya "janji" tanpa isi.
        // Isinya WAJIB dibuat oleh class turunan.
        public abstract string StatusKontrak { get; }
        public abstract decimal HitungGaji();
    }
}