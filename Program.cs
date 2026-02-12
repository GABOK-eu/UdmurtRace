using MySql.Data.MySqlClient;

namespace lr3
{
    internal static class Program
    {

        [STAThread]
        static void Main()
        {
            string connString = "server=localhost;database=UR;user=root;password=;port=3306";
            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                try
                {
                    conn.Open();
                    ApplicationConfiguration.Initialize();
                    Application.Run(new MainForm(conn));
                }
                catch (Exception ex) { MessageBox.Show(ex.Message); }

            }
        }
    }
}