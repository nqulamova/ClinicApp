using System;
using System.Windows.Forms;
using ClinicApp.Data;

namespace ClinicApp.UI
{
    public partial class Form1 : Form
    {
        private readonly IDoctorRepository _repo = new DoctorRepository();
        private int _selectedDoctorId = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadSpecialties();
            LoadDoctors();
        }

        private void LoadSpecialties()
        {
            comboBox1.DataSource = _repo.GetSpecialties();
            comboBox1.DisplayMember = "Name";
            comboBox1.ValueMember = "SpecialtyId";
        }

        private void LoadDoctors()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = _repo.GetAll();
            if (dataGridView1.Columns["DoctorId"] != null) dataGridView1.Columns["DoctorId"].Visible = false;
            if (dataGridView1.Columns["SpecialtyId"] != null) dataGridView1.Columns["SpecialtyId"].Visible = false;
        }

        private bool ValidateInputs(out decimal fee, out int exp)
        {
            fee = 0;
            exp = 0;

            if (string.IsNullOrWhiteSpace(textBox1.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text) ||
                comboBox1.SelectedValue == null)
            {
                MessageBox.Show("Bütün sahələri doldurun!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!decimal.TryParse(textBox2.Text.Trim(), out fee) || fee <= 0)
            {
                MessageBox.Show("Qonorar 0-dan böyük düzgün ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (!int.TryParse(textBox3.Text.Trim(), out exp) || exp < 0)
            {
                MessageBox.Show("Təcrübə mənfi olmayan tam ədəd olmalıdır!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void ClearInputs()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            _selectedDoctorId = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out decimal fee, out int exp)) return;

            try
            {
                Doctor d = new Doctor
                {
                    FullName = textBox1.Text.Trim(),
                    Fee = fee,
                    Experience = exp,
                    SpecialtyId = (int)comboBox1.SelectedValue
                };

                _repo.Add(d);
                MessageBox.Show("Həkim uğurla əlavə edildi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDoctors();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.CurrentRow != null)
            {
                var item = dataGridView1.CurrentRow.DataBoundItem as Doctor;
                if (item != null)
                {
                    _selectedDoctorId = item.DoctorId;
                    textBox1.Text = item.FullName;
                    textBox2.Text = item.Fee.ToString();
                    textBox3.Text = item.Experience.ToString();
                    comboBox1.SelectedValue = item.SpecialtyId;
                }
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Yeniləmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs(out decimal fee, out int exp)) return;

            try
            {
                Doctor d = new Doctor
                {
                    DoctorId = _selectedDoctorId,
                    FullName = textBox1.Text.Trim(),
                    Fee = fee,
                    Experience = exp,
                    SpecialtyId = (int)comboBox1.SelectedValue
                };

                _repo.Update(d);
                MessageBox.Show("Həkim məlumatları yeniləndi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDoctors();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (_selectedDoctorId == 0)
            {
                MessageBox.Show("Silmək üçün cədvəldən həkim seçin!", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult res = MessageBox.Show("Bu həkimi silmək istədiyinizə əminsiniz?", "Təsdiq", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (res == DialogResult.Yes)
            {
                try
                {
                    _repo.Delete(_selectedDoctorId);
                    MessageBox.Show("Həkim silindi!", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDoctors();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Xəta baş verdi: " + ex.Message, "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}