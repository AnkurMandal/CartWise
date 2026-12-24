namespace CartWise.Api.Entities;

/// <summary>One line in a user's shopping list. Each user has a single list.</summary>
public class ShoppingListItem
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int ItemId { get; set; }
    public Item Item { get; set; } = null!;

    public int Quantity { get; set; }
}
