@echo off
echo ============================================================
echo  DermaClinic Information System - Build Script
echo  Activity 6: Primary Transactions + Report Generation
echo ============================================================

set CSC=C:\Windows\Microsoft.NET\Framework\v4.0.30319\csc.exe
set MYSQL_DLL=C:\Program Files (x86)\MySQL\MySQL Connector NET 9.6\MySql.Data.dll
set EPPLUS_DLL=.\EPPlus.dll

echo.
echo [1/3] Compiling...

"%CSC%" /nologo /t:winexe /out:InfoSystem.exe ^
    Program.cs ^
    DatabaseHelper.cs ^
    LoginForm.cs ^
    PasswordRecoveryForm.cs ^
    AboutForm.cs ^
    DashboardForm.cs ^
    UserManagementForm.cs ^
    ReportGeneratorForm.cs ^
    PatientRegistrationForm.cs ^
    AppointmentBookingForm.cs ^
    ConsultationRecordForm.cs ^
    PatientReportForm.cs ^
    AppointmentReportForm.cs ^
    ConsultationReportForm.cs ^
    ExcelExporter.cs ^
    /reference:System.Windows.Forms.dll ^
    /reference:System.Drawing.dll ^
    /reference:System.Data.dll ^
    /reference:System.dll ^
    /reference:System.Core.dll ^
    /reference:"%MYSQL_DLL%" ^
    /reference:"%EPPLUS_DLL%"

if %errorlevel% neq 0 (
    echo.
    echo [ERROR] Compilation failed. See errors above.
    pause
    exit /b %errorlevel%
)

echo [2/3] Copying runtime DLLs...
copy /Y "%MYSQL_DLL%" MySql.Data.dll >nul 2>&1
copy /Y "%EPPLUS_DLL%" EPPlus.dll    >nul 2>&1
if exist clinic_logo.png (
    echo          clinic_logo.png found - OK
) else (
    echo [WARN] clinic_logo.png not found - logo will be skipped in reports
)

echo [3/3] Build successful!
echo.
echo Running InfoSystem...
echo.
InfoSystem.exe
pause
