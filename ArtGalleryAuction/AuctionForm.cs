using System;
using System.Data;
using System.Windows.Forms;
using ClosedXML.Excel;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Аукціони (вкладка «Аукціони») та лоти (вкладка «Лоти»).
    /// Тут же визначаються переможці та експортуються результати аукціону.
    /// </summary>
    public partial class AuctionForm : Form
    {
        public AuctionForm()
        {
            InitializeComponent();
        }

        private void AuctionForm_Load(object sender, EventArgs e)
        {
            try
            {
                Database.FillComboBox(cmbLotArtwork,
                    @"SELECT a.ArtworkID AS ID, CONCAT(a.Title, ' — ', ar.FullName) AS Name
                      FROM Artworks a JOIN Artists ar ON ar.ArtistID = a.ArtistID
                      ORDER BY a.Title");
                cmbLotArtwork.SelectedIndex = -1;
                LoadAuctions();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // ===================== Аукціони =====================

        private void LoadAuctions()
        {
            try
            {
                dgvAuctions.DataSource = Database.GetTable(
                    @"SELECT a.AuctionID AS ID, a.Title AS `Назва`, a.StartDate AS `Початок`,
                             a.EndDate AS `Завершення`, a.Status AS `Статус`,
                             (SELECT COUNT(*) FROM Lots l WHERE l.AuctionID = a.AuctionID) AS `Лотів`
                      FROM Auctions a
                      ORDER BY a.StartDate DESC");
                dgvAuctions.Columns["ID"].FillWeight = 30;
                dgvAuctions.Columns["Лотів"].FillWeight = 40;

                // список аукціонів для вкладки «Лоти»
                Database.FillComboBox(cmbLotAuction,
                    "SELECT AuctionID AS ID, CONCAT(Title, ' (', Status, ')') AS Name FROM Auctions ORDER BY StartDate DESC");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void dgvAuctions_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvAuctions) == 0)
                return;
            txtAuctionTitle.Text = Database.GetCellText(dgvAuctions, "Назва");
            lblAuctionStatus.Text = Database.GetCellText(dgvAuctions, "Статус");
            object start = dgvAuctions.CurrentRow.Cells["Початок"].Value;
            object end = dgvAuctions.CurrentRow.Cells["Завершення"].Value;
            if (start is DateTime)
                dtpStartDate.Value = (DateTime)start;
            if (end is DateTime)
                dtpEndDate.Value = (DateTime)end;
        }

        private bool CheckAuctionInput()
        {
            if (txtAuctionTitle.Text.Trim() == "")
            {
                MessageBox.Show("Введіть назву аукціону.");
                return false;
            }
            if (dtpEndDate.Value.Date < dtpStartDate.Value.Date)
            {
                MessageBox.Show("Дата завершення не може бути раніше дати початку.");
                return false;
            }
            return true;
        }

        private void btnAddAuction_Click(object sender, EventArgs e)
        {
            if (!CheckAuctionInput())
                return;
            try
            {
                // новий аукціон завжди активний
                Database.Execute(
                    @"INSERT INTO Auctions (Title, StartDate, EndDate, Status)
                      VALUES (@title, @start, @end, 'Активний')",
                    Database.P("@title", txtAuctionTitle.Text.Trim()),
                    Database.P("@start", dtpStartDate.Value.Date),
                    Database.P("@end", dtpEndDate.Value.Date));
                LoadAuctions();
                MessageBox.Show("Аукціон додано.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdateAuction_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvAuctions);
            if (id == 0)
            {
                MessageBox.Show("Виберіть аукціон у таблиці.");
                return;
            }
            if (!CheckAuctionInput())
                return;
            try
            {
                Database.Execute(
                    "UPDATE Auctions SET Title = @title, StartDate = @start, EndDate = @end WHERE AuctionID = @id",
                    Database.P("@title", txtAuctionTitle.Text.Trim()),
                    Database.P("@start", dtpStartDate.Value.Date),
                    Database.P("@end", dtpEndDate.Value.Date),
                    Database.P("@id", id));
                LoadAuctions();
                MessageBox.Show("Зміни збережено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDeleteAuction_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvAuctions);
            if (id == 0)
            {
                MessageBox.Show("Виберіть аукціон у таблиці.");
                return;
            }
            try
            {
                int lots = Convert.ToInt32(Database.GetValue("SELECT COUNT(*) FROM Lots WHERE AuctionID = @id",
                    Database.P("@id", id)));
                if (lots > 0)
                {
                    MessageBox.Show("В аукціоні є лоти. Спочатку видаліть лоти.");
                    return;
                }
                if (MessageBox.Show("Видалити вибраний аукціон?", "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                Database.Execute("DELETE FROM Auctions WHERE AuctionID = @id", Database.P("@id", id));
                LoadAuctions();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // Завершення аукціону: для кожного активного лота визначаємо переможця
        private void btnFinishAuction_Click(object sender, EventArgs e)
        {
            int auctionId = Database.GetSelectedId(dgvAuctions);
            if (auctionId == 0)
            {
                MessageBox.Show("Виберіть аукціон у таблиці.");
                return;
            }
            if (Database.GetCellText(dgvAuctions, "Статус") == "Завершений")
            {
                MessageBox.Show("Цей аукціон уже завершено.");
                return;
            }
            if (MessageBox.Show("Завершити аукціон? Після цього ставки будуть заборонені.",
                    "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;

            try
            {
                DataTable lots = Database.GetTable(
                    @"SELECT l.LotID, l.ReservePrice, w.Title
                      FROM Lots l JOIN Artworks w ON w.ArtworkID = l.ArtworkID
                      WHERE l.AuctionID = @auction AND l.Status = 'Активний'",
                    Database.P("@auction", auctionId));

                string report = "";
                foreach (DataRow lot in lots.Rows)
                {
                    report += FinishLot(Convert.ToInt32(lot["LotID"]), Convert.ToDecimal(lot["ReservePrice"]),
                        lot["Title"].ToString()) + "\n";
                }

                Database.Execute("UPDATE Auctions SET Status = 'Завершений' WHERE AuctionID = @id",
                    Database.P("@id", auctionId));
                LoadAuctions();

                if (report == "")
                    report = "Активних лотів не було.";
                MessageBox.Show("Аукціон завершено.\n\n" + report, "Результати");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // Визначає результат одного лота і зберігає його в базу
        private string FinishLot(int lotId, decimal reservePrice, string title)
        {
            // найбільша ставка за лотом (якщо суми однакові - раніша)
            DataTable best = Database.GetTable(
                @"SELECT b.ParticipantID, b.Amount, CONCAT(p.FirstName, ' ', p.LastName) AS Name
                  FROM Bids b JOIN Participants p ON p.ParticipantID = b.ParticipantID
                  WHERE b.LotID = @lot
                  ORDER BY b.Amount DESC, b.BidTime ASC
                  LIMIT 1",
                Database.P("@lot", lotId));

            if (best.Rows.Count == 0)
            {
                Database.Execute("UPDATE Lots SET Status = 'Не проданий' WHERE LotID = @lot", Database.P("@lot", lotId));
                return title + ": ставок не було - не продано.";
            }

            decimal maxAmount = Convert.ToDecimal(best.Rows[0]["Amount"]);
            int winnerId = Convert.ToInt32(best.Rows[0]["ParticipantID"]);
            string winnerName = best.Rows[0]["Name"].ToString();

            // резервну ціну не досягнуто - лот не продано
            if (maxAmount < reservePrice)
            {
                Database.Execute("UPDATE Lots SET Status = 'Не проданий' WHERE LotID = @lot", Database.P("@lot", lotId));
                return title + ": найвища ставка " + maxAmount.ToString("N0") +
                       " менша за резервну ціну " + reservePrice.ToString("N0") + " - не продано.";
            }

            // лот продано переможцю
            Database.Execute("UPDATE Lots SET Status = 'Проданий', WinnerID = @winner WHERE LotID = @lot",
                Database.P("@winner", winnerId),
                Database.P("@lot", lotId));
            return title + ": продано. Переможець - " + winnerName + ", ціна " + maxAmount.ToString("N0") + ".";
        }

        // Експорт результатів вибраного аукціону в Excel
        private void btnExportResults_Click(object sender, EventArgs e)
        {
            int auctionId = Database.GetSelectedId(dgvAuctions);
            if (auctionId == 0)
            {
                MessageBox.Show("Виберіть аукціон у таблиці.");
                return;
            }
            saveFileDialog.FileName = "Результати_аукціону.xlsx";
            if (saveFileDialog.ShowDialog() != DialogResult.OK)
                return;

            try
            {
                DataTable lots = Database.GetTable(
                    @"SELECT w.Title, l.StartPrice, l.ReservePrice, l.CurrentBid, l.Status,
                             CONCAT(p.FirstName, ' ', p.LastName) AS Winner
                      FROM Lots l
                      JOIN Artworks w ON w.ArtworkID = l.ArtworkID
                      LEFT JOIN Participants p ON p.ParticipantID = l.WinnerID
                      WHERE l.AuctionID = @auction
                      ORDER BY l.LotID",
                    Database.P("@auction", auctionId));

                using (XLWorkbook workbook = new XLWorkbook())
                {
                    IXLWorksheet sheet = workbook.Worksheets.Add("Результати");
                    sheet.Cell(1, 1).Value = "Результати аукціону: " + Database.GetCellText(dgvAuctions, "Назва");
                    sheet.Cell(1, 1).Style.Font.Bold = true;
                    sheet.Cell(1, 1).Style.Font.FontSize = 14;
                    sheet.Cell(2, 1).Value = "Статус аукціону: " + Database.GetCellText(dgvAuctions, "Статус");

                    string[] headers = { "№", "Твір", "Початкова ціна", "Резервна ціна", "Найвища ставка", "Статус", "Переможець" };
                    for (int i = 0; i < headers.Length; i++)
                        sheet.Cell(4, i + 1).Value = headers[i];
                    sheet.Range(4, 1, 4, headers.Length).Style.Font.Bold = true;
                    sheet.Range(4, 1, 4, headers.Length).Style.Fill.BackgroundColor = XLColor.LightGray;

                    int row = 5;
                    decimal total = 0;
                    int sold = 0;
                    foreach (DataRow lot in lots.Rows)
                    {
                        sheet.Cell(row, 1).Value = (double)(row - 4);
                        sheet.Cell(row, 2).Value = lot["Title"].ToString();
                        sheet.Cell(row, 3).Value = Convert.ToDouble(lot["StartPrice"]);
                        sheet.Cell(row, 4).Value = Convert.ToDouble(lot["ReservePrice"]);
                        if (lot["CurrentBid"] != DBNull.Value)
                            sheet.Cell(row, 5).Value = Convert.ToDouble(lot["CurrentBid"]);
                        sheet.Cell(row, 6).Value = lot["Status"].ToString();
                        sheet.Cell(row, 7).Value = lot["Winner"].ToString();

                        if (lot["Status"].ToString() == "Проданий")
                        {
                            sold++;
                            total += Convert.ToDecimal(lot["CurrentBid"]);
                        }
                        row++;
                    }

                    sheet.Cell(row + 1, 2).Value = "Продано лотів:";
                    sheet.Cell(row + 1, 3).Value = (double)sold;
                    sheet.Cell(row + 2, 2).Value = "Загальна сума продажів:";
                    sheet.Cell(row + 2, 3).Value = (double)total;
                    sheet.Range(5, 3, row + 2, 5).Style.NumberFormat.Format = "#,##0";

                    sheet.Columns().AdjustToContents();
                    workbook.SaveAs(saveFileDialog.FileName);
                }
                MessageBox.Show("Результати збережено у файл:\n" + saveFileDialog.FileName);
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // ===================== Лоти =====================

        private void cmbLotAuction_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadLots();
        }

        private void LoadLots()
        {
            int auctionId = Database.GetSelectedId(cmbLotAuction);
            if (auctionId == 0)
                return;
            try
            {
                dgvLots.DataSource = Database.GetTable(
                    @"SELECT l.LotID AS ID, l.ArtworkID, w.Title AS `Твір`, l.StartPrice AS `Початкова ціна`,
                             l.ReservePrice AS `Резервна ціна`, l.CurrentBid AS `Найвища ставка`,
                             l.Status AS `Статус`, CONCAT(p.FirstName, ' ', p.LastName) AS `Переможець`
                      FROM Lots l
                      JOIN Artworks w ON w.ArtworkID = l.ArtworkID
                      LEFT JOIN Participants p ON p.ParticipantID = l.WinnerID
                      WHERE l.AuctionID = @auction
                      ORDER BY l.LotID",
                    Database.P("@auction", auctionId));
                dgvLots.Columns["ArtworkID"].Visible = false;
                dgvLots.Columns["ID"].FillWeight = 30;
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void dgvLots_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvLots) == 0)
                return;
            cmbLotArtwork.SelectedValue = Convert.ToInt32(dgvLots.CurrentRow.Cells["ArtworkID"].Value);
            nudStartPrice.Value = Convert.ToDecimal(dgvLots.CurrentRow.Cells["Початкова ціна"].Value);
            nudReservePrice.Value = Convert.ToDecimal(dgvLots.CurrentRow.Cells["Резервна ціна"].Value);
        }

        private bool CheckPrices()
        {
            if (nudStartPrice.Value <= 0)
            {
                MessageBox.Show("Початкова ціна повинна бути більшою за нуль.");
                return false;
            }
            if (nudReservePrice.Value < nudStartPrice.Value)
            {
                MessageBox.Show("Резервна ціна не може бути меншою за початкову.");
                return false;
            }
            return true;
        }

        // кількість ставок за лотом
        private int CountBids(int lotId)
        {
            return Convert.ToInt32(Database.GetValue("SELECT COUNT(*) FROM Bids WHERE LotID = @lot",
                Database.P("@lot", lotId)));
        }

        private void btnAddLot_Click(object sender, EventArgs e)
        {
            int auctionId = Database.GetSelectedId(cmbLotAuction);
            int artworkId = Database.GetSelectedId(cmbLotArtwork);
            if (auctionId == 0 || artworkId == 0)
            {
                MessageBox.Show("Виберіть аукціон і мистецький твір.");
                return;
            }
            if (!CheckPrices())
                return;
            try
            {
                string status = Convert.ToString(Database.GetValue("SELECT Status FROM Auctions WHERE AuctionID = @id",
                    Database.P("@id", auctionId)));
                if (status == "Завершений")
                {
                    MessageBox.Show("До завершеного аукціону не можна додавати лоти.");
                    return;
                }

                // один твір не можна виставити у два активні лоти одночасно
                int active = Convert.ToInt32(Database.GetValue(
                    "SELECT COUNT(*) FROM Lots WHERE ArtworkID = @artwork AND Status = 'Активний'",
                    Database.P("@artwork", artworkId)));
                if (active > 0)
                {
                    MessageBox.Show("Цей твір уже виставлено в іншому активному лоті.");
                    return;
                }

                Database.Execute(
                    @"INSERT INTO Lots (AuctionID, ArtworkID, StartPrice, ReservePrice, Status)
                      VALUES (@auction, @artwork, @start, @reserve, 'Активний')",
                    Database.P("@auction", auctionId),
                    Database.P("@artwork", artworkId),
                    Database.P("@start", nudStartPrice.Value),
                    Database.P("@reserve", nudReservePrice.Value));
                LoadLots();
                MessageBox.Show("Лот додано.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdateLot_Click(object sender, EventArgs e)
        {
            int lotId = Database.GetSelectedId(dgvLots);
            if (lotId == 0)
            {
                MessageBox.Show("Виберіть лот у таблиці.");
                return;
            }
            if (!CheckPrices())
                return;
            try
            {
                if (CountBids(lotId) > 0)
                {
                    MessageBox.Show("За лотом уже є ставки - змінювати ціни не можна.");
                    return;
                }
                Database.Execute("UPDATE Lots SET StartPrice = @start, ReservePrice = @reserve WHERE LotID = @lot",
                    Database.P("@start", nudStartPrice.Value),
                    Database.P("@reserve", nudReservePrice.Value),
                    Database.P("@lot", lotId));
                LoadLots();
                MessageBox.Show("Ціни змінено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDeleteLot_Click(object sender, EventArgs e)
        {
            int lotId = Database.GetSelectedId(dgvLots);
            if (lotId == 0)
            {
                MessageBox.Show("Виберіть лот у таблиці.");
                return;
            }
            try
            {
                if (CountBids(lotId) > 0)
                {
                    MessageBox.Show("За лотом уже є ставки - видалити його не можна.");
                    return;
                }
                if (MessageBox.Show("Видалити вибраний лот?", "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                    return;
                Database.Execute("DELETE FROM Lots WHERE LotID = @lot", Database.P("@lot", lotId));
                LoadLots();
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }
    }
}
