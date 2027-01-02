using System;
using System.IO;

namespace QuanLy.Data
{
    public static class DatabaseConfig
    {
        public static string DbPath =>
            Path.Combine(
                Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData),
                "QuanLy",
                "petspa.db");

        public static string ConnectionString =>
            $"Data Source={DbPath}";
    }
}