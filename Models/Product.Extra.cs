namespace Northwind.Ef.Models;

// Зміна моделі (завдання 3): нова колонка в таблиці Products. Product — partial-клас,
// тому розширення винесено в окремий файл і не буде перезаписано при повторному скафолдингу.
public partial class Product
{
    /// <summary>Штрихкод товару (нова необов'язкова колонка, до 20 символів).</summary>
    public string? Barcode { get; set; }
}
