namespace KakeForm
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
		static void Main()
		{
			Application.ThreadException += (s, e) => {
				MessageBox.Show($"UI Error: {e.Exception.Message}", "Error");
			};
			AppDomain.CurrentDomain.UnhandledException += (s, e) => {
				MessageBox.Show($"Fatal: {e.ExceptionObject}", "Crash");
			};
			Application.Run(new Form1());
		}
	}
}