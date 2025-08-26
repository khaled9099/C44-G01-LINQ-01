using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
        #region Data Sources
        int[] intArr = { 6, 1, 9, 3, 8, 6, 7, 2, 0 };
        string[] strArr = { "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
        string[] words = { "APPLE", "ABACUS", "BANANA", "Blueberry", "cherry" };
        #endregion

        #region Restriction Operators
        Console.WriteLine("Restriction Operators:");

        // 1. Products out of stock
        var outOfStock = Customers.Products.Where(p => p.UnitsInStock == 0);
        foreach (var p in outOfStock) Console.WriteLine(p);

        // 2. In stock & cost > 3
        var expensive = Customers.Products.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00M);
        foreach (var p in expensive) Console.WriteLine(p);

        // 3. Names shorter than ID
        var shortName = strArr.Where(w => w.Length < w.Length.ToString().Length);
        foreach (var s in shortName) Console.WriteLine(s);
        #endregion

        #region Element Operators
        Console.WriteLine("\nElement Operators:");

        // 1. First out of stock
        var firstOut = Customers.Products.FirstOrDefault(p => p.UnitsInStock == 0);
        Console.WriteLine(firstOut);

        // 2. First product with > 1000 units, else null
        var firstBig = Customers.Products.FirstOrDefault(p => p.UnitsInStock > 1000);
        Console.WriteLine(firstBig);

        // 3. Retrieve second number greater than 5
        var secondNum = intArr.Where(n => n > 5).Skip(1).FirstOrDefault();
        Console.WriteLine(secondNum);
        #endregion

        #region Aggregate Operators
        Console.WriteLine("\nAggregate Operators:");

        // 1. Count odd numbers
        var oddCount = intArr.Count(n => n % 2 == 1);
        Console.WriteLine("Odd Count: " + oddCount);

        // 2. List of customers and how many orders
        var customerOrders = Customers.CustomerList.Select(c => new { c.CustomerID, Orders = c.Orders.Count() });
        foreach (var co in customerOrders) Console.WriteLine($"{co.CustomerID} => {co.Orders}");

        // 3. Categories and how many products
        var categoryCounts = Customers.Products.GroupBy(p => p.Category)
                                               .Select(g => new { Category = g.Key, Count = g.Count() });
        foreach (var c in categoryCounts) Console.WriteLine($"{c.Category} => {c.Count}");

        // 4. Total of all numbers
        var sum = intArr.Sum();
        Console.WriteLine("Sum: " + sum);

        // 5. Total number of characters in words
        var totalChars = words.Sum(w => w.Length);
        Console.WriteLine("Total chars: " + totalChars);

        // 6. Length of shortest word
        var shortest = words.Min(w => w.Length);
        Console.WriteLine("Shortest length: " + shortest);

        // 7. Length of longest word
        var longest = words.Max(w => w.Length);
        Console.WriteLine("Longest length: " + longest);

        // 8. Average word length
        var avg = words.Average(w => w.Length);
        Console.WriteLine("Average length: " + avg);
        #endregion

        #region Ordering Operators
        Console.WriteLine("\nOrdering Operators:");

        // 1. Sort products by name
        var sortedByName = Customers.Products.OrderBy(p => p.ProductName);
        foreach (var p in sortedByName) Console.WriteLine(p);

        // 2. Case-insensitive sort of words
        var sortedWords = words.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in sortedWords) Console.WriteLine(w);

        // 3. Sort products by units in stock
        var sortedByStock = Customers.Products.OrderBy(p => p.UnitsInStock);
        foreach (var p in sortedByStock) Console.WriteLine(p);

        // 4. Sort digits by name
        var digitsByName = strArr.OrderBy(s => s);
        foreach (var d in digitsByName) Console.WriteLine(d);

        // 5. Sort by word length then case-insensitive
        var sortedMix = words.OrderBy(w => w.Length).ThenBy(w => w, StringComparer.OrdinalIgnoreCase);
        foreach (var w in sortedMix) Console.WriteLine(w);

        // 6. Words with 'i' sorted reverse
        var wordsWithI = strArr.Where(s => s.Contains('i')).OrderByDescending(s => s);
        foreach (var w in wordsWithI) Console.WriteLine(w);
        #endregion

        #region Transformation Operators
        Console.WriteLine("\nTransformation Operators:");

        // 1. Just product names
        var names = Customers.Products.Select(p => p.ProductName);
        foreach (var n in names) Console.WriteLine(n);

        // 2. Upper & lower versions
        var versions = words.Select(w => new { Upper = w.ToUpper(), Lower = w.ToLower() });
        foreach (var v in versions) Console.WriteLine(v);

        // 3. Product with name, category, price
        var proj = Customers.Products.Select(p => new { p.ProductName, p.Category, p.UnitPrice });
        foreach (var p in proj) Console.WriteLine(p);

        // 4. Value + index
        var valIndex = intArr.Select((n, i) => new { Number = n, Index = i });
        foreach (var v in valIndex) Console.WriteLine(v);
        #endregion
    }
}
