using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Northwind.Ef.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Базова (baseline) міграція для Database First: таблиці вже існують у БД Northwind,
            // тому створення таблиць не виконується; міграція лише фіксує поточний стан моделі в __EFMigrationsHistory.
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Відкат базової міграції нічого не змінює (таблиці належать вихідній БД).
        }
    }
}
