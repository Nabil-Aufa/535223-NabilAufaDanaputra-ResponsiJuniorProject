namespace ResponsiJunpro.Models
{
    public class FreelanceDeveloper : Developer
    {
        private const decimal BayaranPerFitur = 300_000m;
        private const decimal PotonganPerBug = 50_000m;

        public override string StatusKontrak => "freelance";

        public override decimal HitungGaji()
        {
            decimal gaji = (BayaranPerFitur * FiturSelesai) - (PotonganPerBug * JumlahBug);
            return Math.Max(0, gaji); 
        }
    }
}