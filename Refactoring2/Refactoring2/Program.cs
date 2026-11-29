using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;

namespace RestaurantManagement.Legacy
{
    // НЕДОСТАТОК 20: глобальные изменяемые данные
    public static class GlobalConfig
    {
        public static double TaxRate = 0.18;           // НЕДОСТАТОК 6: Magic Number
        public static double ServiceCharge = 0.10;     // НЕДОСТАТОК 6: Magic Number
        public static string DefaultCurrency = "RUB";
        public static int MaxGuestsPerTable = 8;       // НЕДОСТАТОК 6: Magic Number
        public static double MinOrderAmount = 150.0;   // НЕДОСТАТОК 6: Magic Number
        public static int LoyaltyDiscountPercent = 10;
        public static string ManagerName = "Иван Петров";
        public static DateTime LastConfigUpdate = DateTime.Now;
    }

    // НЕДОСТАТОК 12: бесполезные интерфейсы
    // НЕДОСТАТОК 25: Огромный интерфейс, слишком много методов
    public interface IProcessable
    {
        void Process();
        void Validate();
        void Execute();
        void Finalize();
        void Cleanup();
        void Reset();
        void Initialize();
        void Configure();
    }

    public interface IDisplayable
    {
        string Display();
        string DisplayShort();
        string DisplayLong();
        string DisplayHtml();
        string DisplayXml();
        string DisplayJson();
    }

    public interface IRestaurantEntity : IProcessable, IDisplayable
    {
        int Id { get; set; }
        string Name { get; set; }
        DateTime CreatedAt { get; set; }
        DateTime UpdatedAt { get; set; }
        bool IsActive { get; set; }
    }

    // НЕДОСТАТОК 17: класс только с полями, без поведения
    // НЕДОСТАТОК 26: все поля публичные и изменяемые
    public class Customer
    {
        public int Id;
        public string FirstName;
        public string LastName;
        public string Phone;
        public string Email;
        public string Address;
        public string City;
        public string Country;
        public int LoyaltyPoints;
        public double TotalSpent;
        public DateTime RegistrationDate;
        public DateTime LastVisit;
        public string PreferredPayment;
        public bool IsVIP;
        public string Notes;

        public Customer()
        {
            RegistrationDate = DateTime.Now;
            LoyaltyPoints = 0;
            TotalSpent = 0.0;
            IsVIP = false;
        }
    }

    // НЕДОСТАТОК 4: группа данных, передаваемая везде
    public class CustomerInfo
    {
        public string FirstName;
        public string LastName;
        public string Phone;
        public string Email;
        public string Address;
        public string City;
        public string Country;
        public int LoyaltyPoints;
        public bool IsVIP;
        public string PreferredPayment;
    }

    // НЕДОСТАТОК 22:Глубокое дерево наследования, 5 уровней наследования
    public abstract class MenuItem : IRestaurantEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool IsActive { get; set; }
        public double BasePrice;
        public string Category;
        public string Description;
        public int PreparationTimeMinutes;
        public List<string> Allergens;

