using System;
using System.Collections.Generic;

class Programma
{
    static void Main(string[] args)
    {
        List<Product> products = new List<Product>
        {
            new Product { name = "ноутбук", price = 50000, quantity = 1 },
            new Product { name = "мышь", price = 1000, quantity = 2 }
        };
        
        Order originalOrder = new Order
        {
            orderNumber = "ORD-001",
            products = products,
            deliveryCost = 500,
            discount = new Discount { name = "черная пятница", percentage = 10 },
            paymentMethod = "кредитная карта"
        };
        
        Console.WriteLine("=== оригинальный заказ ===");
        originalOrder.DisplayInfo();
        
        Order clonedOrder = (Order)originalOrder.Clone();
        clonedOrder.orderNumber = "ORD-002";
        clonedOrder.deliveryCost = 300;
        clonedOrder.discount.percentage = 15;
        clonedOrder.products[0].quantity = 2;
        
        Console.WriteLine("\n=== клонированный заказ ===");
        clonedOrder.DisplayInfo();
        
        Console.WriteLine("\n=== оригинал после изменения клона ===");
        originalOrder.DisplayInfo();
    }
}

public interface ICloneable
{
    object Clone();
}

public class Product : ICloneable
{
    public string name { get; set; } = string.Empty;
    public double price { get; set; }
    public int quantity { get; set; }
    
    public object Clone()
    {
        return new Product
        {
            name = name,
            price = price,
            quantity = quantity
        };
    }
}

public class Discount : ICloneable
{
    public string name { get; set; } = string.Empty;
    public double percentage { get; set; }
    
    public object Clone()
    {
        return new Discount
        {
            name = name,
            percentage = percentage
        };
    }
}

public class Order : ICloneable
{
    public string orderNumber { get; set; } = string.Empty;
    public List<Product> products { get; set; } = new List<Product>();
    public double deliveryCost { get; set; }
    public Discount discount { get; set; } = new Discount();
    public string paymentMethod { get; set; } = string.Empty;
    
    public object Clone()
    {
        Order cloned = new Order
        {
            orderNumber = orderNumber,
            deliveryCost = deliveryCost,
            discount = (Discount)discount.Clone(),
            paymentMethod = paymentMethod,
            products = new List<Product>()
        };
        
        foreach (Product product in products)
        {
            cloned.products.Add((Product)product.Clone());
        }
        
        return cloned;
    }
    
    public double CalculateTotal()
    {
        double total = 0;
        foreach (Product product in products)
        {
            total += product.price * product.quantity;
        }
        total += deliveryCost;
        total -= total * discount.percentage / 100;
        return total;
    }
    
    public void DisplayInfo()
    {
        Console.WriteLine($"номер заказа: {orderNumber}");
        Console.WriteLine("товары:");
        foreach (Product product in products)
        {
            Console.WriteLine($"  - {product.name}: {product.price} тг x {product.quantity}");
        }
        Console.WriteLine($"доставка: {deliveryCost} тг");
        Console.WriteLine($"скидка: {discount.name} ({discount.percentage}%)");
        Console.WriteLine($"способ оплаты: {paymentMethod}");
        Console.WriteLine($"итого: {CalculateTotal()} тг");
    }
}