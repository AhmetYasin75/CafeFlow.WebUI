using CafeFlow.DataAccess.Context;
using CafeFlow.Entity.Entities;
using CafeFlow.Entity.Enums;
using Microsoft.EntityFrameworkCore;

namespace CafeFlow.DataAccess.Seed
{
    // Veritabanına başlangıç (test) verisini ekler.
    // static: nesne üretmeden DbSeeder.SeedAsync(...) diye çağırırız.
    public static class DbSeeder
    {
        public static async Task SeedAsync(CafeFlowContext context)
        {
            // --- KATEGORİLER ---
            // Tablo boşsa ekle. Böylece uygulama her açıldığında
            // aynı veriler tekrar tekrar eklenmez.
            if (!await context.Categories.AnyAsync())
            {
                context.Categories.AddRange(
                    new Category { Name = "Hot Coffees", DisplayOrder = 1 },
                    new Category { Name = "Iced Coffees", DisplayOrder = 2 },
                    new Category { Name = "Signature Drinks", DisplayOrder = 3 },
                    new Category { Name = "Cakes & Desserts", DisplayOrder = 4 },
                    new Category { Name = "Bakery", DisplayOrder = 5 },
                    new Category { Name = "Snacks", DisplayOrder = 6 }
                );
                // AddRange sadece "eklenecek" diye işaretler;
                // veritabanına yazan satır SaveChangesAsync'tir.
                await context.SaveChangesAsync();
            }

            // --- MASALAR (QR kodlu) ---
            if (!await context.Tables.AnyAsync())
            {
                // 1'den 10'a kadar masa üretiyoruz. {i:00} sayıyı iki haneli yazar (01, 02...).
                // Örnek token: CF-T07-ROSE. (Gerçek hayatta tahmin edilmesi
                // zor rastgele bir kod kullanılır; demo için bu yeterli.)
                for (int i = 1; i <= 10; i++)
                {
                    context.Tables.Add(new CafeTable
                    {
                        TableNumber = i,
                        QrToken = $"CF-T{i:00}-ROSE"
                    });
                }
                await context.SaveChangesAsync();
            }

            // --- ÜRÜNLER ---
            if (!await context.Products.AnyAsync())
            {
                // Kategori adından Id bulmak için sözlük: { "Hot Coffees" -> 1, ... }
                // Ürüne "CategoryId" vermemiz gerekiyor.
                var cat = await context.Categories.ToDictionaryAsync(c => c.Name, c => c.Id);

                // Yerel yardımcı fonksiyon: her ürün için tekrar tekrar
                // "new Product { ... }" yazmayalım diye.
                Product P(string name, string category, decimal price, string img,
                          string description, bool featured = false) => new Product
                          {
                              Name = name,
                              CategoryId = cat[category],
                              BasePrice = price,
                              ImageUrl = Img(img),
                              Description = description,
                              IsFeatured = featured
                          };

                context.Products.AddRange(
                    // Hot Coffees
                    P("Classic Cappuccino", "Hot Coffees", 145, "1572442388796-11668a67e53d", "Rich double espresso under a deep layer of velvety milk foam."),
                    P("Vanilla Latte", "Hot Coffees", 160, "1509042239860-f550ce710b93", "Smooth espresso and steamed milk with Madagascar vanilla.", true),
                    P("Caramel Macchiato", "Hot Coffees", 170, "1485808191679-5f86510681a2", "Vanilla milk marked with espresso and a buttery caramel drizzle."),
                    // Iced Coffees
                    P("Iced Spanish Latte", "Iced Coffees", 175, "1461023058943-07fcbe16d735", "Espresso over ice with creamy condensed milk sweetness.", true),
                    P("Iced Mocha", "Iced Coffees", 180, "1517701604599-bb29b565090c", "Double espresso, Belgian chocolate and cold milk over ice."),
                    P("Cold Brew", "Iced Coffees", 155, "1534778101976-62847782c213", "Slow-steeped for 18 hours. Smooth, bold and naturally sweet."),
                    // Signature Drinks
                    P("Strawberry Cloud Latte", "Signature Drinks", 205, "1572490122747-3968b75cc699", "Fresh strawberry milk, espresso and a cloud of pink cold foam.", true),
                    P("Rose Matcha", "Signature Drinks", 210, "1515823064-d6e0c04616a7", "Ceremonial matcha with a delicate rose syrup and oat milk."),
                    P("Pink Berry Frappe", "Signature Drinks", 215, "1553530666-ba11a7da3888", "Blended raspberry, strawberry and vanilla cream with whipped top."),
                    // Cakes & Desserts
                    P("Pink Velvet Cake", "Cakes & Desserts", 225, "1578985545062-69928b1d9587", "Rose-tinted sponge layered with vanilla cream cheese frosting."),
                    P("Lotus Cheesecake", "Cakes & Desserts", 245, "1533134242443-d4fd215305ad", "Baked cheesecake on a Biscoff crumb with caramel drizzle.", true),
                    P("Strawberry Shortcake", "Cakes & Desserts", 230, "1565958011703-44f9829ba187", "Light chiffon, fresh strawberries and whipped mascarpone."),
                    P("Raspberry Macarons", "Cakes & Desserts", 180, "1569864358642-9d1684040f43", "Box of four almond macarons with tangy raspberry ganache."),
                    // Bakery
                    P("Butter Croissant", "Bakery", 95, "1555507036-ab1f4038808a", "Flaky, golden and laminated with French butter every morning."),
                    P("Almond Croissant", "Bakery", 125, "1623334044303-241021148842", "Twice-baked with almond frangipane and toasted almond flakes."),
                    P("Cinnamon Roll", "Bakery", 115, "1509365465985-25d11c17e812", "Soft brioche swirl with cinnamon sugar and cream cheese glaze."),
                    // Snacks
                    P("Avocado Toast", "Snacks", 235, "1541519227354-08fa5d50c44d", "Sourdough, smashed avocado, cherry tomatoes and chili flakes."),
                    P("Grilled Cheese Sandwich", "Snacks", 210, "1528735602780-2552fd46c7af", "Cheddar and mozzarella melted on buttery toasted brioche."),
                    P("Turkey & Brie Panini", "Snacks", 255, "1528736235302-52922df5c122", "Smoked turkey, creamy brie and fig jam, pressed until golden."),
                    P("Chicken Caesar Wrap", "Snacks", 245, "1626700051175-6818013e1d4f", "Grilled chicken, crisp romaine, parmesan and house Caesar dressing.")
                );
                await context.SaveChangesAsync();
            }

            // --- ÜRÜN SEÇENEKLERİ ---
            if (!await context.ProductOptions.AnyAsync())
            {
                // Tasarımda "customizable: true" olan içecekler.
                var customizableNames = new[]
                {
                    "Classic Cappuccino", "Vanilla Latte", "Caramel Macchiato",
                    "Iced Spanish Latte", "Iced Mocha", "Strawberry Cloud Latte", "Rose Matcha"
                };

                // Bu adlara sahip ürünleri veritabanından çekiyoruz (Id'leri lazım).
                var drinks = await context.Products
                    .Where(p => customizableNames.Contains(p.Name))
                    .ToListAsync();

                // Yerel yardımcı fonksiyon: bir seçenek nesnesi üretir.
                ProductOption O(int productId, string name, OptionType type, decimal price) =>
                    new ProductOption
                    {
                        ProductId = productId,
                        Name = name,
                        OptionType = type,
                        ExtraPrice = price
                    };

                // Her içecek için aynı seçenek setini ekliyoruz.
                foreach (var drink in drinks)
                {
                    context.ProductOptions.AddRange(
                        // Boyut
                        O(drink.Id, "Small", OptionType.Size, 0),
                        O(drink.Id, "Medium", OptionType.Size, 15),
                        O(drink.Id, "Large", OptionType.Size, 30),
                        // Süt
                        O(drink.Id, "Regular Milk", OptionType.Milk, 0),
                        O(drink.Id, "Oat Milk", OptionType.Milk, 15),
                        O(drink.Id, "Almond Milk", OptionType.Milk, 15),
                        // Ekstra shot
                        O(drink.Id, "Extra Espresso Shot", OptionType.Shot, 20),
                        // Şurup
                        O(drink.Id, "Vanilla Syrup", OptionType.Syrup, 10),
                        O(drink.Id, "Caramel Syrup", OptionType.Syrup, 10)
                    );
                }
                await context.SaveChangesAsync();
            }
        }

        // Tasarımdaki görsellerle aynı Unsplash adresini üretir.
        // Böylece her üründe uzun URL'yi tekrar yazmayız.
        private static string Img(string id) =>
            $"https://images.unsplash.com/photo-{id}?auto=format&fit=crop&w=700&q=80";
    }
}