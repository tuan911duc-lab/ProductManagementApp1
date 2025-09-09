using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ProductManagementApp.Models;

namespace ProductManagementApp.Data
{
    public class ProductDataAccess
    {
        private readonly string _filePath;

        public ProductDataAccess()
        {
            // Build absolute path to Data/products.txt relative to app root
            _filePath = Path.Combine(Directory.GetCurrentDirectory(), "Data", "products.txt");
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            if (!File.Exists(_filePath))
            {
                return products;
            }

            var lines = File.ReadAllLines(_filePath);
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var data = line.Split(',');
                if (data.Length < 5) continue;

                if (!int.TryParse(data[0], out var id)) continue;
                if (!decimal.TryParse(data[2], NumberStyles.Any, CultureInfo.InvariantCulture, out var price)) continue;
                if (!DateTime.TryParse(data[4], out var release)) continue;

                var product = new Product
                {
                    Id = id,
                    Name = data[1],
                    Price = price,
                    Category = data[3],
                    ReleaseDate = release
                };
                products.Add(product);
            }

            return products
                .OrderBy(p => p.Id)
                .ToList();
        }

        public Product? GetById(int id)
        {
            return GetAllProducts().FirstOrDefault(p => p.Id == id);
        }
    }
}