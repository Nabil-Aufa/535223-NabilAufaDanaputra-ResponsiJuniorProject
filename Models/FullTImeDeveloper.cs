namespace ResponsiJunpro.Models
{
    public class FullTimeDeveloper : Developer
    {
        private const decimal GajiPokok = 5_000_000m;
        private const decimal BonusPerFitur = 50_000m;
        private const decimal PotonganPerBug = 20_000m;

        public override string StatusKontrak => "fulltime";

        public override decimal HitungGaji()
        {
            return GajiPokok + (BonusPerFitur * FiturSelesai) - (PotonganPerBug * JumlahBug);
        }
    }
}