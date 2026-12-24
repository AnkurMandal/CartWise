namespace CartWise.Api.Entities;

/// <summary>A quick commerce app, e.g. Blinkit or Zepto.</summary>
public class Store
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    /// <summary>Charged once on every order.</summary>
    public decimal DeliveryFee { get; set; }

    /// <summary>Extra fee, charged only when the cart total is below <see cref="MinimumOrderValue"/>.</summary>
    public decimal SmallCartFee { get; set; }

    public decimal MinimumOrderValue { get; set; }

    public List<Price> Prices { get; set; } = [];
}
