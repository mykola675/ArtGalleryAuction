using System;
using System.Configuration;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ArtGalleryAuction
{
    /// <summary>
    /// Робота з базою даних MySQL. Усі форми виконують запити через ці методи.
    /// </summary>
    public static class Database
    {
        // Рядок підключення береться з файлу App.config (ключ "ArtGalleryDb")
        private static string GetConnectionString()
        {
            ConnectionStringSettings setting = ConfigurationManager.ConnectionStrings["ArtGalleryDb"];
            if (setting != null)
                return setting.ConnectionString;

            // якщо App.config не знайдено - стандартні налаштування XAMPP
            return "server=localhost;port=3306;database=artgallery_db;uid=root;pwd=;charset=utf8mb4;";
        }

        // Створює параметр запиту. Значення null записується в базу як NULL.
        public static MySqlParameter P(string name, object value)
        {
            if (value == null)
                value = DBNull.Value;
            return new MySqlParameter(name, value);
        }

        // SELECT: повертає таблицю з результатом
        public static DataTable GetTable(string sql, params MySqlParameter[] parameters)
        {
            DataTable table = new DataTable();
            using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
            {
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddRange(parameters);
                MySqlDataAdapter adapter = new MySqlDataAdapter(command);
                adapter.Fill(table);
            }
            return table;
        }

        // INSERT, UPDATE, DELETE: повертає кількість змінених рядків
        public static int Execute(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddRange(parameters);
                return command.ExecuteNonQuery();
            }
        }

        // Повертає одне значення (наприклад, COUNT або MAX)
        public static object GetValue(string sql, params MySqlParameter[] parameters)
        {
            using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
            {
                connection.Open();
                MySqlCommand command = new MySqlCommand(sql, connection);
                command.Parameters.AddRange(parameters);
                return command.ExecuteScalar();
            }
        }

        // Перевірка підключення: повертає порожній рядок або текст помилки
        public static string TestConnection()
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(GetConnectionString()))
                {
                    connection.Open();
                }
                return "";
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        // Заповнює ComboBox. Запит повинен повертати стовпці ID і Name.
        public static void FillComboBox(ComboBox comboBox, string sql)
        {
            comboBox.DisplayMember = "Name";
            comboBox.ValueMember = "ID";
            comboBox.DataSource = GetTable(sql);
        }

        // ID вибраного елемента ComboBox (0, якщо нічого не вибрано)
        public static int GetSelectedId(ComboBox comboBox)
        {
            if (comboBox.SelectedValue == null || comboBox.SelectedValue is DataRowView)
                return 0;
            return Convert.ToInt32(comboBox.SelectedValue);
        }

        // ID вибраного рядка таблиці зі стовпця "ID" (0, якщо рядок не вибрано)
        public static int GetSelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null || !grid.Columns.Contains("ID"))
                return 0;
            object value = grid.CurrentRow.Cells["ID"].Value;
            if (value == null || value == DBNull.Value)
                return 0;
            return Convert.ToInt32(value);
        }

        // Значення клітинки вибраного рядка як текст
        public static string GetCellText(DataGridView grid, string column)
        {
            if (grid.CurrentRow == null)
                return "";
            object value = grid.CurrentRow.Cells[column].Value;
            if (value == null || value == DBNull.Value)
                return "";
            return value.ToString();
        }

        // Зрозуміле повідомлення про помилку
        public static void ShowError(Exception ex)
        {
            string message = ex.Message;
            MySqlException mysqlError = ex as MySqlException;

            // 1451 - запис використовується в іншій таблиці (спрацював зовнішній ключ)
            if (mysqlError != null && mysqlError.Number == 1451)
                message = "Цей запис не можна видалити, бо він використовується в інших таблицях.";
            else if (message.Contains("max_allowed_packet"))
                message = "Зображення завелике для налаштувань MySQL. Збільште max_allowed_packet у my.ini (див. README).";

            MessageBox.Show(message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
