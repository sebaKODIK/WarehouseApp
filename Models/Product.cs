using System.ComponentModel.DataAnnotations;

namespace WarehouseApp.Models;

/// <summary>
/// Класс Product представляет товар на складе
/// </summary>
public class Product
{
    /// <summary>
    /// Уникальный идентификатор товара (первичный ключ в БД)
    /// </summary>
    [Key]  // Атрибут указывает, что это первичный ключ
    public int Id { get; set; }

    /// <summary>
    /// Артикул товара - уникальный код для идентификации
    /// </summary>
    [Required(ErrorMessage = "Введите артикул товара")]  // Поле обязательно для заполнения
    [Display(Name = "Артикул")]
    public string SKU { get; set; } = string.Empty;  // string.Empty - пустая строка по умолчанию

    /// <summary>
    /// Название товара
    /// </summary>
    [Required(ErrorMessage = "Введите название товара")]
    [Display(Name = "Название")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Штрих-код товара (уникальный, используется для сканирования)
    /// </summary>
    [Required(ErrorMessage = "Введите штрих-код")]
    [Display(Name = "Штрих-код")]
    public string Barcode { get; set; } = string.Empty;

    /// <summary>
    /// Категория товара (Электроника, Периферия, и т.д.)
    /// </summary>
    [Display(Name = "Категория")]
    public string? Category { get; set; } = "Общая";  // ? означает что поле может быть null

    /// <summary>
    /// Цена товара в рублях
    /// </summary>
    [Display(Name = "Цена")]
    [DataType(DataType.Currency)]  // Указывает формат валюты
    public decimal Price { get; set; }

    /// <summary>
    /// Количество товара на складе
    /// </summary>
    [Display(Name = "Количество на складе")]
    public int Quantity { get; set; }

    /// <summary>
    /// Минимальный остаток - при достижении этого значения система предупреждает
    /// </summary>
    [Display(Name = "Минимальный остаток")]
    public int MinStock { get; set; } = 10;  // = 10 означает значение по умолчанию

    /// <summary>
    /// Дата создания/добавления товара
    /// </summary>
    [Display(Name = "Дата создания")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;  // Автоматически заполняется текущей датой

    /// <summary>
    /// Вычисляемое свойство - показывает, нужно ли пополнить запасы
    /// Это свойство НЕ сохраняется в базу данных
    /// </summary>
    [Display(Name = "Низкий остаток")]
    public bool IsLowStock => Quantity <= MinStock;  // => означает "возвращает значение"
}