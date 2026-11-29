using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Session3.Model;

public partial class Product
{
    public int ProductId { get; set; }

    public string ProductName { get; set; } = null!;

    public string Category { get; set; } = null!;

    public decimal Price { get; set; }

    public decimal Cost { get; set; }

    public string? Description { get; set; }

    public bool Seasonal { get; set; }

    public bool Active { get; set; }

    public DateTime IntroducedDate { get; set; }

    public string? Ingredients { get; set; }

    [JsonIgnore]
    public virtual ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
