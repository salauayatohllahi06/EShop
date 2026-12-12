
using EShop.Models;
using Microsoft.EntityFrameworkCore;

namespace EShop.Data
{
    public static class ProductSeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var products = new List<(string Name, string Description, decimal Price, string Category, int Stock)>
            {
                // 1. Smartphones & Accessories
                ("Samsung Galaxy A56", "A modern smartphone featuring a vibrant display, capable camera system and long-lasting battery.", 650000m, "Smartphones & Accessories", 15),
                ("Anker PowerCore 20K", "A portable high-capacity power bank for charging smartphones and other compatible devices.", 85000m, "Smartphones & Accessories", 30),
                ("Soundcore Wireless Earbuds", "Compact wireless earbuds with clear audio, a charging case and convenient touch controls.", 65000m, "Smartphones & Accessories", 25),

                // 2. Computers & Laptops
                ("HP Pavilion 15 Laptop", "A versatile laptop suitable for productivity, studying, browsing and everyday computing.", 1250000m, "Computers & Laptops", 8),
                ("Logitech Wireless Keyboard & Mouse", "A convenient wireless keyboard and mouse combination for a cleaner workspace.", 55000m, "Computers & Laptops", 20),
                ("Samsung Portable SSD 1TB", "A compact external storage device for backing up and transferring digital files.", 180000m, "Computers & Laptops", 12),

                // 3. Fashion & Clothing
                ("Urban Oversized Graphic Tee", "A casual cotton T-shirt with a relaxed fit and contemporary graphic design.", 18000m, "Fashion & Clothing", 40),
                ("Classic Slim-Fit Denim Jeans", "Everyday denim trousers designed for casual outfits and comfortable movement.", 32000m, "Fashion & Clothing", 25),
                ("Executive Casual Blazer", "A smart blazer suitable for office outfits, meetings and formal occasions.", 55000m, "Fashion & Clothing", 15),

                // 4. Shoes & Footwear
                ("Air Max Lifestyle Sneakers", "Sport-inspired everyday sneakers designed for casual wear and comfort.", 95000m, "Shoes & Footwear", 18),
                ("Classic Leather Oxford Shoes", "Formal leather shoes suitable for business outfits and special occasions.", 65000m, "Shoes & Footwear", 12),
                ("Everyday Comfort Slides", "Lightweight slip-on sandals for relaxed everyday use.", 12000m, "Shoes & Footwear", 35),

                // 5. Watches & Jewellery
                ("Casio Edifice Chronograph", "A stylish wristwatch featuring a chronograph display and durable construction.", 145000m, "Watches & Jewellery", 10),
                ("Minimalist Silver Necklace", "A simple jewellery piece designed to complement everyday outfits.", 22000m, "Watches & Jewellery", 25),

                // 6. Home Appliances
                ("Hisense 43-inch Smart TV", "A smart television for streaming, entertainment and everyday viewing.", 520000m, "Home Appliances", 6),
                ("Binatone Standing Fan", "A standing electric fan designed to provide airflow in indoor spaces.", 75000m, "Home Appliances", 15),

                // 7. Furniture & Interior Decor
                ("Nordic Wooden Coffee Table", "A modern wooden centre table for living rooms and lounge spaces.", 95000m, "Furniture & Interior Decor", 8),
                ("Executive Ergonomic Office Chair", "An adjustable office chair designed to support comfortable desk work.", 180000m, "Furniture & Interior Decor", 10),

                // 8. Kitchen & Dining
                ("Tefal Non-Stick Cookware Set", "A collection of cooking pots and pans designed for everyday meal preparation.", 125000m, "Kitchen & Dining", 12),
                ("Electric Stainless Steel Kettle", "A countertop kettle for quickly boiling water.", 28000m, "Kitchen & Dining", 20),

                // 9. Beauty & Personal Care
                ("CeraVe Hydrating Facial Cleanser", "A facial cleanser designed for gentle everyday skincare.", 28000m, "Beauty & Personal Care", 30),
                ("Philips Rechargeable Hair Trimmer", "A rechargeable grooming tool for trimming and maintaining hair.", 48000m, "Beauty & Personal Care", 15),

                // 10. Health & Wellness
                ("Digital Blood Pressure Monitor", "A home-use electronic device for monitoring blood pressure.", 65000m, "Health & Wellness", 12),
                ("Digital Body Weight Scale", "An electronic weighing scale with a clear digital display.", 25000m, "Health & Wellness", 20),

                // 11. Sports & Fitness Equipment
                ("Adjustable Dumbbell Set", "A versatile strength-training set for home workouts.", 85000m, "Sports & Fitness Equipment", 10),
                ("Non-Slip Yoga Mat", "A cushioned exercise mat for stretching, yoga and floor workouts.", 18000m, "Sports & Fitness Equipment", 25),

