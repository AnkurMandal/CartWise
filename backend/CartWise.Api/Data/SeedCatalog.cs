using CartWise.Api.Entities;

namespace CartWise.Api.Data;

/// <summary>One sample item with its price in each store. Null means the store does not sell it.</summary>
public record SeedItem(
    string Category, string Name, string Unit,
    decimal? Blinkit, decimal? Zepto, decimal? Instamart, decimal? BigBasket);

/// <summary>
/// Sample data only. These are realistic but made-up numbers, not live prices from the real apps.
/// </summary>
public static class SeedCatalog
{
    public static List<Store> CreateStores() =>
    [
        new() { Name = "Blinkit", DeliveryFee = 25, SmallCartFee = 20, MinimumOrderValue = 199 },
        new() { Name = "Zepto", DeliveryFee = 20, SmallCartFee = 25, MinimumOrderValue = 149 },
        new() { Name = "Swiggy Instamart", DeliveryFee = 30, SmallCartFee = 15, MinimumOrderValue = 199 },
        new() { Name = "BigBasket", DeliveryFee = 35, SmallCartFee = 20, MinimumOrderValue = 249 }
    ];

    public static readonly SeedItem[] Items =
    [
        //  Category             Name                              Unit      Blinkit Zepto Instamart BigBasket
        new("Dairy & Eggs",      "Amul Taaza Toned Milk",          "500 ml",   29,   28,   29,   28),
        new("Dairy & Eggs",      "Amul Gold Full Cream Milk",      "500 ml",   35,   34,   35,   34),
        new("Dairy & Eggs",      "Farm Eggs",                      "6 pcs",    54,   49,   56,   52),
        new("Dairy & Eggs",      "Farm Eggs",                      "12 pcs",  102,   96,  105,   94),
        new("Dairy & Eggs",      "Amul Butter",                    "100 g",    60,   58,   60,   57),
        new("Dairy & Eggs",      "Fresh Paneer",                   "200 g",    92,   89,   95,   85),
        new("Dairy & Eggs",      "Mother Dairy Curd",              "400 g",    38,   35,   37,   35),
        new("Dairy & Eggs",      "Amul Cheese Slices",             "200 g",   142,  138,  145,  135),

        new("Bakery",            "Harvest Gold White Bread",       "400 g",    35,   33,   35, null),
        new("Bakery",            "Britannia Brown Bread",          "400 g",    52,   50,   55,   48),
        new("Bakery",            "Pav Buns",                       "6 pcs",    30,   28,   32,   29),

        new("Atta, Rice & Dal",  "Aashirvaad Whole Wheat Atta",    "5 kg",    265,  259,  272,  245),
        new("Atta, Rice & Dal",  "Fortune Chakki Fresh Atta",      "5 kg",    239,  235,  245,  222),
        new("Atta, Rice & Dal",  "India Gate Basmati Rice",        "1 kg",    155,  149,  159,  142),
        new("Atta, Rice & Dal",  "Sona Masoori Rice",              "5 kg",    349,  355,  360,  325),
        new("Atta, Rice & Dal",  "Tata Sampann Toor Dal",          "1 kg",    189,  184,  195,  175),
        new("Atta, Rice & Dal",  "Moong Dal",                      "500 g",    82,   79,   85,   74),
        new("Atta, Rice & Dal",  "Chana Dal",                      "500 g",    62,   59,   64,   55),
        new("Atta, Rice & Dal",  "Rajma",                          "500 g",    95,   92,   99,   88),
        new("Atta, Rice & Dal",  "Poha",                           "500 g",    42,   40,   45,   38),
        new("Atta, Rice & Dal",  "Suji",                           "500 g",    34,   32,   35,   30),

        new("Oil & Masala",      "Fortune Sunflower Oil",          "1 L",     152,  148,  155,  145),
        new("Oil & Masala",      "Fortune Kachi Ghani Mustard Oil", "1 L",    172,  175,  178,  165),
        new("Oil & Masala",      "Amul Pure Ghee",                 "500 ml",  325,  319,  330,  312),
        new("Oil & Masala",      "Tata Salt",                      "1 kg",     28,   27,   28,   26),
        new("Oil & Masala",      "Sugar",                          "1 kg",     52,   49,   54,   47),
        new("Oil & Masala",      "Everest Turmeric Powder",        "100 g",    36,   34,   37,   33),
        new("Oil & Masala",      "MDH Garam Masala",               "100 g",    92,   89,   94, null),

        new("Vegetables",        "Onion",                          "1 kg",     38,   35,   42,   32),
        new("Vegetables",        "Potato",                         "1 kg",     32,   29,   34,   27),
        new("Vegetables",        "Tomato",                         "500 g",    24,   26,   22,   21),
        new("Vegetables",        "Ginger",                         "200 g",    28,   25,   29,   24),
        new("Vegetables",        "Garlic",                         "200 g",    55,   49,   58,   46),
        new("Vegetables",        "Green Chilli",                   "100 g",    14,   12,   15,   13),
        new("Vegetables",        "Coriander Leaves",               "100 g",    15,   18,   12,   14),

        new("Fruits",            "Banana",                         "6 pcs",    42,   39,   45,   38),
        new("Fruits",            "Shimla Apple",                   "4 pcs",   149,  139,  155,  145),
        new("Fruits",            "Nagpur Orange",                  "1 kg",     89,   95,   85,   79),
        new("Fruits",            "Pomegranate",                    "2 pcs",   109,   99,  115,  105),
        new("Fruits",            "Lemon",                          "4 pcs",    24,   20,   25,   22),

        new("Snacks",            "Maggi 2-Minute Noodles",         "4 pack",   56,   54,   58,   55),
        new("Snacks",            "Lay's Magic Masala Chips",       "50 g",     20,   20,   20,   19),
        new("Snacks",            "Haldiram's Aloo Bhujia",         "200 g",    55,   52,   58,   50),
        new("Snacks",            "Parle-G Biscuits",               "800 g",    85,   82,   88,   79),
        new("Snacks",            "Oreo Vanilla Biscuits",          "120 g",    35,   32,   33,   34),
        new("Snacks",            "Cadbury Dairy Milk Silk",        "60 g",     85,   80,   78,   82),

        new("Beverages",         "Tata Tea Gold",                  "500 g",   315,  309,  320,  295),
        new("Beverages",         "Nescafe Classic Coffee",         "50 g",    175,  169,  172,  165),
        new("Beverages",         "Coca-Cola",                      "750 ml",   40,   38,   40,   39),
        new("Beverages",         "Real Mixed Fruit Juice",         "1 L",     115,  109,  112, null)
    ];
}
