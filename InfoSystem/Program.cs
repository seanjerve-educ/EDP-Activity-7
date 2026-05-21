using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;

namespace InfoSystem
{
    static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            // Application entry point
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            if (args.Length > 0 && args[0] == "--capture")
            {
                Console.WriteLine("Capturing screenshots of forms...");
                CaptureScreenshots();
            }
            else
            {
                Console.WriteLine("Running Application directly...");
                Application.Run(new LoginForm());
            }
        }

        static void CaptureScreenshots()
        {
            try
            {
                if (!Directory.Exists("Screenshots"))
                    Directory.CreateDirectory("Screenshots");

                CaptureForm(new LoginForm(),               "Screenshots\\01_LoginForm.png");
                CaptureForm(new PasswordRecoveryForm(),    "Screenshots\\02_PasswordRecoveryForm.png");
                CaptureForm(new AboutForm(),               "Screenshots\\03_AboutForm.png");
                CaptureForm(new DashboardForm(),           "Screenshots\\04_DashboardForm.png");
                CaptureForm(new UserManagementForm(),      "Screenshots\\05_UserManagementForm.png");
                CaptureForm(new PatientRegistrationForm(), "Screenshots\\06_PatientRegistrationForm.png");
                CaptureForm(new AppointmentBookingForm(),  "Screenshots\\07_AppointmentBookingForm.png");
                CaptureForm(new ConsultationRecordForm(),  "Screenshots\\08_ConsultationRecordForm.png");
                CaptureForm(new ReportGeneratorForm(),     "Screenshots\\09_ReportGeneratorForm.png");
                CaptureForm(new PatientReportForm(),       "Screenshots\\10_PatientReportForm.png");
                CaptureForm(new AppointmentReportForm(),   "Screenshots\\11_AppointmentReportForm.png");
                CaptureForm(new ConsultationReportForm(),  "Screenshots\\12_ConsultationReportForm.png");

                GenerateHTML();
                Console.WriteLine("Successfully captured all screens and generated ScreenshotsPDF.html!");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error capturing screenshots: " + ex.Message);
            }
        }

        static void CaptureForm(Form form, string filename)
        {
            form.StartPosition = FormStartPosition.Manual;
            form.Location = new Point(-20000, -20000);
            form.Show();
            
            for (int i = 0; i < 10; i++)
            {
                Application.DoEvents();
                System.Threading.Thread.Sleep(10);
            }
            
            Bitmap bmp = new Bitmap(form.Width, form.Height);
            form.DrawToBitmap(bmp, new Rectangle(0, 0, form.Width, form.Height));
            bmp.Save(filename, System.Drawing.Imaging.ImageFormat.Png);
            
            form.Close();
        }

        static void GenerateHTML()
        {
            string html = "<html><head><title>DermaClinic Information System - All Screens</title><style>body { font-family: 'Segoe UI', sans-serif; background: #f8fafc; text-align: center; padding: 20px; } img { border: 1px solid #e2e8f0; margin-bottom: 30px; max-width: 90%; box-shadow: 0 4px 16px rgba(0,0,0,0.12); border-radius: 8px; } h2 { color: #0f172a; margin-top: 50px; font-size: 18px; } h1 { color: #0f172a; } .badge { display: inline-block; background: #0ea5e9; color: white; padding: 4px 12px; border-radius: 20px; font-size: 13px; margin-bottom: 6px; }</style></head><body>";
            html += "<h1>DermaClinic Information System</h1><p style='color:#64748b'>Activity 6 — Primary Transactions &amp; Report Generation</p>";

            string[] files  = { "01_LoginForm.png", "02_PasswordRecoveryForm.png", "03_AboutForm.png", "04_DashboardForm.png", "05_UserManagementForm.png", "06_PatientRegistrationForm.png", "07_AppointmentBookingForm.png", "08_ConsultationRecordForm.png", "09_ReportGeneratorForm.png", "10_PatientReportForm.png", "11_AppointmentReportForm.png", "12_ConsultationReportForm.png" };
            string[] titles = { "1. Login Form", "2. Password Recovery", "3. About Program", "4. Dashboard", "5. User Management (Activity 5)", "6. Patient Registration (Transaction 1)", "7. Appointment Booking (Transaction 2)", "8. Consultation Records (Transaction 3)", "9. Report Generator", "10. Patient Report + Excel Export", "11. Appointment Report + Excel Export", "12. Consultation Report + Excel Export" };

            for (int i = 0; i < files.Length; i++)
            {
                html += "<h2>" + titles[i] + "</h2>";
                html += "<img src='Screenshots/" + files[i] + "' /><br/>";
            }
            html += "</body></html>";
            File.WriteAllText("ScreenshotsPDF.html", html);
        }
    }
}