                // 12. Gaming & Consoles
                ("PlayStation 5 Slim Console", "A home gaming console for playing compatible video games.", 950000m, "Gaming & Consoles", 5),
                ("Xbox Wireless Controller", "A wireless controller for compatible Xbox consoles and computers.", 95000m, "Gaming & Consoles", 12),
                ("HyperX Gaming Headset", "An over-ear headset designed for gaming audio and voice communication.", 85000m, "Gaming & Consoles", 15),

                // 13. Books & Stationery
                ("Atomic Habits", "A practical book about building positive habits and improving daily routines.", 12000m, "Books & Stationery", 30),
                ("Premium A5 Notebook Set", "A set of notebooks for studying, journaling and taking notes.", 8500m, "Books & Stationery", 40),

                // 14. Baby & Kids Products
                ("Baby Feeding Bottle Set", "A collection of feeding bottles and accessories for infant feeding.", 18000m, "Baby & Kids Products", 20),
                ("LEGO Classic Creative Brick Box", "A construction toy set for creative building and play.", 45000m, "Baby & Kids Products", 12),

                // 15. Automotive Accessories
                ("70mai Dash Cam", "A vehicle camera designed to record journeys and driving events.", 125000m, "Automotive Accessories", 10),
                ("Portable Car Tyre Inflator", "A compact electric inflator for checking and replenishing tyre pressure.", 42000m, "Automotive Accessories", 15),

                // 16. Travel & Luggage
                ("American Tourister Travel Suitcase", "A durable travel suitcase with wheels and organised storage space.", 145000m, "Travel & Luggage", 8),
                ("Anti-Theft Laptop Backpack", "A backpack designed with laptop storage and secure compartments.", 38000m, "Travel & Luggage", 18),

                // 17. Groceries & Foodstuff
                ("Golden Penny Spaghetti Pack", "Packaged pasta suitable for preparing everyday meals.", 1800m, "Groceries & Foodstuff", 100),
                ("Nescafé Classic Coffee", "Instant coffee for preparing hot beverages at home or work.", 8500m, "Groceries & Foodstuff", 45),
                ("Peak Full Cream Milk Powder", "Packaged milk powder for beverages and food preparation.", 12500m, "Groceries & Foodstuff", 50),

                // 18. Pet Supplies
                ("Adjustable Pet Walking Harness", "An adjustable harness for comfortable pet walks.", 15000m, "Pet Supplies", 20),
                ("Automatic Pet Water Dispenser", "A refillable water dispenser designed to provide pets with drinking water.", 22000m, "Pet Supplies", 15),

                // 19. Musical Instruments & Audio
                ("Yamaha F310 Acoustic Guitar", "An acoustic guitar suitable for learning and everyday music practice.", 185000m, "Musical Instruments & Audio", 6),
                ("JBL Portable Bluetooth Speaker", "A portable wireless speaker for listening to music.", 95000m, "Musical Instruments & Audio", 12),
                ("Fifine USB Condenser Microphone", "A USB microphone for voice recording, streaming and online communication.", 65000m, "Musical Instruments & Audio", 10),

                // 20. Outdoor & Camping Equipment
                ("Coleman Camping Tent", "A portable shelter designed for outdoor camping trips.", 125000m, "Outdoor & Camping Equipment", 8),
                ("Rechargeable LED Camping Lantern", "A portable light for camping and outdoor activities.", 18000m, "Outdoor & Camping Equipment", 25),
                ("Insulated Stainless Steel Flask", "A reusable flask designed to help maintain beverage temperature.", 15000m, "Outdoor & Camping Equipment", 30),
                ("Portable Folding Camping Chair", "A foldable chair for outdoor relaxation and camping.", 28000m, "Outdoor & Camping Equipment", 15),
                ("Outdoor Hiking Backpack", "A spacious backpack designed for carrying essentials during outdoor trips.", 55000m, "Outdoor & Camping Equipment", 12)
            };

            // Get all existing categories
            var categories = await context.Categories.ToDictionaryAsync(
                c => c.Name,
                c => c.Id
            );

            // Make sure every required category exists
            foreach (var product in products)
            {
                if (!categories.ContainsKey(product.Category))
                {
                    throw new InvalidOperationException(
                        $"Category '{product.Category}' was not found. Run CategorySeeder first."
                    );
                }
            }

            // Get existing product names to prevent duplicates
            var existingNames = await context.Products
                .Select(p => p.Name)
                .ToListAsync();

            var existingNameSet = new HashSet<string>(
                existingNames,
                StringComparer.OrdinalIgnoreCase
            );

            foreach (var item in products)
            {
                if (existingNameSet.Contains(item.Name))
                {
                    continue;
                }

                var newProduct = new Product
                {
                    Name = item.Name,
                    Description = item.Description,
                    Price = item.Price,
                    ImageUrl = string.Empty,
                    CategoryId = categories[item.Category],
                    Stock = item.Stock
                };

                context.Products.Add(newProduct);

                // Prevent duplicates within this same seed operation
                existingNameSet.Add(item.Name);
            }

            await context.SaveChangesAsync();
        }
    }
}
