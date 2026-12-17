ANBAR İDARƏETMƏ SİSTEMİ (C# WinForms, SQL-siz, JSON ilə)

İşə salmaq:
1) Visual Studio 2022 -> File -> Open -> Project -> AnbarSistemi.csproj
   (.NET 8 SDK lazımdır). Və ya terminalda: dotnet run
2) Giriş məlumatları:
   admin    / admin123  (silmək hüququ var)
   anbardar / 1234
3) Məlumatlar data.json faylında saxlanılır (exe-nin yanında avtomatik yaranır).

Fayllar:
Models/Models.cs      - Product, StockMovement, User
Data/DataStore.cs     - JSON oxu/yaz, mədaxil/məxaric məntiqi, parol hash
Forms/frmLogin.cs     - giriş
Forms/frmMain.cs      - yan menyu + əsas pəncərə
Forms/frmDashboard.cs - ana səhifə (statistika kartları)
Forms/UI.cs           - rənglər və hazır dizayn elementləri
Forms/frmProducts.cs  - məhsul CRUD + axtarış
Forms/frmCatalog.cs   - kataloq: şəkilli kartlar, kateqoriyalar üzrə düymələr
Forms/frmStock.cs     - mədaxil / məxaric
Forms/frmReports.cs   - qalıq, az qalan, hərəkət hesabatı + CSV export

Şəkillər exe-nin yanında Images qovluğuna kopyalanır (data.json-da yalnız fayl adı saxlanılır).
