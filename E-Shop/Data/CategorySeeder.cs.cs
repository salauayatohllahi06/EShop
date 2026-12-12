
using EShop.Models;
using Microsoft.EntityFrameworkCore;

namespace EShop.Data
{
    public static class CategorySeeder
    {
        public static async Task SeedAsync(ApplicationDbContext context)
        {
            var categories = new List<Category>
            {
                new()
                {
                    Name = "Smartphones & Accessories",
                    Description = "Discover smartphones, phone cases, chargers, screen protectors, power banks and other mobile accessories."
                },
                new()
                {
                    Name = "Computers & Laptops",
                    Description = "Explore laptops, desktop computers, monitors, keyboards, mice, storage devices and essential computer accessories."
                },
                new()
                {
                    Name = "Fashion & Clothing",
                    Description = "Find stylish clothing for everyday wear, special occasions, work, casual outings and different personal styles."
                },
                new()
                {
                    Name = "Shoes & Footwear",
                    Description = "Browse sneakers, trainers, sandals, slippers, boots, formal shoes and comfortable everyday footwear."
                },
                new()
                {
                    Name = "Watches & Jewellery",
                    Description = "Discover wristwatches, necklaces, bracelets, rings, earrings and fashionable accessories."
                },
                new()
                {
                    Name = "Home Appliances",
                    Description = "Shop useful household appliances including refrigerators, washing machines, televisions, fans and air conditioners."
                },
                new()
                {
                    Name = "Furniture & Interior Decor",
                    Description = "Transform your living space with sofas, beds, tables, chairs, wardrobes, lighting and decorative accessories."
                },
                new()
                {
                    Name = "Kitchen & Dining",
                    Description = "Explore cookware, kitchen utensils, plates, cutlery, food storage containers and dining essentials."
                },
                new()
                {
                    Name = "Beauty & Personal Care",
                    Description = "Find skincare products, haircare essentials, makeup, fragrances and personal grooming products."
                },
                new()
                {
                    Name = "Health & Wellness",
                    Description = "Discover wellness essentials, personal health accessories, fitness recovery products and everyday healthcare supplies."
                },
                new()
                {
                    Name = "Sports & Fitness Equipment",
                    Description = "Shop fitness accessories, workout equipment, sportswear, exercise mats and equipment for active lifestyles."
                },
                new()
                {
                    Name = "Gaming & Consoles",
                    Description = "Explore gaming consoles, controllers, gaming accessories, headsets and equipment for better gaming experiences."
                },
                new()
                {
                    Name = "Books & Stationery",
                    Description = "Browse educational books, novels, notebooks, pens, office supplies and other learning materials."
                },
                new()
                {
                    Name = "Baby & Kids Products",
                    Description = "Find baby essentials, children's clothing, toys, school accessories and useful products for growing families."
                },
                new()
                {
                    Name = "Automotive Accessories",
                    Description = "Discover car accessories, interior accessories, cleaning products, vehicle care essentials and useful driving accessories."
                },
                new()
                {
                    Name = "Travel & Luggage",
                    Description = "Prepare for your journeys with suitcases, backpacks, travel bags, organisers and travel accessories."
                },
                new()
                {
                    Name = "Groceries & Foodstuff",
                    Description = "Shop everyday food essentials, packaged foods, beverages, snacks, cooking ingredients and household groceries."
                },
                new()
                {
                    Name = "Pet Supplies",
                    Description = "Find pet food, feeding accessories, grooming products, toys and everyday essentials for pets."
                },
                new()
                {
                    Name = "Musical Instruments & Audio",
                    Description = "Explore musical instruments, speakers, headphones, microphones, recording equipment and audio accessories."
                },
                new()
                {
                    Name = "Outdoor & Camping Equipment",
                    Description = "Discover camping gear, outdoor furniture, tents, backpacks, portable lighting and outdoor adventure accessories."
                }
            };

            foreach (var category in categories)
            {
                bool exists = await context.Categories
                    .AnyAsync(c => c.Name == category.Name);

                if (!exists)
                {
                    context.Categories.Add(category);
                }
            }

            await context.SaveChangesAsync();
        }
    }
}
