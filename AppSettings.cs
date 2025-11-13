namespace SalesSystemApp
{
    public static class AppSettings
    {
        // =========================================================================
        // هذا هو المكان المركزي والوحيد لجملة الاتصال بقاعدة البيانات
        // !!! قم بتعديل هذا السطر ليطابق اسم الخادم الصحيح لديك !!!
        // =========================================================================
        public static string ConnectionString { get; } = "Server=DESKTOP-CKO3JLL\\SQLEXPRESS;Database=SalesSystemDB;Integrated Security=True;TrustServerCertificate=True;";
    }
}