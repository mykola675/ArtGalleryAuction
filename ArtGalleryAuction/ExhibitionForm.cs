using System;
using System.Data;
using System.Windows.Forms;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Виставки та твори на виставках.
    /// Один твір не може бути на двох виставках, дати яких перетинаються.
    /// </summary>
    public partial class ExhibitionForm : Form
    {
        public ExhibitionForm()
        {
            InitializeComponent();
        }

        private void ExhibitionForm_Load(object sender, EventArgs e)
        {
            try
            {
                Database.FillComboBox(cmbExArtwork,
                    @"SELECT a.ArtworkID AS ID, CONCAT(a.Title, ' — ', ar.FullName) AS Name
                      FROM Artworks a JOIN Artists ar ON ar.ArtistID = a.ArtistID
                      ORDER BY a.Title");
                cmbExArtwork.SelectedIndex = -1;
                LoadExhibitions();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void LoadExhibitions()
        {
            try
            {
                dgvExhibitions.DataSource = Database.GetTable(
                    @"SELECT ExhibitionID AS ID, Title AS `Назва`, StartDate AS `Початок`,
                             EndDate AS `Завершення`, Description
                      FROM Exhibitions ORDER BY StartDate DESC");
                dgvExhibitions.Columns["Description"].Visible = false;
                dgvExhibitions.Columns["ID"].FillWeight = 30;
                LoadExhibitionArtworks();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // твори, які розміщені на вибраній виставці
        private void LoadExhibitionArtworks()
        {
            int exhibitionId = Database.GetSelectedId(dgvExhibitions);
            dgvExhibitionArtworks.DataSource = Database.GetTable(
                @"SELECT ea.ArtworkID, a.Title AS `Твір`, ar.FullName AS `Автор`, a.YearCreated AS `Рік`
                  FROM ExhibitionArtworks ea
                  JOIN Artworks a ON a.ArtworkID = ea.ArtworkID
                  JOIN Artists ar ON ar.ArtistID = a.ArtistID
                  WHERE ea.ExhibitionID = @exhibition
                  ORDER BY a.Title",
                Database.P("@exhibition", exhibitionId));
            dgvExhibitionArtworks.Columns["ArtworkID"].Visible = false;
        }

        private void dgvExhibitions_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvExhibitions) == 0)
                return;
            txtExTitle.Text = Database.GetCellText(dgvExhibitions, "Назва");
            rtbExDescription.Text = Database.GetCellText(dgvExhibitions, "Description");
            dtpExStart.Value = (DateTime)dgvExhibitions.CurrentRow.Cells["Початок"].Value;
            dtpExEnd.Value = (DateTime)dgvExhibitions.CurrentRow.Cells["Завершення"].Value;
            try
            {
                LoadExhibitionArtworks();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private bool CheckInput()
        {
            if (txtExTitle.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву виставки.");
                return false;
            }
            if (dtpExEnd.Value.Date < dtpExStart.Value.Date)
            {
                MessageBox.Show("Дата завершення не може бути раніше дати початку.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!CheckInput())
                return;
            try
            {
                Database.Execute(
                    @"INSERT INTO Exhibitions (Title, StartDate, EndDate, Description)
                      VALUES (@title, @start, @end, @description)",
                    Database.P("@title", txtExTitle.Text.Trim()),
                    Database.P("@start", dtpExStart.Value.Date),
                    Database.P("@end", dtpExEnd.Value.Date),
                    Database.P("@description", rtbExDescription.Text));
                LoadExhibitions();
                MessageBox.Show("Виставку додано. Виберіть її в таблиці, щоб додати твори.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvExhibitions);
            if (id == 0)
            {
                MessageBox.Show("Виберіть виставку в таблиці.");
                return;
            }
            if (!CheckInput())
                return;
            try
            {
                // якщо змінюються дати, твори цієї виставки не повинні перетнутися з іншими виставками
                DataTable conflict = Database.GetTable(
                    @"SELECT a.Title, e.Title AS Exhibition
                      FROM ExhibitionArtworks mine
                      JOIN ExhibitionArtworks other ON other.ArtworkID = mine.ArtworkID
                      JOIN Exhibitions e ON e.ExhibitionID = other.ExhibitionID
                      JOIN Artworks a ON a.ArtworkID = mine.ArtworkID
                      WHERE mine.ExhibitionID = @id AND other.ExhibitionID <> @id
                        AND e.StartDate <= @end AND e.EndDate >= @start",
                    Database.P("@id", id),
                    Database.P("@start", dtpExStart.Value.Date),
                    Database.P("@end", dtpExEnd.Value.Date));
                if (conflict.Rows.Count > 0)
                {
                    MessageBox.Show("Не можна змінити дати: твір «" + conflict.Rows[0]["Title"] +
                                    "» у ці дати вже є на виставці «" + conflict.Rows[0]["Exhibition"] + "».");
                    return;
                }

                Database.Execute(
                    @"UPDATE Exhibitions SET Title = @title, StartDate = @start, EndDate = @end, Description = @description
                      WHERE ExhibitionID = @id",
                    Database.P("@title", txtExTitle.Text.Trim()),
                    Database.P("@start", dtpExStart.Value.Date),
                    Database.P("@end", dtpExEnd.Value.Date),
                    Database.P("@description", rtbExDescription.Text),
                    Database.P("@id", id));
                LoadExhibitions();
                MessageBox.Show("Зміни збережено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvExhibitions);
            if (id == 0)
            {
                MessageBox.Show("Виберіть виставку в таблиці.");
                return;
            }
            if (MessageBox.Show("Видалити виставку? Список її творів теж буде видалено.",
                    "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                Database.Execute("DELETE FROM Exhibitions WHERE ExhibitionID = @id", Database.P("@id", id));
                LoadExhibitions();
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
            txtExTitle.Clear();
            rtbExDescription.Clear();
            dtpExStart.Value = DateTime.Today;
            dtpExEnd.Value = DateTime.Today.AddMonths(1);
        }

        // Додавання твору на виставку з перевіркою перетину дат.
        // Два періоди перетинаються, якщо початок1 <= кінець2 і кінець1 >= початок2.
        private void btnAddToExhibition_Click(object sender, EventArgs e)
        {
            int exhibitionId = Database.GetSelectedId(dgvExhibitions);
            int artworkId = Database.GetSelectedId(cmbExArtwork);
            if (exhibitionId == 0 || artworkId == 0)
            {
                MessageBox.Show("Виберіть виставку в таблиці та мистецький твір у списку.");
                return;
            }
            try
            {
                // дати вибраної виставки беремо з бази
                DataTable dates = Database.GetTable("SELECT StartDate, EndDate FROM Exhibitions WHERE ExhibitionID = @id",
                    Database.P("@id", exhibitionId));
                DateTime start = (DateTime)dates.Rows[0]["StartDate"];
                DateTime end = (DateTime)dates.Rows[0]["EndDate"];

                // чи немає твору вже на цій виставці
                int already = Convert.ToInt32(Database.GetValue(
                    "SELECT COUNT(*) FROM ExhibitionArtworks WHERE ExhibitionID = @ex AND ArtworkID = @art",
                    Database.P("@ex", exhibitionId), Database.P("@art", artworkId)));
                if (already > 0)
                {
                    MessageBox.Show("Цей твір уже є на вибраній виставці.");
                    return;
                }

                // шукаємо інші виставки з цим твором, дати яких перетинаються з нашою
                DataTable overlap = Database.GetTable(
                    @"SELECT e.Title, e.StartDate, e.EndDate
                      FROM ExhibitionArtworks ea
                      JOIN Exhibitions e ON e.ExhibitionID = ea.ExhibitionID
                      WHERE ea.ArtworkID = @art AND e.ExhibitionID <> @ex
                        AND e.StartDate <= @end AND e.EndDate >= @start",
                    Database.P("@art", artworkId),
                    Database.P("@ex", exhibitionId),
                    Database.P("@start", start),
                    Database.P("@end", end));

                if (overlap.Rows.Count > 0)
                {
                    DataRow row = overlap.Rows[0];
                    MessageBox.Show("Не можна додати твір: дати виставок перетинаються.\n\n" +
                                    "Твір уже є на виставці «" + row["Title"] + "» (" +
                                    ((DateTime)row["StartDate"]).ToString("dd.MM.yyyy") + " - " +
                                    ((DateTime)row["EndDate"]).ToString("dd.MM.yyyy") + ").",
                        "Перетин дат", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Database.Execute("INSERT INTO ExhibitionArtworks (ExhibitionID, ArtworkID) VALUES (@ex, @art)",
                    Database.P("@ex", exhibitionId), Database.P("@art", artworkId));
                LoadExhibitionArtworks();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnRemoveFromExhibition_Click(object sender, EventArgs e)
        {
            int exhibitionId = Database.GetSelectedId(dgvExhibitions);
            if (exhibitionId == 0 || dgvExhibitionArtworks.CurrentRow == null)
            {
                MessageBox.Show("Виберіть твір у таблиці творів виставки.");
                return;
            }
            int artworkId = Convert.ToInt32(dgvExhibitionArtworks.CurrentRow.Cells["ArtworkID"].Value);
            try
            {
                Database.Execute("DELETE FROM ExhibitionArtworks WHERE ExhibitionID = @ex AND ArtworkID = @art",
                    Database.P("@ex", exhibitionId), Database.P("@art", artworkId));
                LoadExhibitionArtworks();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }
    }
}
