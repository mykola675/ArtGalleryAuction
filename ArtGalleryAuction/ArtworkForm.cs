using System;
using System.Data;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Каталог мистецьких творів (вкладка «Каталог») та історія походження (вкладка «Історія походження»).
    /// </summary>
    public partial class ArtworkForm : Form
    {
        // байти зображення поточного твору (саме вони зберігаються в BLOB)
        private byte[] imageBytes = null;

        public ArtworkForm()
        {
            InitializeComponent();
        }

        private void ArtworkForm_Load(object sender, EventArgs e)
        {
            try
            {
                Database.FillComboBox(cmbArtist, "SELECT ArtistID AS ID, FullName AS Name FROM Artists ORDER BY FullName");
                cmbArtist.SelectedIndex = -1;
                LoadArtworks();
                LoadProvenanceArtworks();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // ===================== Каталог =====================

        // список творів з пошуком за назвою
        private void LoadArtworks()
        {
            try
            {
                dgvArtworks.DataSource = Database.GetTable(
                    @"SELECT a.ArtworkID AS ID, a.Title AS `Назва`, ar.FullName AS `Автор`,
                             a.YearCreated AS `Рік`, a.Material AS `Матеріал`,
                             CONCAT(a.Height, ' x ', a.Width, ' см') AS `Розміри`
                      FROM Artworks a
                      JOIN Artists ar ON ar.ArtistID = a.ArtistID
                      WHERE a.Title LIKE @search
                      ORDER BY a.Title",
                    Database.P("@search", "%" + txtSearch.Text.Trim() + "%"));
                dgvArtworks.Columns["ID"].FillWeight = 30;
                dgvArtworks.Columns["Рік"].FillWeight = 40;
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadArtworks();
        }

        // при виборі твору завантажуємо всі його дані та зображення
        private void dgvArtworks_SelectionChanged(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvArtworks);
            if (id == 0)
                return;
            try
            {
                DataTable table = Database.GetTable("SELECT * FROM Artworks WHERE ArtworkID = @id", Database.P("@id", id));
                if (table.Rows.Count == 0)
                    return;
                DataRow row = table.Rows[0];

                txtTitle.Text = row["Title"].ToString();
                cmbArtist.SelectedValue = Convert.ToInt32(row["ArtistID"]);
                txtMaterial.Text = row["Material"].ToString();
                rtbDescription.Text = row["Description"].ToString();
                if (row["YearCreated"] != DBNull.Value)
                    nudYear.Value = Convert.ToDecimal(row["YearCreated"]);
                if (row["Height"] != DBNull.Value)
                    nudHeight.Value = Convert.ToDecimal(row["Height"]);
                if (row["Width"] != DBNull.Value)
                    nudWidth.Value = Convert.ToDecimal(row["Width"]);

                if (row["Image"] == DBNull.Value)
                    ShowImage(null);
                else
                    ShowImage((byte[])row["Image"]);
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // показує зображення в PictureBox і запам'ятовує його байти
        private void ShowImage(byte[] bytes)
        {
            imageBytes = bytes;
            if (picArtwork.Image != null)
            {
                picArtwork.Image.Dispose();
                picArtwork.Image = null;
            }
            if (bytes == null)
                return;

            using (MemoryStream stream = new MemoryStream(bytes))
            {
                // робимо копію, щоб картинка не залежала від потоку
                using (Image image = Image.FromStream(stream))
                {
                    picArtwork.Image = new Bitmap(image);
                }
            }
        }

        private void btnLoadImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                FileInfo file = new FileInfo(openFileDialog.FileName);
                if (file.Length > 5 * 1024 * 1024)
                {
                    MessageBox.Show("Файл завеликий. Виберіть зображення до 5 МБ.");
                    return;
                }
                ShowImage(File.ReadAllBytes(openFileDialog.FileName));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не вдалося відкрити зображення: " + ex.Message);
            }
        }

        private void btnClearImage_Click(object sender, EventArgs e)
        {
            ShowImage(null);
        }

        private bool CheckInput()
        {
            if (txtTitle.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву твору.");
                return false;
            }
            if (Database.GetSelectedId(cmbArtist) == 0)
            {
                MessageBox.Show("Виберіть автора.");
                return false;
            }
            if (nudHeight.Value <= 0 || nudWidth.Value <= 0)
            {
                MessageBox.Show("Вкажіть висоту і ширину твору.");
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
                    @"INSERT INTO Artworks (Title, ArtistID, YearCreated, Material, Height, Width, Description, Image)
                      VALUES (@title, @artist, @year, @material, @height, @width, @description, @image)",
                    Database.P("@title", txtTitle.Text.Trim()),
                    Database.P("@artist", Database.GetSelectedId(cmbArtist)),
                    Database.P("@year", (int)nudYear.Value),
                    Database.P("@material", txtMaterial.Text.Trim()),
                    Database.P("@height", nudHeight.Value),
                    Database.P("@width", nudWidth.Value),
                    Database.P("@description", rtbDescription.Text),
                    Database.P("@image", imageBytes));
                LoadArtworks();
                LoadProvenanceArtworks();
                MessageBox.Show("Твір додано до каталогу.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvArtworks);
            if (id == 0)
            {
                MessageBox.Show("Виберіть твір у таблиці.");
                return;
            }
            if (!CheckInput())
                return;
            try
            {
                Database.Execute(
                    @"UPDATE Artworks SET Title = @title, ArtistID = @artist, YearCreated = @year, Material = @material,
                             Height = @height, Width = @width, Description = @description, Image = @image
                      WHERE ArtworkID = @id",
                    Database.P("@title", txtTitle.Text.Trim()),
                    Database.P("@artist", Database.GetSelectedId(cmbArtist)),
                    Database.P("@year", (int)nudYear.Value),
                    Database.P("@material", txtMaterial.Text.Trim()),
                    Database.P("@height", nudHeight.Value),
                    Database.P("@width", nudWidth.Value),
                    Database.P("@description", rtbDescription.Text),
                    Database.P("@image", imageBytes),
                    Database.P("@id", id));
                LoadArtworks();
                LoadProvenanceArtworks();
                MessageBox.Show("Зміни збережено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvArtworks);
            if (id == 0)
            {
                MessageBox.Show("Виберіть твір у таблиці.");
                return;
            }
            if (MessageBox.Show("Видалити вибраний твір? Його історія походження теж буде видалена.",
                    "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                // якщо твір є в лотах або на виставках, MySQL не дасть його видалити
                Database.Execute("DELETE FROM Artworks WHERE ArtworkID = @id", Database.P("@id", id));
                LoadArtworks();
                LoadProvenanceArtworks();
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
            txtTitle.Clear();
            cmbArtist.SelectedIndex = -1;
            nudYear.Value = 2000;
            txtMaterial.Clear();
            nudHeight.Value = 0;
            nudWidth.Value = 0;
            rtbDescription.Clear();
            ShowImage(null);
        }

        // Експорт каталогу творів в Excel (ClosedXML)
        private void btnExport_Click(object sender, EventArgs e)
        {
            saveFileDialog.FileName = "Каталог_творів.xlsx";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;
            try
            {
                DataTable table = Database.GetTable(
                    @"SELECT a.Title, ar.FullName, a.YearCreated, a.Material, a.Height, a.Width, a.Description
                      FROM Artworks a JOIN Artists ar ON ar.ArtistID = a.ArtistID
                      ORDER BY a.Title");

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet sheet = workbook.Worksheets.Add("Каталог");
                    sheet.Cell(1, 1).Value = "Каталог мистецьких творів ArtGallery & Auction";
                    sheet.Cell(1, 1).Style.Font.Bold = true;
                    sheet.Cell(1, 1).Style.Font.FontSize = 14;

                    string[] headers = { "№", "Назва", "Автор", "Рік", "Матеріал", "Висота, см", "Ширина, см", "Опис" };
                    for (int i = 0; i < headers.Length; i++)
                        sheet.Cell(3, i + 1).Value = headers[i];
                    sheet.Range(3, 1, 3, headers.Length).Style.Font.Bold = true;
                    sheet.Range(3, 1, 3, headers.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                    int row = 4;
                    foreach (DataRow r in table.Rows)
                    {
                        sheet.Cell(row, 1).Value = (double)(row - 3);
                        sheet.Cell(row, 2).Value = r["Title"].ToString();
                        sheet.Cell(row, 3).Value = r["FullName"].ToString();
                        sheet.Cell(row, 4).Value = r["YearCreated"].ToString();
                        sheet.Cell(row, 5).Value = r["Material"].ToString();
                        sheet.Cell(row, 6).Value = r["Height"].ToString();
                        sheet.Cell(row, 7).Value = r["Width"].ToString();
                        sheet.Cell(row, 8).Value = r["Description"].ToString();
                        row++;
                    }

                    sheet.Columns().AdjustToContents();
                    sheet.Column(8).Width = 60;
                    workbook.SaveAs(saveFileDialog.FileName);
                }
                MessageBox.Show("Каталог збережено у файл:\n" + saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                // часта причина: файл з такою назвою вже відкритий в Excel
                Database.ShowError(ex);
            }
        }

        // ===================== Історія походження =====================

        private void LoadProvenanceArtworks()
        {
            Database.FillComboBox(cmbProvArtwork,
                @"SELECT a.ArtworkID AS ID, CONCAT(a.Title, ' — ', ar.FullName) AS Name
                  FROM Artworks a JOIN Artists ar ON ar.ArtistID = a.ArtistID
                  ORDER BY a.Title");
        }

        private void cmbProvArtwork_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadProvenance();
        }

        // усі записи історії вибраного твору, від найстаріших
        private void LoadProvenance()
        {
            int artworkId = Database.GetSelectedId(cmbProvArtwork);
            if (artworkId == 0)
                return;
            try
            {
                dgvProvenance.DataSource = Database.GetTable(
                    @"SELECT ProvenanceID AS ID, PreviousOwner AS `Попередній власник`,
                             TransferDate AS `Дата передачі`, Description AS `Опис`
                      FROM Provenance
                      WHERE ArtworkID = @artwork
                      ORDER BY TransferDate",
                    Database.P("@artwork", artworkId));
                dgvProvenance.Columns["ID"].FillWeight = 25;
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void dgvProvenance_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvProvenance) == 0)
                return;
            txtOwner.Text = Database.GetCellText(dgvProvenance, "Попередній власник");
            txtProvDescription.Text = Database.GetCellText(dgvProvenance, "Опис");
            object date = dgvProvenance.CurrentRow.Cells["Дата передачі"].Value;
            if (date is DateTime)
                dtpTransferDate.Value = (DateTime)date;
        }

        private void btnAddProvenance_Click(object sender, EventArgs e)
        {
            int artworkId = Database.GetSelectedId(cmbProvArtwork);
            if (artworkId == 0)
            {
                MessageBox.Show("Виберіть мистецький твір.");
                return;
            }
            if (txtOwner.Text.Trim() == "")
            {
                MessageBox.Show("Введіть попереднього власника.");
                return;
            }
            if (dtpTransferDate.Value.Date > DateTime.Today)
            {
                MessageBox.Show("Дата передачі не може бути в майбутньому.");
                return;
            }
            try
            {
                Database.Execute(
                    @"INSERT INTO Provenance (ArtworkID, PreviousOwner, TransferDate, Description)
                      VALUES (@artwork, @owner, @date, @description)",
                    Database.P("@artwork", artworkId),
                    Database.P("@owner", txtOwner.Text.Trim()),
                    Database.P("@date", dtpTransferDate.Value.Date),
                    Database.P("@description", txtProvDescription.Text.Trim()));
                LoadProvenance();
                txtOwner.Clear();
                txtProvDescription.Clear();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDeleteProvenance_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvProvenance);
            if (id == 0)
            {
                MessageBox.Show("Виберіть запис у таблиці.");
                return;
            }
            if (MessageBox.Show("Видалити вибраний запис історії?", "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                Database.Execute("DELETE FROM Provenance WHERE ProvenanceID = @id", Database.P("@id", id));
                LoadProvenance();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }
    }
}
