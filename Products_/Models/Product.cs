using System;

namespace Products_.Models;

public class Product
{
    public Guid Id { get; set; } = Guid.CreateVersion7();
    public required string Name { get; set; } = string.Empty;
    public required decimal Price { get; set; }
    public bool IsDeleted { get; set; } = false;

    public string ShortId => Id.ToString("N")[..8];
}