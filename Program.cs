using Assignment.Models;
using System.Diagnostics.Metrics;

namespace Assignment
{
    internal class Program
    {
        static void Main(string[] args)
        {


            #region 1. Get top 3 most expensive products

            //var products = DataSources.Source.ProductList
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Take(3);

            //foreach (var product in products)
            //{
            //    Console.WriteLine(product);
            //}

            #endregion

            #region 2.show page 2 of products, with page size = 5

            //var pageSize = 5;
            //var pageNumber = 2;

            //var products = DataSources.Source.ProductList
            //    .Skip((pageNumber - 1) * pageSize)
            //    .Take(pageSize);
            //foreach (var product in products)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion

            #region 3. Take products from the list as long as Their UnitPrice is less than $25(list is ordered by price).
            //var list = DataSources.Source.ProductList
            //    .Where(p => p.UnitPrice < 25)
            //    .OrderBy(p => p.UnitPrice);
            //foreach (var product in list)
            //{
            //    Console.WriteLine(product);
            //}
            #endregion

            #region 4.Check if ALL products in the "Seafood" category are in stock 
            //var IsAllSeafood = DataSources.Source.ProductList
            //                .Where(p => p.Category == "Seafood")
            //                .All(p => p.UnitsInStock > 0);
            //Console.WriteLine(IsAllSeafood);
            #endregion

            #region 5. Check if the ID list contains 9
            //int[] ids = { 3, 9, 13, 18 };

            //var contains9 = ids.Contains(9);
            //Console.WriteLine(contains9);

            #endregion

            #region 6. Group all products by Category and print each group with its product count.
            //var groupedProducts = DataSources.Source.ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new { Category = g.Key, Count = g.Count() });

            //foreach (var group in groupedProducts){
            //    Console.WriteLine($"Category: {group.Category}, Count: {group.Count}");
            //}

            #endregion

            #region 7. Group products by Category and project only product names per group

            //var groupedProducts = DataSources.Source.ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new { Category = g.Key, ProductNames = g.Select(p => p.ProductName) });

            //foreach (var group in groupedProducts)
            //{                 
            //    Console.WriteLine($"Category: {group.Category}");

            //    foreach (var productName in group.ProductNames)
            //    {
            //        Console.WriteLine(productName);
            //    }
            //    Console.WriteLine();
            //}

            #endregion

            #region 8. Find all categories that have MORE THAN 3 products
            //var categories = DataSources.Source.ProductList
            //    .GroupBy(p => p.Category)
            //    .Select(g => new { Category = g.Key, CountProducts = g.Count()>3 });

            //foreach (var category in categories)
            //    {
            //    Console.WriteLine(category.Category);
            //}
            #endregion

            #region 9. Using QUERY SYNTAX, group customers by Country, and for each group select { Country, Count, TotalOrderValue }.
            //var customers = from c in DataSources.Source.CustomerList
            //                group c by c.Country into g
            //                select new
            //                {
            //                    Country = g.Key,
            //                    Count = g.Count(),
            //                    TotalOrderValue = g.Sum(c => c.Orders.Sum(t => t.Total) )
            //                };
            //foreach (var customer in customers)
            //{
            //    Console.WriteLine(customer);
            //}
            #endregion

            #region 10. Calculate the total number of units in stock across all products

            //var totalUnitsInStock = DataSources.Source.ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine($"Total units in stock: {totalUnitsInStock}");

            #endregion

            #region 11. Find the CHEAPEST and MOST EXPENSIVE product prices

            //var CHEAPEST = DataSources.Source.ProductList.Min(p => p.UnitPrice);

            //Console.WriteLine($"CHEAPEST :{CHEAPEST}");

            //var EXPENSIVE = DataSources.Source.ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"EXPENSIVE:{EXPENSIVE}");


            #endregion

            #region 12. Get a distinct list of all product categories

            //var list = DataSources.Source.ProductList.Distinct();

            //foreach (var item in list)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region 13. find product IDs that are in setA but NOT in setB
            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            //var setC = setA.Except(setB);

            //foreach (int i in setC)
            //{
            //    Console.WriteLine(i);
            //}

            #endregion

            #region 14. Find countries that appear in list1 but NOT in list2 (case -insensitive).

            //    string[] list1 = { "Germany", "France", "UK", "Spain" };
            //    string[] list2 = { "france", "SPAIN", "Italy" };

            //var list3 = list1.Except(list2 , StringComparer.OrdinalIgnoreCase);

            //foreach (var item in list3)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 15. Build a Dictionary<int, Product> keyed by ProductID. Then retrieve and print the product with ID = 18.

            //Dictionary<int, Product> dic = DataSources.Source.ProductList.ToDictionary(p => p.ProductID);

            //dic.TryGetValue(18, out var product);
            //Console.WriteLine(product);


            #endregion

            #region 16. Get the first product whose price is greater than $50.

            //var product = DataSources.Source.ProductList.FirstOrDefault(p => p.UnitPrice > 50);

            //Console.WriteLine(product);


            #endregion

            #region 17. Try to get the first product with a price > $500. it returns null instead of throwing.

            //var product = DataSources.Source.ProductList.FirstOrDefault(p => p.UnitPrice > 500);

            //Console.WriteLine(product);

            #endregion

            #region 18. Generate a multiplication table row for 7

            //var table = Enumerable.Range(1, 10).Select(i => i * 7);

            //foreach (var item in table)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 19. Generate even numbers between 1 and 30.

            //var evens = Enumerable.Range(1, 30).Where(i => i % 2 == 0);

            //foreach (var even in evens)
            //{
            //    Console.WriteLine(even);

            //}

            #endregion

            #region 20. Concatenate the first 3 product names with the first 3 customer company names into a single sequence.

            //var concat = DataSources.Source.ProductList.Take(3).Select(p => p.ProductName).Concat(
            //             DataSources.Source.CustomerList.Take(3).Select(c => c.CompanyName));

            //foreach (var item in concat)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 21. Pair each product with a customer (by position) and produce a string "ProductName sold to CompanyName".

            //var pair = DataSources.Source.ProductList.Zip(DataSources.Source.CustomerList, (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

            //foreach (var item in pair)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion
        }
    }
}