        public void Process() { }
        public void Validate() { }
        public void Execute() { }
        public void Finalize() { }
        public void Cleanup() { }
        public void Reset() { }
        public void Initialize() { }
        public void Configure() { }
        public string Display() => Name;
        public string DisplayShort() => Name;
        public string DisplayLong() => Name + " - " + BasePrice;
        public string DisplayHtml() => "<b>" + Name + "</b>";
        public string DisplayXml() => "<item>" + Name + "</item>";
        public string DisplayJson() => "{\"name\":\"" + Name + "\"}";
    }

    public class Dish : MenuItem
    {
        public int Calories;
        public int PortionSizeGrams;
        public List<string> Ingredients;
        public string CookingMethod;
        public bool IsVegetarian;
        public bool IsVegan;
        public bool IsGlutenFree;
    }

    public class HotDish : Dish
    {
        public int ServingTemperature;
        public bool RequiresOven;
        public bool RequiresGrill;
        public string SauceType;
    }

    public class Soup : HotDish
    {
        public bool IsCreamSoup;
        public bool HasMeatBroth;
        public string SoupBase;
        public int BoilingTimeMinutes;
    }

    // НЕДОСТАТОК 24: Разбита иерархия, холодное блюдо наследуется от горячего
    public class ColdDish : HotDish
    {
        public int ServingTemperature; // Переопределяет смысл
        public bool RequiresRefrigeration;
    }

    public class Dessert : Dish
    {
        public double SugarContentGrams;
        public bool ContainsNuts;
        public bool ContainsChocolate;
        public string DessertType;

        // НЕДОСТАТОК 16: не использует методы родителя
        public new void Validate()
        {
            if (SugarContentGrams < 0)
                throw new Exception("Sugar cannot be negative");
        }
    }

    public class Drink : MenuItem
    {
        public double VolumeMl;
        public bool IsAlcoholic;
        public double AlcoholPercent;
        public bool IsCarbonated;
        public bool IsHot;
        public string Temperature;
    }

    // НЕДОСТАТОК 8
    public abstract class MenuItemValidator
    {
        public abstract bool Validate(MenuItem item);
    }

    public class DishValidator : MenuItemValidator
    {
        public override bool Validate(MenuItem item)
        {
            if (item is Dish d)
            {
                return d.Calories > 0 && d.PortionSizeGrams > 0;
            }
            return false;
        }
    }

    public class DrinkValidator : MenuItemValidator
    {
        public override bool Validate(MenuItem item)
        {
            if (item is Drink d)
            {
                return d.VolumeMl > 0;
            }
            return false;
        }
    }

    public class DessertValidator : MenuItemValidator
    {
        public override bool Validate(MenuItem item)
        {
            if (item is Dessert d)
            {
                return d.SugarContentGrams >= 0;
            }
            return false;
        }
    }

    // НЕДОСТАТОК 10:класс меняется по многим причинам
    public class Order
    {
        public int OrderId;
        public DateTime OrderDate;
        public Customer Customer;                        // Причина 1: клиент
        public List<MenuItem> Items;                     // Причина 2: позиции
        public double Subtotal;                          // Причина 3: финансы
        public double TaxAmount;
        public double ServiceChargeAmount;
        public double DiscountAmount;
        public double TotalAmount;
        public string Status;                            // Причина 4: статус
        public string PaymentMethod;                     // Причина 5: оплата
        public DateTime PaymentDate;
        public string TableNumber;                       // Причина 6: стол
        public string WaiterName;                        // Причина 7: официант
        public List<string> SpecialRequests;             // Причина 8: запросы
        public string DeliveryAddress;                   // Причина 9: доставка
        public DateTime EstimatedDeliveryTime;
        public int LoyaltyPointsEarned;                  // Причина 10: лояльность
        public string PromoCode;
        public bool IsTakeaway;
        public string Notes;

        // НЕДОСТАТОК 13: используется только в одном методе
        public double tempDiscount;
        public double lastCalcResult;
        public string tempMessage;

        public Order()
        {
            Items = new List<MenuItem>();
            SpecialRequests = new List<string>();
            OrderDate = DateTime.Now;
            Status = "New";
        }

        // НЕДОСТАТОК 14: длинные цепочки вызовов
        public string GetCustomerCityName()
        {
            return Customer.Address.Split(',')[2].Trim();
        }

        public string GetCustomerFullName()
        {
            return Customer.FirstName + " " + Customer.LastName;
        }

        // НЕДОСТАТОК 21: 10 уровней вложенности
        public double CalculateTotal()
        {
            double total = 0;
            if (Items != null)
            {
                if (Items.Count > 0)
                {
                    foreach (var item in Items)
                    {
                        if (item != null)
                        {
                            if (item.IsActive)
                            {
                                if (item.BasePrice > 0)
                                {
                                    total += item.BasePrice;
                                    if (item is Dish)
                                    {
                                        if (((Dish)item).IsVegetarian)
                                        {
                                            total -= 5.0; // НЕДОСТАТОК 6: Magic Number
                                        }
                                    }
                                }
                                else
                                {
                                    total += 0;
                                }
                            }
                        }
                    }
                }
            }

            // НЕДОСТАТОК 6: Magic Numbers повсюду
            double tax = total * 0.18;
            double service = total * 0.10;
            double discount = 0;

            if (Customer != null)
            {
                if (Customer.IsVIP)
                {
                    discount = total * 0.15;
                }
                else if (Customer.LoyaltyPoints > 1000)
                {
                    discount = total * 0.10;
                }
                else if (Customer.LoyaltyPoints > 500)
                {
                    discount = total * 0.05;
                }
            }

            if (PromoCode != null)
            {
                if (PromoCode == "SUMMER2024")
                {
                    discount += total * 0.20;
                }
                else if (PromoCode == "WELCOME10")
                {
                    discount += 10.0;
                }
            }

            TaxAmount = tax;
            ServiceChargeAmount = service;
            DiscountAmount = discount;
            TotalAmount = total + tax + service - discount;

            // НЕДОСТАТОК 13
            tempDiscount = discount;
            lastCalcResult = TotalAmount;

            return TotalAmount;
        }
    }

    // НЕДОСТАТОК 1:класс, который делает всё
    public class RestaurantManager
    {
        // 30+ полей — НЕДОСТАТОК: слишком много ответственностей
        public List<Customer> Customers;
        public List<Order> Orders;
        public List<MenuItem> MenuItems;
        public List<string> Tables;
        public List<string> Waiters;
        public List<string> KitchenStaff;
        public List<string> Reservations;
        public List<string> Suppliers;
        public List<string> Inventory;
        public double TotalRevenue;
        public double TotalExpenses;
        public double TotalProfit;
        public int TotalOrders;
        public int TotalCustomers;
        public int TotalMenuItems;
        public bool IsOpen;
        public string CurrentShift;
        public DateTime ShiftStartTime;
        public DateTime LastOrderTime;
        public string ManagerOnDuty;
        public string RestaurantName;
        public string RestaurantAddress;
        public string RestaurantPhone;
        public int MaxCapacity;
        public int CurrentOccupancy;
        public double AverageCheck;
        public double FoodCostPercent;
        public double LaborCostPercent;
        public string Currency;
        public string TaxId;
        public DateTime EstablishmentDate;

        public RestaurantManager()
        {
            Customers = new List<Customer>();
            Orders = new List<Order>();
            MenuItems = new List<MenuItem>();
            Tables = new List<string>();
            Waiters = new List<string>();
            KitchenStaff = new List<string>();
            Reservations = new List<string>();
            Suppliers = new List<string>();
            Inventory = new List<string>();
            IsOpen = true;
            Currency = "RUB";
            EstablishmentDate = DateTime.Now;
        }

        // НЕДОСТАТОК 2: 200+ строк
        // НЕДОСТАТОК 7: дублирование валидации
        // НЕДОСТАТОК 18: огромный switch
        // НЕДОСТАТОК 19: проверки типов
        public string ProcessOrder(string operation, string param1, string param2,
                                    int param3, double param4, string param5)
        {
            string result = "";

            switch (operation)
            {
                case "addCustomer":
                    // НЕДОСТАТОК 7: та же валидация, что и ниже
                    if (param1 != null && param1 != "" && param1.Length > 0)
                    {
                        if (param1.Length > 2)
                        {
                            if (param2 != null && param2.Contains("@"))
                            {
                                Customer c = new Customer();
                                c.FirstName = param1;
                                c.Email = param2;
                                c.Phone = param5;
                                Customers.Add(c);
                                TotalCustomers++;
                                result = "Customer added: " + param1;
                            }
                            else
                            {
                                result = "Invalid email";
                            }
                        }
                        else
                        {
                            result = "Name too short";
                        }
                    }
                    else
                    {
                        result = "Invalid name";
                    }
                    break;

                case "addMenuItem":
                    if (param1 != null && param1.Length > 0)
                    {
                        if (param4 > 0)
                        {
                            MenuItem item = null;
                            // НЕДОСТАТОК 19: Проверка типа
                            if (param5 == "Dish")
                            {
                                item = new Dish { Name = param1, BasePrice = param4, Category = param2 };
                            }
                            else if (param5 == "Drink")
                            {
                                item = new Drink { Name = param1, BasePrice = param4, VolumeMl = param3 };
                            }
                            else if (param5 == "Dessert")
                            {
                                item = new Dessert { Name = param1, BasePrice = param4 };
                            }
                            else if (param5 == "Soup")
                            {
                                item = new Soup { Name = param1, BasePrice = param4 };
                            }

                            if (item != null)
                            {
                                item.Name = param1;
                                item.BasePrice = param4;
                                item.Category = param2;
                                item.IsActive = true;
                                item.CreatedAt = DateTime.Now;
                                MenuItems.Add(item);
                                TotalMenuItems++;
                                result = "Menu item added: " + param1;
                            }
                        }
                        else
                        {
                            result = "Invalid price";
                        }
                    }
                    else
                    {
                        result = "Invalid item name";
                    }
                    break;

                case "createOrder":
                    // НЕДОСТАТОК 21: Complex Conditional
                    if (param1 != null)
                    {
                        if (param3 > 0)
                        {
                            if (IsOpen)
                            {
                                if (CurrentOccupancy < MaxCapacity)
                                {
                                    Order order = new Order();
                                    order.OrderId = Orders.Count + 1;
                                    order.Status = "Created";
                                    order.TableNumber = param2;
                                    order.WaiterName = param5;
                                    order.OrderDate = DateTime.Now;

                                    // НЕДОСТАТОК 6: Magic Numbers
                                    if (param4 > 150.0)
                                    {
                                        order.IsTakeaway = false;
                                    }
                                    else
                                    {
                                        order.IsTakeaway = true;
                                    }

                                    Orders.Add(order);
                                    TotalOrders++;
                                    LastOrderTime = DateTime.Now;
                                    result = "Order created: #" + order.OrderId;
                                }
                                else
                                {
                                    result = "Restaurant is full";
                                }
                            }
                            else
                            {
                                result = "Restaurant is closed";
                            }
                        }
                        else
                        {
                            result = "Invalid table number";
                        }
                    }
                    else
                    {
                        result = "Invalid order data";
                    }
                    break;

                case "processPayment":
                    // НЕДОСТАТОК 18: вложенный switch
                    switch (param5)
                    {
                        case "Cash":
                            result = "Cash payment: " + param4;
                            TotalRevenue += param4;
                            break;
                        case "Card":
                            double cardFee = param4 * 0.02; // НЕДОСТАТОК 6: Magic Number
                            result = "Card payment: " + (param4 - cardFee);
                            TotalRevenue += param4 - cardFee;
                            break;
                        case "Online":
                            double onlineFee = param4 * 0.03;
                            result = "Online payment: " + (param4 - onlineFee);
                            TotalRevenue += param4 - onlineFee;
                            break;
                        case "Crypto":
                            result = "Crypto payment: " + param4;
                            TotalRevenue += param4;
                            break;
                        case "Loyalty":
                            result = "Loyalty points payment";
                            break;
                        default:
                            result = "Unknown payment method";
                            break;
                    }
                    break;

                case "generateReport":
                    // НЕДОСТАТОК 15: лезем во внутренности
                    result = "=== RESTAURANT REPORT ===\n";
                    result += "Total Orders: " + TotalOrders + "\n";
                    result += "Total Revenue: " + TotalRevenue + "\n";
                    result += "Total Customers: " + TotalCustomers + "\n";
                    result += "Menu Items: " + TotalMenuItems + "\n";
                    result += "Is Open: " + IsOpen + "\n";
                    result += "Manager: " + ManagerOnDuty + "\n";
                    result += "=========================\n";
                    break;

                case "kitchenOrder":
                    // НЕДОСТАТОК 15
                    result = "Kitchen received order for table " + param2;
                    break;

                case "reserveTable":
                    if (param1 != null && param3 > 0 && param3 <= 8)
                    {
                        Reservations.Add(param1 + "|" + param2 + "|" + param3);
                        result = "Table reserved: " + param2;
                    }
                    else
                    {
                        result = "Invalid reservation";
                    }
                    break;

                case "addWaiter":
                    if (param1 != null && param1.Length > 2)
                    {
                        Waiters.Add(param1);
                        result = "Waiter added: " + param1;
                    }
                    else
                    {
                        result = "Invalid waiter name";
                    }
                    break;

                case "addSupplier":
                    if (param1 != null && param2 != null)
                    {
                        Suppliers.Add(param1 + "|" + param2);
                        result = "Supplier added: " + param1;
                    }
                    else
                    {
                        result = "Invalid supplier";
                    }
                    break;

                case "updateInventory":
                    if (param1 != null && param4 > 0)
                    {
                        Inventory.Add(param1 + ":" + param4);
                        result = "Inventory updated: " + param1;
                    }
                    else
                    {
                        result = "Invalid inventory data";
                    }
                    break;

                case "applyDiscount":
                    double discount = 0;
                    if (param5 == "VIP") discount = 0.15;
                    else if (param5 == "LOYAL") discount = 0.10;
                    else if (param5 == "BIRTHDAY") discount = 0.20;
                    else if (param5 == "STUDENT") discount = 0.05;
                    result = "Discount applied: " + (discount * 100) + "%";
                    break;

                case "calculateLoyalty":
                    int points = (int)(param4 / 100); // НЕДОСТАТОК 6: Magic Number
                    result = "Loyalty points earned: " + points;
                    break;

                case "closeShift":
                    IsOpen = false;
                    CurrentShift = "Closed";
                    result = "Shift closed";
                    break;

                case "openShift":
                    IsOpen = true;
                    CurrentShift = "Open";
                    ShiftStartTime = DateTime.Now;
                    result = "Shift opened";
                    break;

                default:
                    result = "Unknown operation: " + operation;
                    break;
            }

            return result;
        }

        // НЕДОСТАТОК 11: мёртвый код
        public void UnusedMethod()
        {
            int temp = 0;
            for (int i = 0; i < 1000; i++)
            {
                temp += i;
            }
            Console.WriteLine("This is never used: " + temp);
        }

        // НЕДОСТАТОК 11: старый метод
        public double OldCalculate(double price, double tax)
        {
            return price + price * tax;
        }

        // НЕДОСТАТОК 11: мёртвый код
        public void DeprecatedReport()
        {
            Console.WriteLine("This report is deprecated");
            Console.WriteLine("Total: " + TotalRevenue);
        }

        // НЕДОСТАТОК 27: комментарии вместо кода
        public void DoStuff(int x, string y, double z)
        {
            // TODO: переделать эту логику
            // FIXME: здесь баг при x < 0
            // HACK: временное решение
            if (x > 0 && y != null && z > 0)
            {
                Console.WriteLine(x + ", " + y + ", " + z);
            }
        }

        // НЕДОСТАТОК 12: Speculative Generality — бесполезный класс
        public interface IProcessable
        {
            void Process();
        }

        public class DummyProcessor : IProcessable
        {
            public void Process() { }
        }

        // НЕДОСТАТОК: Неправильная обработка исключений
        public void RiskyOperation()
        {
            try
            {
                int result = 0;
            }
            catch (Exception)
            {
                // Пустой catch
            }
        }
    }

    // НЕДОСТАТОК 9: Middle Man — просто делегирует
    public class OrderService
    {
        private readonly RestaurantManager _manager;

        public OrderService(RestaurantManager manager)
        {
            _manager = manager;
        }

        public string CreateOrder(string table, int guests, string waiter)
        {
            // Просто делегирует, ничего не добавляет
            return _manager.ProcessOrder("createOrder", null, table, guests, 0, waiter);
        }

        public string AddCustomer(string name, string email, string phone)
        {
            // Просто делегирует
            return _manager.ProcessOrder("addCustomer", name, email, 0, 0, phone);
        }

        public string AddMenuItem(string name, string category, int portions, double price, string type)
        {
            // Просто делегирует
            return _manager.ProcessOrder("addMenuItem", name, category, portions, price, type);
        }

        public string ProcessPayment(double amount, string method)
        {
            // Просто делегирует
            return _manager.ProcessOrder("processPayment", null, null, 0, amount, method);
        }
    }

    // НЕДОСТАТОК 3: Feature Envy — метод лезет во все классы
    public class ReportGenerator
    {
        public string GenerateFullReport(Order order, Customer customer, RestaurantManager manager)
        {
            string report = "";
            report += "=== FULL REPORT ===\n";
            report += "Order ID: " + order.OrderId + "\n";
            report += "Order Date: " + order.OrderDate + "\n";
            report += "Customer: " + customer.FirstName + " " + customer.LastName + "\n";
            report += "Customer Email: " + customer.Email + "\n";
            report += "Customer Phone: " + customer.Phone + "\n";
            report += "Customer City: " + customer.City + "\n";
            report += "Customer Loyalty: " + customer.LoyaltyPoints + "\n";
            report += "Customer VIP: " + customer.IsVIP + "\n";
            report += "Customer Total Spent: " + customer.TotalSpent + "\n";
            report += "Order Status: " + order.Status + "\n";
            report += "Order Total: " + order.TotalAmount + "\n";
            report += "Order Tax: " + order.TaxAmount + "\n";
            report += "Order Discount: " + order.DiscountAmount + "\n";
            report += "Order Items: " + order.Items.Count + "\n";
            report += "Table: " + order.TableNumber + "\n";
            report += "Waiter: " + order.WaiterName + "\n";
            report += "Manager: " + manager.ManagerOnDuty + "\n";
            report += "Restaurant: " + manager.RestaurantName + "\n";
            report += "Total Revenue: " + manager.TotalRevenue + "\n";
            report += "Total Orders: " + manager.TotalOrders + "\n";
            report += "===================\n";
            return report;
        }

        public string GenerateCustomerReport(Customer customer)
        {
            string report = "";
            report += "Customer: " + customer.FirstName + " " + customer.LastName + "\n";
            report += "Email: " + customer.Email + "\n";
            report += "Phone: " + customer.Phone + "\n";
            report += "Address: " + customer.Address + "\n";
            report += "City: " + customer.City + "\n";
            report += "Country: " + customer.Country + "\n";
            report += "Loyalty: " + customer.LoyaltyPoints + "\n";
            report += "Total Spent: " + customer.TotalSpent + "\n";
            report += "VIP: " + customer.IsVIP + "\n";
            report += "Preferred Payment: " + customer.PreferredPayment + "\n";
            report += "Notes: " + customer.Notes + "\n";
            return report;
        }
    }

    // НЕДОСТАТОК 15: класс знает внутренности другого
    public class Kitchen
    {
        public string PrepareOrder(Order order)
        {
            string result = "Preparing order #" + order.OrderId + "\n";
            result += "For customer: " + order.Customer.FirstName + "\n";
            result += "Table: " + order.TableNumber + "\n";
            result += "Items:\n";
            foreach (var item in order.Items)
            {
                if (item is HotDish hd)
                {
                    result += "  - Hot: " + item.Name + " at " + hd.ServingTemperature + "°C\n";
                }
                else if (item is Drink dr)
                {
                    result += "  - Drink: " + item.Name + " " + dr.VolumeMl + "ml\n";
                }
                else if (item is Dessert ds)
                {
                    result += "  - Dessert: " + item.Name + " (sugar: " + ds.SugarContentGrams + "g)\n";
                }
                else
                {
                    result += "  - " + item.Name + "\n";
                }
            }
            result += "Special requests: " + string.Join(", ", order.SpecialRequests) + "\n";
            result += "Waiter: " + order.WaiterName + "\n";
            return result;
        }
    }

    // НЕДОСТАТОК 5: примитивы вместо объектов
    public class PaymentProcessor
    {
        // НЕДОСТАТОК 5: double для денег, string для карты
        public string ProcessPayment(double amount, string cardNumber, string cardHolder,
                                      string expiryDate, string cvv, string currency)
        {
            // НЕДОСТАТОК 6: Magic Numbers
            if (amount <= 0) return "Invalid amount";
            if (cardNumber == null || cardNumber.Length != 16) return "Invalid card";
            if (cvv == null || cvv.Length != 3) return "Invalid CVV";
            double fee = amount * 0.02;
            double tax = amount * 0.18;
            double total = amount + fee + tax;
            return "Payment processed: " + total + " " + currency;
        }

        // НЕДОСТАТОК 5: string для телефона вместо PhoneNumber
        public bool ValidatePhone(string phone)
        {
            if (phone == null) return false;
            if (phone.Length < 10) return false;
            if (phone.Length > 15) return false;
            if (!phone.StartsWith("+")) return false;
            return true;
        }

        // НЕДОСТАТОК 5: string для email вместо Email
        public bool ValidateEmail(string email)
        {
            if (email == null) return false;
            if (!email.Contains("@")) return false;
            if (!email.Contains(".")) return false;
            if (email.Length < 5) return false;
            return true;
        }
    }

    // НЕДОСТАТОК 23: циклические зависимости
    public class OrderHistory
    {
        public List<Order> Orders;
        public Customer Customer;

        public OrderHistory(Customer customer)
        {
            Customer = customer;
            Orders = new List<Order>();
        }

        public void AddOrder(Order order)
        {
            Orders.Add(order);
            // Циклическая ссылка
            order.Customer = Customer;
        }

        public double GetTotalSpent()
        {
            double total = 0;
            foreach (var order in Orders)
            {
                total += order.TotalAmount;
            }
            return total;
        }
    }
    // НЕДОСТАТОК: Неправильная обработка исключений
    public class ExceptionalOperations
    {
        public void RiskyOperation1()
        {
            try
            {
                int result = 0;
            }
            catch (Exception)
            {
                // Пустой catch — НЕДОСТАТОК
            }
        }

        public void RiskyOperation2()
        {
            try
            {
                throw new Exception("Test");
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
                throw; // Перевыбрасываем без контекста
            }
        }

        public void RiskyOperation3()
        {
            try
            {
                // Что-то делаем
            }
            catch (Exception ex)
            {
                // НЕДОСТАТОК: ловим всё подряд
                Console.WriteLine("Error: " + ex.ToString());
            }
        }
    }

    // НЕДОСТАТОК: Нечитаемые имена
    public class BadNaming
    {
        public void DoStuff(int x, string y, double z)
        {
            if (x > 0 && y != null && z > 0)
            {
                Console.WriteLine(x + ", " + y + ", " + z);
            }
        }

        public void ProcessData(List<string> l, Dictionary<string, int> d, bool f)
        {
            if (f)
            {
                foreach (var s in l)
                {
                    if (d.ContainsKey(s))
                    {
                        d[s]++;
                    }
                }
            }
        }

        public double Calc(double a, double b, double c, double d, double e)
        {
            return (a + b) * c - d / e;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== СИСТЕМА УПРАВЛЕНИЯ РЕСТОРАНОМ ===\n");
            var manager = new RestaurantManager();
            manager.RestaurantName = "Вкусно и Точка";
            manager.ManagerOnDuty = "Иван Петров";
            manager.MaxCapacity = 50;
            var orderService = new OrderService(manager);
            var reportGenerator = new ReportGenerator();
            var kitchen = new Kitchen();
            var paymentProcessor = new PaymentProcessor();
            orderService.AddCustomer("Мария", "maria@test.com", "+79991234567");
            orderService.AddMenuItem("Борщ", "Soup", 300, 250.0, "Soup");
            orderService.AddMenuItem("Стейк", "Main", 250, 890.0, "Dish");
            orderService.AddMenuItem("Тирамису", "Dessert", 150, 350.0, "Dessert");
            orderService.AddMenuItem("Кола", "Drink", 330, 150.0, "Drink");
            orderService.CreateOrder("Table 5", 2, "Анна");
            orderService.ProcessPayment(1500.0, "Card");
            string report = manager.ProcessOrder("generateReport", "", "", 0, 0, "");
            Console.WriteLine(report);
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }
    }
}