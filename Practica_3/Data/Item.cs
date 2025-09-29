using System;
using System.Collections.Generic;

namespace Practica_3.Data;

public partial class Item
{
    public int IdItem { get; set; }

    public string? Name { get; set; }

    public string? Price { get; set; }

    public string? Description { get; set; }

    public virtual ICollection<Basket> Baskets { get; set; } = new List<Basket>();
}
