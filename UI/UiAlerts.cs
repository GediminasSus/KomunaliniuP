namespace KomunaliniuP.UI
{
    public static class UiAlerts
    {
        public static void Error(string message)
        {
            MessageBox.Show(message, "Klaida",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Informacija",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
