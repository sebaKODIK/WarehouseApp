using System.ComponentModel.DataAnnotations;

namespace WarehouseApp.Models;

/// <summary>
/// Класс User - пользователи системы (сотрудники склада)
/// </summary>
public class User
{
    /// <summary>
    /// Уникальный идентификатор пользователя
    /// </summary>
    [Key]
    public int Id { get; set; }

    /// <summary>
    /// Логин пользователя для входа в систему
    /// </summary>
    [Required(ErrorMessage = "Введите логин")]
    [MinLength(3, ErrorMessage = "Логин должен быть не менее 3 символов")]
    [MaxLength(50, ErrorMessage = "Логин не более 50 символов")]
    [Display(Name = "Логин")]
    public string Username { get; set; } = string.Empty;

    /// <summary>
    /// Хэш пароля (никогда не храним пароль в открытом виде!)
    /// </summary>
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>
    /// Полное имя сотрудника
    /// </summary>
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    /// <summary>
    /// Роль: "Администратор" (полный доступ) или "Сотрудник" (ограниченный)
    /// </summary>
    [Display(Name = "Роль")]
    public string Role { get; set; } = "Сотрудник";

    /// <summary>
    /// Активна ли учетная запись
    /// </summary>
    [Display(Name = "Активен")]
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Дата регистрации
    /// </summary>
    [Display(Name = "Дата регистрации")]
    public DateTime CreatedAt { get; set; } = DateTime.Now;
}