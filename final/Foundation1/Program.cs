using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main(string[] args)
    {
        // Order 1: Domestic Customer (USA -> $5 shipping)
        Address address1 = new Address("742 Evergreen Terrace", "Springfield", "IL", "USA");
        Customer customer1 = new Customer("Jordan Taylor", address1);
        Order order1 = new Order(customer1);

        order1.AddProduct(new Product("Wireless Mechanical Keyboard", "KB-104", 79.99, 1));
        order1.AddProduct(new Product("USB-C Braided Cable (6ft)", "CB-202", 12.50, 2));
        order1.AddProduct(new Product("Ergonomic Mouse Pad", "MP-309", 15.00, 1));

        // Order 2: International Customer (Non-USA -> $35 shipping)
        Address address2 = new Address("221B Baker Street", "London", "Greater London", "United Kingdom");
        Customer customer2 = new Customer("Morgan Vance", address2);
        Order order2 = new Order(customer2);

        order2.AddProduct(new Product("Noise-Canceling Headphones", "HP-501", 149.00, 1));
        order2.AddProduct(new Product("Hard Shell Carrying Case", "CC-118", 24.50, 2));

        // Store orders in a list and display results
        List<Order> orders = new List<Order> { order1, order2 };

        for (int i = 0; i < orders.Count; i++)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine($"ORDER #{i + 1}");
            Console.WriteLine("-----------------------------------------");
            Console.WriteLine(orders[i].GetPackingLabel());
            Console.WriteLine();
            Console.WriteLine(orders[i].GetShippingLabel());
            Console.WriteLine();
            Console.WriteLine($"TOTAL PRICE: ${orders[i].CalculateTotalCost():F2}");
            Console.WriteLine("=========================================\n");
        }
    }
}

public class Address
{
    private string _street;
    private string _city;
    private string _stateOrProvince;
    private string _country;

    public Address(string street, string city, string stateOrProvince, string country)
    {
        _street = street;
        _city = city;
        _stateOrProvince = stateOrProvince;
        _country = country;
    }

    public string GetStreet() => _street;
    public void SetStreet(string street) => _street = street;

    public string GetCity() => _city;
    public void SetCity(string city) => _city = city;

    public string GetStateOrProvince() => _stateOrProvince;
    public void SetStateOrProvince(string stateOrProvince) => _stateOrProvince = stateOrProvince;

    public string GetCountry() => _country;
    public void SetCountry(string country) => _country = country;

    public bool IsInUSA()
    {
        string normalizedCountry = _country.Trim().ToUpper();
        return normalizedCountry == "USA" || normalizedCountry == "UNITED STATES" || normalizedCountry == "US";
    }

    public string GetFullAddress()
    {
        return $"{_street}\n{_city}, {_stateOrProvince}\n{_country}";
    }
}

public class Customer
{
    private string _name;
    private Address _address;

    public Customer(string name, Address address)
    {
        _name = name;
        _address = address;
    }

    public string GetName() => _name;
    public void SetName(string name) => _name = name;

    public Address GetAddress() => _address;
    public void SetAddress(Address address) => _address = address;

    public bool LivesInUSA()
    {
        return _address.IsInUSA();
    }
}

public class Product
{
    private string _name;
    private string _productId;
    private double _pricePerUnit;
    private int _quantity;

    public Product(string name, string productId, double pricePerUnit, int quantity)
    {
        _name = name;
        _productId = productId;
        _pricePerUnit = pricePerUnit;
        _quantity = quantity;
    }

    public string GetName() => _name;
    public void SetName(string name) => _name = name;

    public string GetProductId() => _productId;
    public void SetProductId(string productId) => _productId = productId;

    public double GetPricePerUnit() => _pricePerUnit;
    public void SetPricePerUnit(double pricePerUnit) => _pricePerUnit = pricePerUnit;

    public int GetQuantity() => _quantity;
    public void SetQuantity(int quantity) => _quantity = quantity;

    public double GetTotalCost()
    {
        return _pricePerUnit * _quantity;
    }
}

public class Order
{
    private List<Product> _products;
    private Customer _customer;

    public Order(Customer customer)
    {
        _customer = customer;
        _products = new List<Product>();
    }

    public Customer GetCustomer() => _customer;
    public void SetCustomer(Customer customer) => _customer = customer;

    public List<Product> GetProducts() => _products;

    public void AddProduct(Product product)
    {
        _products.Add(product);
    }

    public double CalculateTotalCost()
    {
        double subtotal = 0;

        foreach (Product product in _products)
        {
            subtotal += product.GetTotalCost();
        }

        double shippingCost = _customer.LivesInUSA() ? 5.00 : 35.00;
        return subtotal + shippingCost;
    }

    public string GetPackingLabel()
    {
        StringBuilder label = new StringBuilder();
        label.AppendLine("PACKING LABEL:");

        foreach (Product product in _products)
        {
            label.AppendLine($"- {product.GetName()} (ID: {product.GetProductId()})");
        }

        return label.ToString().TrimEnd();
    }

    public string GetShippingLabel()
    {
        return $"SHIPPING LABEL:\n{_customer.GetName()}\n{_customer.GetAddress().GetFullAddress()}";
    }
}
