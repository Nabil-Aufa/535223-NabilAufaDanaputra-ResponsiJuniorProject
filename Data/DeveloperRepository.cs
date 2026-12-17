using Npgsql;
using ResponsiJunpro.Models;

namespace ResponsiJunpro.Data
{
    public class DeveloperRepository
    {
        public static Developer BuatDeveloper(string status)
        {
            if (status == "fulltime") return new FullTimeDeveloper();
            if (status == "freelance") return new FreelanceDeveloper();
            throw new ArgumentException("Status kontrak tidak dikenal: " + status);
        }

        public List<Developer> GetAll()
        {
            var list = new List<Developer>();

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT * FROM dev_select()", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                Developer dev = BuatDeveloper(reader.GetString(reader.GetOrdinal("status_kontrak")));
                dev.IdDev = reader.GetInt32(reader.GetOrdinal("id_dev"));
                dev.IdProyek = reader.GetInt32(reader.GetOrdinal("id_proyek"));
                dev.NamaProyek = reader.GetString(reader.GetOrdinal("nama_proyek"));
                dev.NamaDev = reader.GetString(reader.GetOrdinal("nama_dev"));
                dev.FiturSelesai = reader.GetInt32(reader.GetOrdinal("fitur_selesai"));
                dev.JumlahBug = reader.GetInt32(reader.GetOrdinal("jumlah_bug"));
                list.Add(dev);
            }
            return list;
        }

        public List<Proyek> GetProyek()
        {
            var list = new List<Proyek>();

            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT * FROM proyek_select()", conn);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                list.Add(new Proyek
                {
                    IdProyek = reader.GetInt32(reader.GetOrdinal("id_proyek")),
                    NamaProyek = reader.GetString(reader.GetOrdinal("nama_proyek")),
                    Klien = reader.GetString(reader.GetOrdinal("klien"))
                });
            }
            return list;
        }

        public bool Insert(Developer dev)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT dev_insert(@p_id_proyek, @p_nama, @p_status, @p_fitur, @p_bug)", conn);
            cmd.Parameters.AddWithValue("p_id_proyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("p_nama", dev.NamaDev);
            cmd.Parameters.AddWithValue("p_status", dev.StatusKontrak);
            cmd.Parameters.AddWithValue("p_fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("p_bug", dev.JumlahBug);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool Update(Developer dev)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand(
                "SELECT dev_update(@p_id_dev, @p_id_proyek, @p_nama, @p_status, @p_fitur, @p_bug)", conn);
            cmd.Parameters.AddWithValue("p_id_dev", dev.IdDev);
            cmd.Parameters.AddWithValue("p_id_proyek", dev.IdProyek);
            cmd.Parameters.AddWithValue("p_nama", dev.NamaDev);
            cmd.Parameters.AddWithValue("p_status", dev.StatusKontrak);
            cmd.Parameters.AddWithValue("p_fitur", dev.FiturSelesai);
            cmd.Parameters.AddWithValue("p_bug", dev.JumlahBug);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }

        public bool Delete(int idDev)
        {
            using var conn = Database.GetConnection();
            conn.Open();
            using var cmd = new NpgsqlCommand("SELECT dev_delete(@p_id_dev)", conn);
            cmd.Parameters.AddWithValue("p_id_dev", idDev);
            return Convert.ToInt32(cmd.ExecuteScalar()) == 1;
        }
    }
}