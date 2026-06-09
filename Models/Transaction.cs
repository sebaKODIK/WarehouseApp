using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WarehouseApp.Models;

/// <summary>
/// Класс Transaction хранит историю всех складских операций
/// </summary>
public class Transaction
{
    /// <summary>
    /// Уникальный номер операции
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// ID товара, с которым произведена операция
    /// Внешний ключ, ссылается на Product.Id
    /// </summary>
    [Required]
    [ForeignKey("Product")]  // Указывает, что это внешний ключ
    [Display(Name = "ID товара")]
    public int ProductId { get; set; }

    /// <summary>
    /// Тип операции: "ПРИХОД" или "ОТГРУЗКА"
    /// </summary>
    [Required]
    [Display(Name = "Тип операции")]
    public string Type { get; set; } = string.Empty;

    /// <summary>
    /// Количество товара в операции
    /// </summary>
    [Required]
    [Range(1, 1000000, ErrorMessage = "Количество должно быть от 1 до 1 000 000")]
    [Display(Name = "Количество")]
    public int Quantity { get; set; }

    /// <summary>
    /// Цена за единицу на момент операции
    /// </summary>
    [Required]
    [DataType(DataType.Currency)]
    [Display(Name = "Цена за ед.")]
    public decimal Price { get; set; }

    /// <summary>
    /// Комментарий к операции (опционально)
    /// </summary>
    [Display(Name = "Комментарий")]
    public string? Comment { get; set; }

    /// <summary>
    /// Дата и время совершения операции
    /// </summary>
    [Required]
    [Display(Name = "Дата операции")]
    public DateTime Date { get; set; } = DateTime.Now;

    /// <summary>
    /// Кто выполнил операцию (логин сотрудника)
    /// </summary>
    [Display(Name = "Оператор")]
    public string? Operator { get; set; }

    /// <summary>
    /// Вычисляемое свойство: общая сумма операции
    /// </summary>
    [NotMapped]  // Это свойство НЕ сохраняется в базу данных
    [Display(Name = "Сумма")]
    public decimal TotalAmount => Quantity * Price;
}