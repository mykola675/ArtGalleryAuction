using System;
using System.Windows.Forms;

namespace ArtGalleryAuction
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // одразу перевіряємо, чи працює MySQL у XAMPP
            string error = Database.TestConnection();
            if (error != "")
            {
                MessageBox.Show("Не вдалося підключитися до бази даних artgallery_db.\n\n" +
                                "Перевірте, що в XAMPP запущено MySQL і файл database.sql імпортовано.\n\n" +
                                "Помилка: " + error,
                    "Підключення до бази", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                lblStats.Text = "Немає підключення до бази даних.";
                return;
            }
            ShowStatistics();
        }

        // Коротка статистика на головній формі
        private void ShowStatistics()
        {
            try
            {
                lblStats.Text =
                    "Мистецьких творів: " + Database.GetValue("SELECT COUNT(*) FROM Artworks") + "\n" +
                    "Художників: " + Database.GetValue("SELECT COUNT(*) FROM Artists") + "\n" +
                    "Активних аукціонів: " + Database.GetValue("SELECT COUNT(*) FROM Auctions WHERE Status = 'Активний'") + "\n" +
                    "Активних лотів: " + Database.GetValue("SELECT COUNT(*) FROM Lots WHERE Status = 'Активний'") + "\n" +
                    "Учасників: " + Database.GetValue("SELECT COUNT(*) FROM Participants") + "\n" +
                    "Виставок: " + Database.GetValue("SELECT COUNT(*) FROM Exhibitions");
            }
            catch (Exception ex)
            {
                lblStats.Text = "Не вдалося отримати дані: " + ex.Message;
            }
        }

        // Відкриває вікно розділу і після його закриття оновлює статистику
        private void OpenSection(Form form)
        {
            form.ShowDialog(this);
            form.Dispose();
            ShowStatistics();
        }

        private void btnArtworks_Click(object sender, EventArgs e)
        {
            OpenSection(new ArtworkForm());
        }

        private void btnArtists_Click(object sender, EventArgs e)
        {
            OpenSection(new ArtistForm());
        }

        private void btnAuctions_Click(object sender, EventArgs e)
        {
            OpenSection(new AuctionForm());
        }

        private void btnParticipants_Click(object sender, EventArgs e)
        {
            OpenSection(new ParticipantForm());
        }

        private void btnExhibitions_Click(object sender, EventArgs e)
        {
            OpenSection(new ExhibitionForm());
        }

        // Пункти меню роблять те саме, що й кнопки
        private void miArtworks_Click(object sender, EventArgs e)
        {
            btnArtworks_Click(sender, e);
        }

        private void miArtists_Click(object sender, EventArgs e)
        {
            btnArtists_Click(sender, e);
        }

        private void miAuctions_Click(object sender, EventArgs e)
        {
            btnAuctions_Click(sender, e);
        }

        private void miParticipants_Click(object sender, EventArgs e)
        {
            btnParticipants_Click(sender, e);
        }

        private void miExhibitions_Click(object sender, EventArgs e)
        {
            btnExhibitions_Click(sender, e);
        }

        private void miExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void miAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show("ArtGallery & Auction\n\n" +
                            "Курсовий проєкт: інформаційна система художньої галереї та аукціонів.\n" +
                            "C#, Windows Forms, MySQL (XAMPP), MySql.Data, ClosedXML.",
                "Про програму", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
