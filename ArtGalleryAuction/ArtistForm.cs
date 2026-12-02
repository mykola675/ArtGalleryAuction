using System;
using System.Windows.Forms;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Художники: додавання, редагування, видалення, перегляд.
    /// </summary>
    public partial class ArtistForm : Form
    {
        public ArtistForm()
        {
            InitializeComponent();
        }

        private void ArtistForm_Load(object sender, EventArgs e)
        {
            LoadArtists();
        }

        private void LoadArtists()
        {
            try
            {
                dgvArtists.DataSource = Database.GetTable(
                    @"SELECT ArtistID AS ID, FullName AS `Ім’я та прізвище`, Country AS `Країна`,
                             BirthYear AS `Рік народження`, DeathYear AS `Рік смерті`, Biography
                      FROM Artists ORDER BY FullName");
                dgvArtists.Columns["Biography"].Visible = false;
                dgvArtists.Columns["ID"].FillWeight = 30;
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // при виборі рядка показуємо дані художника в полях праворуч
        private void dgvArtists_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvArtists) == 0)
                return;

            txtName.Text = Database.GetCellText(dgvArtists, "Ім’я та прізвище");
            txtCountry.Text = Database.GetCellText(dgvArtists, "Країна");
            rtbBiography.Text = Database.GetCellText(dgvArtists, "Biography");

            string birth = Database.GetCellText(dgvArtists, "Рік народження");
            string death = Database.GetCellText(dgvArtists, "Рік смерті");
            if (birth != "")
                nudBirthYear.Value = Convert.ToDecimal(birth);
            if (death == "")
                nudDeathYear.Value = 0;
            else
                nudDeathYear.Value = Convert.ToDecimal(death);
        }

        private bool CheckInput()
        {
            if (txtName.Text.Trim() == "")
            {
                MessageBox.Show("Введіть ім'я та прізвище художника.");
                return false;
            }
            if (nudDeathYear.Value != 0 && nudDeathYear.Value < nudBirthYear.Value)
            {
                MessageBox.Show("Рік смерті не може бути меншим за рік народження.");
                return false;
            }
            return true;
        }

        // 0 у полі «Рік смерті» означає, що художник живий - у базу записуємо NULL
        private object GetDeathYear()
        {
            if (nudDeathYear.Value == 0)
                return null;
            return (int)nudDeathYear.Value;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckInput())
                return;
            try
            {
                Database.Execute(
                    @"INSERT INTO Artists (FullName, Country, BirthYear, DeathYear, Biography)
                      VALUES (@name, @country, @birth, @death, @bio)",
                    Database.P("@name", txtName.Text.Trim()),
                    Database.P("@country", txtCountry.Text.Trim()),
                    Database.P("@birth", (int)nudBirthYear.Value),
                    Database.P("@death", GetDeathYear()),
                    Database.P("@bio", rtbBiography.Text));
                LoadArtists();
                MessageBox.Show("Художника додано.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvArtists);
            if (id == 0)
            {
                MessageBox.Show("Виберіть художника в таблиці.");
                return;
            }
            if (!CheckInput())
                return;
            try
            {
                Database.Execute(
                    @"UPDATE Artists SET FullName = @name, Country = @country, BirthYear = @birth,
                             DeathYear = @death, Biography = @bio
                      WHERE ArtistID = @id",
                    Database.P("@name", txtName.Text.Trim()),
                    Database.P("@country", txtCountry.Text.Trim()),
                    Database.P("@birth", (int)nudBirthYear.Value),
                    Database.P("@death", GetDeathYear()),
                    Database.P("@bio", rtbBiography.Text),
                    Database.P("@id", id));
                LoadArtists();
                MessageBox.Show("Зміни збережено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvArtists);
            if (id == 0)
            {
                MessageBox.Show("Виберіть художника в таблиці.");
                return;
            }
            if (MessageBox.Show("Видалити вибраного художника?", "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                // художника, у якого є твори, MySQL не дасть видалити (зовнішній ключ)
                Database.Execute("DELETE FROM Artists WHERE ArtistID = @id", Database.P("@id", id));
                LoadArtists();
                ClearFields();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            txtName.Clear();
            txtCountry.Clear();
            nudBirthYear.Value = 1900;
            nudDeathYear.Value = 0;
            rtbBiography.Clear();
        }
    }
}
