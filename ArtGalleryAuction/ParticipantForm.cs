using System;
using System.Data;
using System.Windows.Forms;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Учасники аукціонів (вкладка «Учасники») і ставки (вкладка «Ставки»).
    /// </summary>
    public partial class ParticipantForm : Form
    {
        public ParticipantForm()
        {
            InitializeComponent();
        }

        private void ParticipantForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadParticipants();
                Database.FillComboBox(cmbBidLot,
                    @"SELECT l.LotID AS ID, CONCAT(a.Title, ' — ', w.Title, ' (', l.Status, ')') AS Name
                      FROM Lots l
                      JOIN Auctions a ON a.AuctionID = l.AuctionID
                      JOIN Artworks w ON w.ArtworkID = l.ArtworkID
                      ORDER BY a.StartDate DESC, l.LotID");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // ===================== Учасники =====================

        private void LoadParticipants()
        {
            try
            {
                dgvParticipants.DataSource = Database.GetTable(
                    @"SELECT ParticipantID AS ID, FirstName AS `Ім’я`, LastName AS `Прізвище`,
                             Phone AS `Телефон`, Email AS `Email`
                      FROM Participants ORDER BY LastName, FirstName");
                dgvParticipants.Columns["ID"].FillWeight = 30;

                // список учасників для вкладки «Ставки»
                Database.FillComboBox(cmbBidParticipant,
                    "SELECT ParticipantID AS ID, CONCAT(LastName, ' ', FirstName) AS Name FROM Participants ORDER BY LastName");
                cmbBidParticipant.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void dgvParticipants_SelectionChanged(object sender, EventArgs e)
        {
            if (Database.GetSelectedId(dgvParticipants) == 0)
                return;
            txtFirstName.Text = Database.GetCellText(dgvParticipants, "Ім’я");
            txtLastName.Text = Database.GetCellText(dgvParticipants, "Прізвище");
            txtPhone.Text = Database.GetCellText(dgvParticipants, "Телефон");
            txtEmail.Text = Database.GetCellText(dgvParticipants, "Email");
        }

        // проста перевірка введених даних
        private bool CheckInput()
        {
            if (txtFirstName.Text.Trim() == "" || txtLastName.Text.Trim() == "")
            {
                MessageBox.Show("Введіть ім'я та прізвище учасника.");
                return false;
            }

            // у телефоні мають бути цифри (не менше 6); дозволені також +, пробіли, дужки і дефіси
            int digits = 0;
            foreach (char c in txtPhone.Text)
            {
                if (char.IsDigit(c))
                    digits++;
                else if (c != '+' && c != ' ' && c != '-' && c != '(' && c != ')')
                {
                    MessageBox.Show("Телефон може містити лише цифри, пробіли та символи + - ( ).");
                    return false;
                }
            }
            if (digits < 6)
            {
                MessageBox.Show("Введіть правильний номер телефону.");
                return false;
            }

            string email = txtEmail.Text.Trim();
            if (!email.Contains("@") || !email.Contains(".") || email.Contains(" "))
            {
                MessageBox.Show("Введіть правильну електронну пошту.");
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
                    @"INSERT INTO Participants (FirstName, LastName, Phone, Email)
                      VALUES (@first, @last, @phone, @email)",
                    Database.P("@first", txtFirstName.Text.Trim()),
                    Database.P("@last", txtLastName.Text.Trim()),
                    Database.P("@phone", txtPhone.Text.Trim()),
                    Database.P("@email", txtEmail.Text.Trim()));
                LoadParticipants();
                MessageBox.Show("Учасника зареєстровано.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvParticipants);
            if (id == 0)
            {
                MessageBox.Show("Виберіть учасника в таблиці.");
                return;
            }
            if (!CheckInput())
                return;
            try
            {
                Database.Execute(
                    @"UPDATE Participants SET FirstName = @first, LastName = @last, Phone = @phone, Email = @email
                      WHERE ParticipantID = @id",
                    Database.P("@first", txtFirstName.Text.Trim()),
                    Database.P("@last", txtLastName.Text.Trim()),
                    Database.P("@phone", txtPhone.Text.Trim()),
                    Database.P("@email", txtEmail.Text.Trim()),
                    Database.P("@id", id));
                LoadParticipants();
                MessageBox.Show("Зміни збережено.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Database.GetSelectedId(dgvParticipants);
            if (id == 0)
            {
                MessageBox.Show("Виберіть учасника в таблиці.");
                return;
            }
            if (MessageBox.Show("Видалити вибраного учасника?", "Підтвердження", MessageBoxButtons.YesNo) != DialogResult.Yes)
                return;
            try
            {
                // учасника, який робив ставки, MySQL не дасть видалити (зовнішній ключ)
                Database.Execute("DELETE FROM Participants WHERE ParticipantID = @id", Database.P("@id", id));
                LoadParticipants();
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
            txtFirstName.Clear();
            txtLastName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
        }

        // ===================== Ставки =====================

        private void cmbBidLot_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShowLot();
        }

        // показує інформацію про вибраний лот і всі його ставки
        private void ShowLot()
        {
            int lotId = Database.GetSelectedId(cmbBidLot);
            if (lotId == 0)
                return;
            try
            {
                DataTable lot = Database.GetTable(
                    @"SELECT l.StartPrice, l.ReservePrice, l.CurrentBid, l.Status, a.Status AS AuctionStatus, a.EndDate
                      FROM Lots l JOIN Auctions a ON a.AuctionID = l.AuctionID
                      WHERE l.LotID = @lot",
                    Database.P("@lot", lotId));
                if (lot.Rows.Count == 0)
                    return;
                DataRow row = lot.Rows[0];

                decimal startPrice = Convert.ToDecimal(row["StartPrice"]);
                decimal currentBid = 0;
                if (row["CurrentBid"] != DBNull.Value)
                    currentBid = Convert.ToDecimal(row["CurrentBid"]);
                DateTime endDate = (DateTime)row["EndDate"];

                lblLotInfo.Text =
                    "Початкова ціна: " + startPrice.ToString("N0") + "\n" +
                    "Резервна ціна: " + Convert.ToDecimal(row["ReservePrice"]).ToString("N0") + "\n" +
                    "Поточна найвища ставка: " + (currentBid == 0 ? "немає" : currentBid.ToString("N0")) + "\n" +
                    "Статус лота: " + row["Status"] + "\n" +
                    "Аукціон: " + row["AuctionStatus"] + ", до " + endDate.ToString("dd.MM.yyyy");

                // підказка: мінімальна сума наступної ставки
                decimal nextBid = Math.Max(startPrice, currentBid) + 1000;
                if (nextBid <= nudAmount.Maximum)
                    nudAmount.Value = nextBid;

                dgvBids.DataSource = Database.GetTable(
                    @"SELECT CONCAT(p.LastName, ' ', p.FirstName) AS `Учасник`, b.Amount AS `Сума`,
                             b.BidTime AS `Дата і час`
                      FROM Bids b JOIN Participants p ON p.ParticipantID = b.ParticipantID
                      WHERE b.LotID = @lot
                      ORDER BY b.Amount DESC",
                    Database.P("@lot", lotId));
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }

        // Нова ставка з перевіркою правил аукціону
        private void btnPlaceBid_Click(object sender, EventArgs e)
        {
            int lotId = Database.GetSelectedId(cmbBidLot);
            int participantId = Database.GetSelectedId(cmbBidParticipant);
            decimal amount = nudAmount.Value;

            if (lotId == 0)
            {
                MessageBox.Show("Виберіть лот.");
                return;
            }
            if (participantId == 0)
            {
                MessageBox.Show("Виберіть учасника.");
                return;
            }

            try
            {
                // дані лота читаємо з бази заново
                DataTable lot = Database.GetTable(
                    @"SELECT l.StartPrice, l.CurrentBid, l.Status, a.Status AS AuctionStatus, a.EndDate
                      FROM Lots l JOIN Auctions a ON a.AuctionID = l.AuctionID
                      WHERE l.LotID = @lot",
                    Database.P("@lot", lotId));
                if (lot.Rows.Count == 0)
                    return;
                DataRow row = lot.Rows[0];

                decimal startPrice = Convert.ToDecimal(row["StartPrice"]);
                decimal currentBid = 0;
                if (row["CurrentBid"] != DBNull.Value)
                    currentBid = Convert.ToDecimal(row["CurrentBid"]);
                DateTime endDate = (DateTime)row["EndDate"];

                // правило 3: не можна ставити на завершеному аукціоні
                if (row["AuctionStatus"].ToString() == "Завершений" || endDate < DateTime.Today)
                {
                    MessageBox.Show("Аукціон завершено. Ставки більше не приймаються.");
                    return;
                }
                if (row["Status"].ToString() != "Активний")
                {
                    MessageBox.Show("Торги за цим лотом уже завершено.");
                    return;
                }
                // правило 1: ставка більша за початкову ціну
                if (amount <= startPrice)
                {
                    MessageBox.Show("Ставка повинна бути більшою за початкову ціну (" + startPrice.ToString("N0") + ").");
                    return;
                }
                // правило 2: ставка більша за поточну найвищу ставку
                if (amount <= currentBid)
                {
                    MessageBox.Show("Ставка повинна бути більшою за поточну найвищу ставку (" + currentBid.ToString("N0") + ").");
                    return;
                }

                // зберігаємо ставку і оновлюємо найвищу ставку лота
                Database.Execute(
                    "INSERT INTO Bids (LotID, ParticipantID, Amount, BidTime) VALUES (@lot, @participant, @amount, @time)",
                    Database.P("@lot", lotId),
                    Database.P("@participant", participantId),
                    Database.P("@amount", amount),
                    Database.P("@time", DateTime.Now));
                Database.Execute("UPDATE Lots SET CurrentBid = @amount WHERE LotID = @lot",
                    Database.P("@amount", amount),
                    Database.P("@lot", lotId));

                ShowLot();
                MessageBox.Show("Ставку " + amount.ToString("N0") + " прийнято.");
            }
            catch (Exception ex)
            {
                Database.ShowError(ex);
            }
        }
    }
}
