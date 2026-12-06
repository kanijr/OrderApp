using System.ComponentModel.DataAnnotations;

namespace Web.Contracts;

[ValidatableType]
public sealed class SaveOrderModel
{
  [Required(ErrorMessage = "ID покупця обов'язковий.")]
  public string CustomerId { get; set; } = "";

  public List<SaveOrderLineModel> Lines { get; set; } = [];
}

public sealed class SaveOrderLineModel
{
  [Required(ErrorMessage = "ID товару обов'язковий.")]
  public string ProductId { get; set; } = "";

  [Required(ErrorMessage = "Назва товару обов'язкова.")]
  public string Name { get; set; } = "";

  [Range(typeof(decimal), "0",
      "79228162514264337593543950335",
      ErrorMessage = "Ціна не може бути від'ємною.")]
  public decimal Price { get; set; }

  [Range(1, int.MaxValue,
      ErrorMessage = "Кількість повинна бути більшою за нуль.")]
  public int Quantity { get; set; } = 1;
}