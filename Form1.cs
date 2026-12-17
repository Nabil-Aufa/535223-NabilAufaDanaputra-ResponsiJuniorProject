using ResponsiJunpro.Data;
using ResponsiJunpro.Models;

namespace ResponsiJunpro
{
    public partial class Form1 : Form
    {
        private readonly DeveloperRepository _repo = new DeveloperRepository();
        private List<Developer> _data = new List<Developer>();
        private int? _selectedId = null; // ID developer yang sedang dipilih di tabel

        public Form1()
        {
            InitializeComponent();

            // Memasang event (pengganti double-click di desain)
            this.Load += Form1_Load;
            btnInsert.Click += BtnInsert_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnClear.Click += BtnClear_Click;
            dgvDeveloper.CellClick += DgvDeveloper_CellClick;
        }

        private void Form1_Load(object? sender, EventArgs e)
        {
            // Pengaturan tampilan
            cmbProyek.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Items.AddRange(new object[] { "fulltime", "freelance" });

            dgvDeveloper.ReadOnly = true;
            dgvDeveloper.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDeveloper.MultiSelect = false;
            dgvDeveloper.AllowUserToAddRows = false;
            dgvDeveloper.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            try
            {
                cmbProyek.DataSource = _repo.GetProyek();
                cmbProyek.DisplayMember = "NamaProyek"; // yang ditampilkan
                cmbProyek.ValueMember = "IdProyek";     // nilai yang disimpan
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal terhubung ke database:\n" + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            ClearInput();
        }

        // ===== READ: tampilkan data ke tabel =====
        private void LoadData()
        {
            _data = _repo.GetAll();

            dgvDeveloper.DataSource = _data.Select(d => new
            {
                ID = d.IdDev,
                Nama = d.NamaDev,
                Proyek = d.NamaProyek,
                Status = d.StatusKontrak,
                Fitur = d.FiturSelesai,
                Bug = d.JumlahBug,
                Gaji = "Rp " + d.HitungGaji().ToString("N0") // polimorfisme dipakai di sini
            }).ToList();
        }

        // Membaca input form menjadi objek Developer (null jika input tidak valid)
        private Developer? BacaInput()
        {
            if (cmbProyek.SelectedValue is not int idProyek)
            {
                MessageBox.Show("Pilih proyek terlebih dahulu.", "Peringatan");
                return null;
            }
            if (cmbStatus.SelectedItem is not string status)
            {
                MessageBox.Show("Pilih status kontrak terlebih dahulu.", "Peringatan");
                return null;
            }

            try
            {
                Developer dev = DeveloperRepository.BuatDeveloper(status);
                dev.NamaDev = txtNama.Text;            // validasi di setter (enkapsulasi)
                dev.IdProyek = idProyek;
                dev.FiturSelesai = (int)numFitur.Value;
                dev.JumlahBug = (int)numBug.Value;
                return dev;
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Input tidak valid");
                return null;
            }
        }

        // ===== CREATE =====
        private void BtnInsert_Click(object? sender, EventArgs e)
        {
            Developer? dev = BacaInput();
            if (dev == null) return;

            try
            {
                if (_repo.Insert(dev))
                {
                    MessageBox.Show("Data berhasil ditambahkan", "Sukses");
                    LoadData();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menambah data:\n" + ex.Message, "Error");
            }
        }

        // ===== UPDATE =====
        private void BtnEdit_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Pilih data di tabel yang akan diedit.", "Peringatan");
                return;
            }

            Developer? dev = BacaInput();
            if (dev == null) return;
            dev.IdDev = _selectedId.Value;

            try
            {
                if (_repo.Update(dev))
                {
                    MessageBox.Show("Data berhasil diedit", "Sukses");
                    LoadData();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal mengedit data:\n" + ex.Message, "Error");
            }
        }

        // ===== DELETE =====
        private void BtnDelete_Click(object? sender, EventArgs e)
        {
            if (_selectedId == null)
            {
                MessageBox.Show("Pilih data di tabel yang akan dihapus.", "Peringatan");
                return;
            }

            var jawab = MessageBox.Show("Yakin ingin menghapus data ini?", "Konfirmasi",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (jawab != DialogResult.Yes) return;

            try
            {
                if (_repo.Delete(_selectedId.Value))
                {
                    MessageBox.Show("Data berhasil dihapus", "Sukses");
                    LoadData();
                    ClearInput();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Gagal menghapus data:\n" + ex.Message, "Error");
            }
        }

        private void BtnClear_Click(object? sender, EventArgs e)
        {
            ClearInput();
        }

        // Klik baris di tabel → isi form dengan data baris itu
        private void DgvDeveloper_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // klik header, abaikan

            int id = Convert.ToInt32(dgvDeveloper.Rows[e.RowIndex].Cells["ID"].Value);
            Developer? dev = _data.FirstOrDefault(d => d.IdDev == id);
            if (dev == null) return;

            _selectedId = dev.IdDev;
            txtNama.Text = dev.NamaDev;
            cmbProyek.SelectedValue = dev.IdProyek;
            cmbStatus.SelectedItem = dev.StatusKontrak;
            numFitur.Value = dev.FiturSelesai;
            numBug.Value = dev.JumlahBug;
        }

        private void ClearInput()
        {
            _selectedId = null;
            txtNama.Clear();
            if (cmbProyek.Items.Count > 0) cmbProyek.SelectedIndex = 0;
            cmbStatus.SelectedIndex = 0;
            numFitur.Value = 0;
            numBug.Value = 0;
            dgvDeveloper.ClearSelection();
        }
    }
}