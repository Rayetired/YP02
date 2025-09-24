// ===== PROJECT STRUCTURE =====
// FESRetail/
// ├── FESRetail.csproj
// ├── Program.cs
// ├── App.axaml
// ├── App.axaml.cs
// ├── Models/
// │   ├── User.cs
// │   ├── Order.cs
// │   ├── PurchaseHistory.cs
// │   ├── Favorite.cs
// │   ├── PaymentMethod.cs
// │   └── PickupPoint.cs
// ├── ViewModels/
// │   ├── ViewModelBase.cs
// │   ├── MainWindowViewModel.cs
// │   ├── LoginViewModel.cs
// │   ├── DashboardViewModel.cs
// │   ├── OrdersViewModel.cs
// │   ├── PurchaseHistoryViewModel.cs
// │   ├── FavoritesViewModel.cs
// │   ├── PaymentMethodsViewModel.cs
// │   ├── ProfileSettingsViewModel.cs
// │   └── PickupMapViewModel.cs
// ├── Views/
// │   ├── MainWindow.axaml
// │   ├── MainWindow.axaml.cs
// │   ├── LoginWindow.axaml
// │   ├── LoginWindow.axaml.cs
// │   ├── DashboardView.axaml
// │   ├── DashboardView.axaml.cs
// │   ├── OrdersView.axaml
// │   ├── OrdersView.axaml.cs
// │   ├── PurchaseHistoryView.axaml
// │   ├── PurchaseHistoryView.axaml.cs
// │   ├── FavoritesView.axaml
// │   ├── FavoritesView.axaml.cs
// │   ├── PaymentMethodsView.axaml
// │   ├── PaymentMethodsView.axaml.cs
// │   ├── ProfileSettingsView.axaml
// │   ├── ProfileSettingsView.axaml.cs
// │   ├── PickupMapView.axaml
// │   └── PickupMapView.axaml.cs
// ├── Services/
// │   ├── DatabaseService.cs
// │   ├── AuthService.cs
// │   ├── UserService.cs
// │   └── OrderService.cs
// └── Assets/
//     └── avalonia-logo.ico

// ===== FESRetail.csproj =====
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>WinExe</OutputType>
    <TargetFramework>net8.0</TargetFramework>
    <Nullable>enable</Nullable>
    <BuiltInComInteropSupport>true</BuiltInComInteropSupport>
    <ApplicationManifest>app.manifest</ApplicationManifest>
  </PropertyGroup>

  <ItemGroup>
    <PackageReference Include="Avalonia" Version="11.0.10" />
    <PackageReference Include="Avalonia.Desktop" Version="11.0.10" />
    <PackageReference Include="Avalonia.Themes.Fluent" Version="11.0.10" />
    <PackageReference Include="Avalonia.Fonts.Inter" Version="11.0.10" />
    <PackageReference Include="Avalonia.ReactiveUI" Version="11.0.10" />
    <PackageReference Include="CommunityToolkit.Mvvm" Version="8.2.2" />
    <PackageReference Include="Microsoft.Data.Sqlite" Version="8.0.0" />
    <PackageReference Include="Mapsui.Avalonia" Version="4.1.1" />
    <PackageReference Include="System.Data.SQLite" Version="1.0.118" />
  </ItemGroup>
</Project>

// ===== Program.cs =====
using Avalonia;
using Avalonia.ReactiveUI;
using System;

namespace FESRetail;

class Program
{
    [STAThread]
    public static void Main(string[] args) => BuildAvaloniaApp()
        .StartWithClassicDesktopLifetime(args);

    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
            .WithInterFont()
            .LogToTrace()
            .UseReactiveUI();
}

// ===== App.axaml =====
<Application xmlns="https://github.com/avaloniaui"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             x:Class="FESRetail.App"
             RequestedThemeVariant="Light">
    <Application.Styles>
        <FluentTheme />
        <StyleInclude Source="avares://Avalonia.Controls.DataGrid/Themes/Fluent.xaml"/>
    </Application.Styles>

    <Application.Resources>
        <SolidColorBrush x:Key="PrimaryColor">#2563eb</SolidColorBrush>
        <SolidColorBrush x:Key="SecondaryColor">#64748b</SolidColorBrush>
        <SolidColorBrush x:Key="AccentColor">#3b82f6</SolidColorBrush>
        <SolidColorBrush x:Key="SuccessColor">#10b981</SolidColorBrush>
        <SolidColorBrush x:Key="WarningColor">#f59e0b</SolidColorBrush>
        <SolidColorBrush x:Key="DangerColor">#ef4444</SolidColorBrush>
    </Application.Resources>
</Application>

// ===== App.axaml.cs =====
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using FESRetail.Services;
using FESRetail.Views;

namespace FESRetail;

public partial class App : Application
{
    public override void Initialize()
    {
        AvaloniaXamlLoader.Load(this);
    }

    public override void OnFrameworkInitializationCompleted()
    {
        // Initialize database
        var dbService = new DatabaseService();
        dbService.InitializeDatabase();

        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            desktop.MainWindow = new LoginWindow();
        }

        base.OnFrameworkInitializationCompleted();
    }
}

// ===== Models/User.cs =====
namespace FESRetail.Models;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role { get; set; } = "User"; // User, Moderator, Admin
    public string FullName { get; set; } = string.Empty;
    public int BonusPoints { get; set; }
    public string Phone { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? LastLoginAt { get; set; }
}

// ===== Models/Order.cs =====
namespace FESRetail.Models;

public class Order
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Status { get; set; } = "Processing"; // Processing, InTransit, Delivered, Cancelled
    public DateTime? ExpectedDate { get; set; }
    public decimal Sum { get; set; }
    public DateTime CreatedAt { get; set; }
    public string DeliveryAddress { get; set; } = string.Empty;
    public string PickupPointId { get; set; } = string.Empty;
}

// ===== Models/PurchaseHistory.cs =====
namespace FESRetail.Models;

public class PurchaseHistory
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int OrderId { get; set; }
    public DateTime Date { get; set; }
    public decimal Sum { get; set; }
    public string Status { get; set; } = string.Empty;
    public string OrderNumber { get; set; } = string.Empty;
}

// ===== Models/Favorite.cs =====
namespace FESRetail.Models;

public class Favorite
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public string ItemId { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public DateTime AddedAt { get; set; }
}

// ===== Models/PaymentMethod.cs =====
namespace FESRetail.Models;

public class PaymentMethod
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public string Type { get; set; } = string.Empty; // Card, PayPal, etc.
    public string CardNumber { get; set; } = string.Empty; // Masked
    public bool IsDefault { get; set; }
    public DateTime AddedAt { get; set; }
}

// ===== Models/PickupPoint.cs =====
namespace FESRetail.Models;

public class PickupPoint
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty; // XC, СИН, RE, MO
    public string Name { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public string WorkingHours { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
}

// ===== Services/DatabaseService.cs =====
using System;
using System.Data.SQLite;
using System.IO;
using FESRetail.Models;
using System.Collections.Generic;

namespace FESRetail.Services;

public class DatabaseService
{
    private readonly string _connectionString;
    private readonly string _dbPath;

    public DatabaseService()
    {
        _dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "FESRetail", "fesretail.db");
        var directory = Path.GetDirectoryName(_dbPath);
        if (!Directory.Exists(directory))
            Directory.CreateDirectory(directory!);

        _connectionString = $"Data Source={_dbPath};Version=3;";
    }

    public void InitializeDatabase()
    {
        using var connection = new SQLiteConnection(_connectionString);
        connection.Open();

        // Create Users table
        var createUsersTable = @"
            CREATE TABLE IF NOT EXISTS Users (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Email TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                Role TEXT DEFAULT 'User',
                FullName TEXT,
                BonusPoints INTEGER DEFAULT 0,
                Phone TEXT,
                CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                LastLoginAt DATETIME
            )";

        // Create Orders table
        var createOrdersTable = @"
            CREATE TABLE IF NOT EXISTS Orders (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                Number TEXT NOT NULL,
                Status TEXT DEFAULT 'Processing',
                ExpectedDate DATETIME,
                Sum REAL NOT NULL,
                CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                DeliveryAddress TEXT,
                PickupPointId TEXT,
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            )";

        // Create PurchaseHistory table
        var createPurchaseHistoryTable = @"
            CREATE TABLE IF NOT EXISTS PurchaseHistory (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                OrderId INTEGER NOT NULL,
                Date DATETIME DEFAULT CURRENT_TIMESTAMP,
                Sum REAL NOT NULL,
                Status TEXT,
                OrderNumber TEXT,
                FOREIGN KEY (UserId) REFERENCES Users(Id),
                FOREIGN KEY (OrderId) REFERENCES Orders(Id)
            )";

        // Create Favorites table
        var createFavoritesTable = @"
            CREATE TABLE IF NOT EXISTS Favorites (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                ItemName TEXT NOT NULL,
                ItemId TEXT NOT NULL,
                ImageUrl TEXT,
                Price REAL,
                AddedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            )";

        // Create PaymentMethods table
        var createPaymentMethodsTable = @"
            CREATE TABLE IF NOT EXISTS PaymentMethods (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                UserId INTEGER NOT NULL,
                Type TEXT NOT NULL,
                CardNumber TEXT,
                IsDefault INTEGER DEFAULT 0,
                AddedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
                FOREIGN KEY (UserId) REFERENCES Users(Id)
            )";

        // Create PickupPoints table
        var createPickupPointsTable = @"
            CREATE TABLE IF NOT EXISTS PickupPoints (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Brand TEXT NOT NULL,
                Name TEXT NOT NULL,
                Address TEXT NOT NULL,
                Latitude REAL NOT NULL,
                Longitude REAL NOT NULL,
                WorkingHours TEXT,
                Phone TEXT
            )";

        using (var cmd = new SQLiteCommand(createUsersTable, connection))
            cmd.ExecuteNonQuery();
        using (var cmd = new SQLiteCommand(createOrdersTable, connection))
            cmd.ExecuteNonQuery();
        using (var cmd = new SQLiteCommand(createPurchaseHistoryTable, connection))
            cmd.ExecuteNonQuery();
        using (var cmd = new SQLiteCommand(createFavoritesTable, connection))
            cmd.ExecuteNonQuery();
        using (var cmd = new SQLiteCommand(createPaymentMethodsTable, connection))
            cmd.ExecuteNonQuery();
        using (var cmd = new SQLiteCommand(createPickupPointsTable, connection))
            cmd.ExecuteNonQuery();

        // Insert sample pickup points
        InsertSamplePickupPoints(connection);
    }

    private void InsertSamplePickupPoints(SQLiteConnection connection)
    {
        var checkQuery = "SELECT COUNT(*) FROM PickupPoints";
        using var checkCmd = new SQLiteCommand(checkQuery, connection);
        var count = Convert.ToInt32(checkCmd.ExecuteScalar());
        
        if (count == 0)
        {
            var insertQuery = @"
                INSERT INTO PickupPoints (Brand, Name, Address, Latitude, Longitude, WorkingHours, Phone)
                VALUES 
                (@Brand, @Name, @Address, @Latitude, @Longitude, @WorkingHours, @Phone)";

            var pickupPoints = new List<PickupPoint>
            {
                new() { Brand = "XC", Name = "ХС Москва Центр", Address = "Москва, ул. Тверская, 12", Latitude = 55.7558, Longitude = 37.6173, WorkingHours = "10:00-22:00", Phone = "+7 495 123-45-67" },
                new() { Brand = "XC", Name = "ХС Санкт-Петербург", Address = "Санкт-Петербург, Невский пр., 88", Latitude = 59.9311, Longitude = 30.3609, WorkingHours = "10:00-21:00", Phone = "+7 812 234-56-78" },
                new() { Brand = "СИН", Name = "СИН Москва Юг", Address = "Москва, ул. Каширская, 26", Latitude = 55.6536, Longitude = 37.6456, WorkingHours = "09:00-21:00", Phone = "+7 495 345-67-89" },
                new() { Brand = "СИН", Name = "СИН Екатеринбург", Address = "Екатеринбург, ул. Ленина, 50", Latitude = 56.8389, Longitude = 60.6057, WorkingHours = "10:00-20:00", Phone = "+7 343 456-78-90" },
                new() { Brand = "RE", Name = "RE Новосибирск", Address = "Новосибирск, Красный пр., 101", Latitude = 55.0084, Longitude = 82.9357, WorkingHours = "10:00-21:00", Phone = "+7 383 567-89-01" },
                new() { Brand = "RE", Name = "RE Казань", Address = "Казань, ул. Баумана, 44", Latitude = 55.7887, Longitude = 49.1221, WorkingHours = "09:00-22:00", Phone = "+7 843 678-90-12" },
                new() { Brand = "MO", Name = "MO Нижний Новгород", Address = "Нижний Новгород, ул. Большая Покровская, 82", Latitude = 56.3269, Longitude = 44.0075, WorkingHours = "10:00-20:00", Phone = "+7 831 789-01-23" },
                new() { Brand = "MO", Name = "MO Самара", Address = "Самара, ул. Ленинградская, 75", Latitude = 53.1836, Longitude = 50.0919, WorkingHours = "09:00-21:00", Phone = "+7 846 890-12-34" }
            };

            foreach (var point in pickupPoints)
            {
                using var cmd = new SQLiteCommand(insertQuery, connection);
                cmd.Parameters.AddWithValue("@Brand", point.Brand);
                cmd.Parameters.AddWithValue("@Name", point.Name);
                cmd.Parameters.AddWithValue("@Address", point.Address);
                cmd.Parameters.AddWithValue("@Latitude", point.Latitude);
                cmd.Parameters.AddWithValue("@Longitude", point.Longitude);
                cmd.Parameters.AddWithValue("@WorkingHours", point.WorkingHours);
                cmd.Parameters.AddWithValue("@Phone", point.Phone);
                cmd.ExecuteNonQuery();
            }
        }
    }

    public SQLiteConnection GetConnection()
    {
        return new SQLiteConnection(_connectionString);
    }
}

// ===== Services/AuthService.cs =====
using System;
using System.Security.Cryptography;
using System.Text;
using System.Data.SQLite;
using FESRetail.Models;

namespace FESRetail.Services;

public class AuthService
{
    private readonly DatabaseService _dbService;
    private static User? _currentUser;

    public static User? CurrentUser => _currentUser;

    public AuthService()
    {
        _dbService = new DatabaseService();
    }

    public string HashPassword(string password)
    {
        using var sha256 = SHA256.Create();
        var hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
        return BitConverter.ToString(hashedBytes).Replace("-", "").ToLower();
    }

    public bool Register(string email, string password, string fullName, string phone)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"INSERT INTO Users (Email, PasswordHash, FullName, Phone, Role, BonusPoints, CreatedAt)
                         VALUES (@Email, @PasswordHash, @FullName, @Phone, 'User', 1000, @CreatedAt)";

            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Phone", phone);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public User? Login(string email, string password)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "SELECT * FROM Users WHERE Email = @Email AND PasswordHash = @PasswordHash";
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@PasswordHash", HashPassword(password));

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                _currentUser = new User
                {
                    Id = Convert.ToInt32(reader["Id"]),
                    Email = reader["Email"].ToString()!,
                    PasswordHash = reader["PasswordHash"].ToString()!,
                    Role = reader["Role"].ToString()!,
                    FullName = reader["FullName"]?.ToString() ?? string.Empty,
                    BonusPoints = Convert.ToInt32(reader["BonusPoints"]),
                    Phone = reader["Phone"]?.ToString() ?? string.Empty
                };

                // Update last login
                var updateQuery = "UPDATE Users SET LastLoginAt = @LastLoginAt WHERE Id = @Id";
                using var updateCmd = new SQLiteCommand(updateQuery, connection);
                updateCmd.Parameters.AddWithValue("@LastLoginAt", DateTime.Now);
                updateCmd.Parameters.AddWithValue("@Id", _currentUser.Id);
                updateCmd.ExecuteNonQuery();

                return _currentUser;
            }
        }
        catch
        {
            // Log error
        }

        return null;
    }

    public void Logout()
    {
        _currentUser = null;
    }
}

// ===== Services/UserService.cs =====
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using FESRetail.Models;

namespace FESRetail.Services;

public class UserService
{
    private readonly DatabaseService _dbService;

    public UserService()
    {
        _dbService = new DatabaseService();
    }

    public List<User> GetAllUsers()
    {
        var users = new List<User>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = "SELECT * FROM Users";
        using var cmd = new SQLiteCommand(query, connection);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            users.Add(new User
            {
                Id = Convert.ToInt32(reader["Id"]),
                Email = reader["Email"].ToString()!,
                Role = reader["Role"].ToString()!,
                FullName = reader["FullName"]?.ToString() ?? string.Empty,
                BonusPoints = Convert.ToInt32(reader["BonusPoints"]),
                Phone = reader["Phone"]?.ToString() ?? string.Empty
            });
        }

        return users;
    }

    public bool UpdateUserRole(int userId, string newRole)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Users SET Role = @Role WHERE Id = @Id";
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Role", newRole);
            cmd.Parameters.AddWithValue("@Id", userId);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool UpdateUserProfile(User user)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"UPDATE Users 
                         SET FullName = @FullName, Phone = @Phone, Email = @Email 
                         WHERE Id = @Id";

            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Phone", user.Phone);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Id", user.Id);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool AddBonusPoints(int userId, int points)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Users SET BonusPoints = BonusPoints + @Points WHERE Id = @Id";
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Points", points);
            cmd.Parameters.AddWithValue("@Id", userId);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }
}

// ===== Services/OrderService.cs =====
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using FESRetail.Models;

namespace FESRetail.Services;

public class OrderService
{
    private readonly DatabaseService _dbService;

    public OrderService()
    {
        _dbService = new DatabaseService();
    }

    public List<Order> GetUserOrders(int userId)
    {
        var orders = new List<Order>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = "SELECT * FROM Orders WHERE UserId = @UserId ORDER BY CreatedAt DESC";
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Number = reader["Number"].ToString()!,
                Status = reader["Status"].ToString()!,
                ExpectedDate = reader["ExpectedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ExpectedDate"]) : null,
                Sum = Convert.ToDecimal(reader["Sum"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"]),
                DeliveryAddress = reader["DeliveryAddress"]?.ToString() ?? string.Empty,
                PickupPointId = reader["PickupPointId"]?.ToString() ?? string.Empty
            });
        }

        return orders;
    }

    public List<Order> GetActiveOrders(int userId)
    {
        var orders = new List<Order>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = @"SELECT * FROM Orders 
                     WHERE UserId = @UserId AND Status IN ('Processing', 'InTransit')
                     ORDER BY CreatedAt DESC";
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            orders.Add(new Order
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Number = reader["Number"].ToString()!,
                Status = reader["Status"].ToString()!,
                ExpectedDate = reader["ExpectedDate"] != DBNull.Value ? Convert.ToDateTime(reader["ExpectedDate"]) : null,
                Sum = Convert.ToDecimal(reader["Sum"]),
                CreatedAt = Convert.ToDateTime(reader["CreatedAt"])
            });
        }

        return orders;
    }

    public bool CreateOrder(Order order)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            // Generate order number
            order.Number = $"№{Random.Shared.Next(100000, 999999)}";

            var query = @"INSERT INTO Orders (UserId, Number, Status, ExpectedDate, Sum, DeliveryAddress, PickupPointId)
                         VALUES (@UserId, @Number, @Status, @ExpectedDate, @Sum, @DeliveryAddress, @PickupPointId)";

            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserId", order.UserId);
            cmd.Parameters.AddWithValue("@Number", order.Number);
            cmd.Parameters.AddWithValue("@Status", order.Status);
            cmd.Parameters.AddWithValue("@ExpectedDate", order.ExpectedDate ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@Sum", order.Sum);
            cmd.Parameters.AddWithValue("@DeliveryAddress", order.DeliveryAddress);
            cmd.Parameters.AddWithValue("@PickupPointId", order.PickupPointId);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public bool UpdateOrderStatus(int orderId, string newStatus)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Orders SET Status = @Status WHERE Id = @Id";
            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@Status", newStatus);
            cmd.Parameters.AddWithValue("@Id", orderId);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<PurchaseHistory> GetPurchaseHistory(int userId)
    {
        var history = new List<PurchaseHistory>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = @"SELECT o.* FROM Orders o 
                     WHERE o.UserId = @UserId AND o.Status = 'Delivered'
                     ORDER BY o.CreatedAt DESC";
        
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            history.Add(new PurchaseHistory
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                OrderId = Convert.ToInt32(reader["Id"]),
                Date = Convert.ToDateTime(reader["CreatedAt"]),
                Sum = Convert.ToDecimal(reader["Sum"]),
                Status = "Доставлен",
                OrderNumber = reader["Number"].ToString()!
            });
        }

        return history;
    }

    public List<PickupPoint> GetPickupPoints(string? brand = null)
    {
        var points = new List<PickupPoint>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = brand != null 
            ? "SELECT * FROM PickupPoints WHERE Brand = @Brand"
            : "SELECT * FROM PickupPoints";

        using var cmd = new SQLiteCommand(query, connection);
        if (brand != null)
            cmd.Parameters.AddWithValue("@Brand", brand);

        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            points.Add(new PickupPoint
            {
                Id = Convert.ToInt32(reader["Id"]),
                Brand = reader["Brand"].ToString()!,
                Name = reader["Name"].ToString()!,
                Address = reader["Address"].ToString()!,
                Latitude = Convert.ToDouble(reader["Latitude"]),
                Longitude = Convert.ToDouble(reader["Longitude"]),
                WorkingHours = reader["WorkingHours"]?.ToString() ?? string.Empty,
                Phone = reader["Phone"]?.ToString() ?? string.Empty
            });
        }

        return points;
    }

    public List<Favorite> GetFavorites(int userId)
    {
        var favorites = new List<Favorite>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = "SELECT * FROM Favorites WHERE UserId = @UserId ORDER BY AddedAt DESC";
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            favorites.Add(new Favorite
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                ItemName = reader["ItemName"].ToString()!,
                ItemId = reader["ItemId"].ToString()!,
                ImageUrl = reader["ImageUrl"]?.ToString() ?? string.Empty,
                Price = Convert.ToDecimal(reader["Price"]),
                AddedAt = Convert.ToDateTime(reader["AddedAt"])
            });
        }

        return favorites;
    }

    public bool AddToFavorites(Favorite favorite)
    {
        try
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"INSERT INTO Favorites (UserId, ItemName, ItemId, ImageUrl, Price)
                         VALUES (@UserId, @ItemName, @ItemId, @ImageUrl, @Price)";

            using var cmd = new SQLiteCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserId", favorite.UserId);
            cmd.Parameters.AddWithValue("@ItemName", favorite.ItemName);
            cmd.Parameters.AddWithValue("@ItemId", favorite.ItemId);
            cmd.Parameters.AddWithValue("@ImageUrl", favorite.ImageUrl);
            cmd.Parameters.AddWithValue("@Price", favorite.Price);

            cmd.ExecuteNonQuery();
            return true;
        }
        catch
        {
            return false;
        }
    }

    public List<PaymentMethod> GetPaymentMethods(int userId)
    {
        var methods = new List<PaymentMethod>();

        using var connection = _dbService.GetConnection();
        connection.Open();

        var query = "SELECT * FROM PaymentMethods WHERE UserId = @UserId ORDER BY IsDefault DESC";
        using var cmd = new SQLiteCommand(query, connection);
        cmd.Parameters.AddWithValue("@UserId", userId);
        using var reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            methods.Add(new PaymentMethod
            {
                Id = Convert.ToInt32(reader["Id"]),
                UserId = Convert.ToInt32(reader["UserId"]),
                Type = reader["Type"].ToString()!,
                CardNumber = reader["CardNumber"]?.ToString() ?? string.Empty,
                IsDefault = Convert.ToBoolean(reader["IsDefault"]),
                AddedAt = Convert.ToDateTime(reader["AddedAt"])
            });
        }

        return methods;
    }
}

// ===== ViewModels/ViewModelBase.cs =====
using CommunityToolkit.Mvvm.ComponentModel;

namespace FESRetail.ViewModels;

public partial class ViewModelBase : ObservableObject
{
}

// ===== ViewModels/MainWindowViewModel.cs =====
using System;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class MainWindowViewModel : ViewModelBase
{
    [ObservableProperty]
    private ViewModelBase _currentViewModel;

    [ObservableProperty]
    private string _userFullName = string.Empty;

    [ObservableProperty]
    private string _userEmail = string.Empty;

    [ObservableProperty]
    private int _bonusPoints;

    [ObservableProperty]
    private string _userRole = string.Empty;

    private readonly DashboardViewModel _dashboardViewModel;
    private readonly OrdersViewModel _ordersViewModel;
    private readonly PurchaseHistoryViewModel _purchaseHistoryViewModel;
    private readonly FavoritesViewModel _favoritesViewModel;
    private readonly PaymentMethodsViewModel _paymentMethodsViewModel;
    private readonly ProfileSettingsViewModel _profileSettingsViewModel;
    private readonly PickupMapViewModel _pickupMapViewModel;

    public MainWindowViewModel()
    {
        _dashboardViewModel = new DashboardViewModel();
        _ordersViewModel = new OrdersViewModel();
        _purchaseHistoryViewModel = new PurchaseHistoryViewModel();
        _favoritesViewModel = new FavoritesViewModel();
        _paymentMethodsViewModel = new PaymentMethodsViewModel();
        _profileSettingsViewModel = new ProfileSettingsViewModel();
        _pickupMapViewModel = new PickupMapViewModel();

        CurrentViewModel = _dashboardViewModel;

        LoadUserInfo();
    }

    private void LoadUserInfo()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            UserFullName = user.FullName;
            UserEmail = user.Email;
            BonusPoints = user.BonusPoints;
            UserRole = user.Role;
        }
    }

    [RelayCommand]
    private void NavigateToDashboard()
    {
        CurrentViewModel = _dashboardViewModel;
    }

    [RelayCommand]
    private void NavigateToOrders()
    {
        CurrentViewModel = _ordersViewModel;
    }

    [RelayCommand]
    private void NavigateToPurchaseHistory()
    {
        CurrentViewModel = _purchaseHistoryViewModel;
    }

    [RelayCommand]
    private void NavigateToFavorites()
    {
        CurrentViewModel = _favoritesViewModel;
    }

    [RelayCommand]
    private void NavigateToPaymentMethods()
    {
        CurrentViewModel = _paymentMethodsViewModel;
    }

    [RelayCommand]
    private void NavigateToProfileSettings()
    {
        CurrentViewModel = _profileSettingsViewModel;
    }

    [RelayCommand]
    private void NavigateToPickupMap()
    {
        CurrentViewModel = _pickupMapViewModel;
    }

    [RelayCommand]
    private void Logout()
    {
        var authService = new AuthService();
        authService.Logout();
        // Application will handle navigation to login window
    }
}

// ===== ViewModels/LoginViewModel.cs =====
using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class LoginViewModel : ViewModelBase
{
    private readonly AuthService _authService;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _password = string.Empty;

    [ObservableProperty]
    private string _registerEmail = string.Empty;

    [ObservableProperty]
    private string _registerPassword = string.Empty;

    [ObservableProperty]
    private string _registerConfirmPassword = string.Empty;

    [ObservableProperty]
    private string _registerFullName = string.Empty;

    [ObservableProperty]
    private string _registerPhone = string.Empty;

    [ObservableProperty]
    private bool _rememberMe;

    [ObservableProperty]
    private bool _isLoginMode = true;

    [ObservableProperty]
    private string _errorMessage = string.Empty;

    public LoginViewModel()
    {
        _authService = new AuthService();
    }

    [RelayCommand]
    private async Task Login()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "Введите email и пароль";
            return;
        }

        var user = _authService.Login(Email, Password);
        if (user != null)
        {
            // Login successful - main window will handle navigation
            OnLoginSuccess?.Invoke();
        }
        else
        {
            ErrorMessage = "Неверный email или пароль";
        }
    }

    [RelayCommand]
    private async Task Register()
    {
        ErrorMessage = string.Empty;

        if (string.IsNullOrWhiteSpace(RegisterEmail) || 
            string.IsNullOrWhiteSpace(RegisterPassword) ||
            string.IsNullOrWhiteSpace(RegisterFullName))
        {
            ErrorMessage = "Заполните все обязательные поля";
            return;
        }

        if (RegisterPassword != RegisterConfirmPassword)
        {
            ErrorMessage = "Пароли не совпадают";
            return;
        }

        if (RegisterPassword.Length < 6)
        {
            ErrorMessage = "Пароль должен содержать минимум 6 символов";
            return;
        }

        if (_authService.Register(RegisterEmail, RegisterPassword, RegisterFullName, RegisterPhone))
        {
            // Registration successful - auto login
            var user = _authService.Login(RegisterEmail, RegisterPassword);
            if (user != null)
            {
                OnLoginSuccess?.Invoke();
            }
        }
        else
        {
            ErrorMessage = "Email уже зарегистрирован";
        }
    }

    [RelayCommand]
    private void SwitchMode()
    {
        IsLoginMode = !IsLoginMode;
        ErrorMessage = string.Empty;
    }

    public event Action? OnLoginSuccess;
}

// ===== ViewModels/DashboardViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<Order> _activeOrders;

    [ObservableProperty]
    private ObservableCollection<PurchaseHistory> _recentPurchases;

    [ObservableProperty]
    private int _bonusPoints;

    [ObservableProperty]
    private double _bonusProgress;

    public DashboardViewModel()
    {
        _orderService = new OrderService();
        ActiveOrders = new ObservableCollection<Order>();
        RecentPurchases = new ObservableCollection<PurchaseHistory>();

        LoadData();
    }

    private void LoadData()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            BonusPoints = user.BonusPoints;
            BonusProgress = (user.BonusPoints % 5000) / 5000.0;

            var activeOrders = _orderService.GetActiveOrders(user.Id);
            ActiveOrders.Clear();
            foreach (var order in activeOrders)
            {
                ActiveOrders.Add(order);
            }

            var history = _orderService.GetPurchaseHistory(user.Id);
            RecentPurchases.Clear();
            foreach (var purchase in history.Take(5))
            {
                RecentPurchases.Add(purchase);
            }
        }
    }
}

// ===== ViewModels/OrdersViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class OrdersViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<Order> _orders;

    [ObservableProperty]
    private Order? _selectedOrder;

    [ObservableProperty]
    private bool _canEditOrders;

    public OrdersViewModel()
    {
        _orderService = new OrderService();
        Orders = new ObservableCollection<Order>();

        LoadOrders();
        CheckPermissions();
    }

    private void LoadOrders()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var orders = _orderService.GetUserOrders(user.Id);
            Orders.Clear();
            foreach (var order in orders)
            {
                Orders.Add(order);
            }
        }
    }

    private void CheckPermissions()
    {
        var user = AuthService.CurrentUser;
        CanEditOrders = user?.Role == "Moderator" || user?.Role == "Admin";
    }

    [RelayCommand]
    private void UpdateOrderStatus(string newStatus)
    {
        if (SelectedOrder != null && CanEditOrders)
        {
            _orderService.UpdateOrderStatus(SelectedOrder.Id, newStatus);
            SelectedOrder.Status = newStatus;
            LoadOrders();
        }
    }

    [RelayCommand]
    private void CreateNewOrder()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var newOrder = new Order
            {
                UserId = user.Id,
                Status = "Processing",
                Sum = Random.Shared.Next(1000, 50000),
                ExpectedDate = DateTime.Now.AddDays(Random.Shared.Next(3, 14))
            };

            _orderService.CreateOrder(newOrder);
            LoadOrders();
        }
    }
}

// ===== ViewModels/PurchaseHistoryViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class PurchaseHistoryViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<PurchaseHistory> _purchases;

    [ObservableProperty]
    private PurchaseHistory? _selectedPurchase;

    public PurchaseHistoryViewModel()
    {
        _orderService = new OrderService();
        Purchases = new ObservableCollection<PurchaseHistory>();

        LoadPurchases();
    }

    private void LoadPurchases()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var history = _orderService.GetPurchaseHistory(user.Id);
            Purchases.Clear();
            foreach (var purchase in history)
            {
                Purchases.Add(purchase);
            }
        }
    }
}

// ===== ViewModels/FavoritesViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class FavoritesViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<Favorite> _favorites;

    public FavoritesViewModel()
    {
        _orderService = new OrderService();
        Favorites = new ObservableCollection<Favorite>();

        LoadFavorites();
    }

    private void LoadFavorites()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var favorites = _orderService.GetFavorites(user.Id);
            Favorites.Clear();
            foreach (var favorite in favorites)
            {
                Favorites.Add(favorite);
            }
        }
    }

    [RelayCommand]
    private void AddTestFavorite()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var favorite = new Favorite
            {
                UserId = user.Id,
                ItemName = $"Товар {Random.Shared.Next(1, 100)}",
                ItemId = Guid.NewGuid().ToString(),
                Price = Random.Shared.Next(500, 10000)
            };

            _orderService.AddToFavorites(favorite);
            LoadFavorites();
        }
    }
}

// ===== ViewModels/PaymentMethodsViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class PaymentMethodsViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<PaymentMethod> _paymentMethods;

    public PaymentMethodsViewModel()
    {
        _orderService = new OrderService();
        PaymentMethods = new ObservableCollection<PaymentMethod>();

        LoadPaymentMethods();
    }

    private void LoadPaymentMethods()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            var methods = _orderService.GetPaymentMethods(user.Id);
            PaymentMethods.Clear();
            foreach (var method in methods)
            {
                PaymentMethods.Add(method);
            }
        }
    }
}

// ===== ViewModels/ProfileSettingsViewModel.cs =====
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class ProfileSettingsViewModel : ViewModelBase
{
    private readonly UserService _userService;

    [ObservableProperty]
    private string _fullName = string.Empty;

    [ObservableProperty]
    private string _email = string.Empty;

    [ObservableProperty]
    private string _phone = string.Empty;

    [ObservableProperty]
    private string _statusMessage = string.Empty;

    public ProfileSettingsViewModel()
    {
        _userService = new UserService();
        LoadProfile();
    }

    private void LoadProfile()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            FullName = user.FullName;
            Email = user.Email;
            Phone = user.Phone;
        }
    }

    [RelayCommand]
    private void SaveProfile()
    {
        var user = AuthService.CurrentUser;
        if (user != null)
        {
            user.FullName = FullName;
            user.Email = Email;
            user.Phone = Phone;

            if (_userService.UpdateUserProfile(user))
            {
                StatusMessage = "Профиль успешно обновлен";
            }
            else
            {
                StatusMessage = "Ошибка при обновлении профиля";
            }
        }
    }
}

// ===== ViewModels/PickupMapViewModel.cs =====
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FESRetail.Models;
using FESRetail.Services;

namespace FESRetail.ViewModels;

public partial class PickupMapViewModel : ViewModelBase
{
    private readonly OrderService _orderService;

    [ObservableProperty]
    private ObservableCollection<PickupPoint> _pickupPoints;

    [ObservableProperty]
    private PickupPoint? _selectedPoint;

    [ObservableProperty]
    private string _selectedBrand = "Все";

    public ObservableCollection<string> Brands { get; } = new()
    {
        "Все", "XC", "СИН", "RE", "MO"
    };

    public PickupMapViewModel()
    {
        _orderService = new OrderService();
        PickupPoints = new ObservableCollection<PickupPoint>();

        LoadPickupPoints();
    }

    private void LoadPickupPoints()
    {
        var brand = SelectedBrand == "Все" ? null : SelectedBrand;
        var points = _orderService.GetPickupPoints(brand);
        
        PickupPoints.Clear();
        foreach (var point in points)
        {
            PickupPoints.Add(point);
        }
    }

    [RelayCommand]
    private void FilterByBrand(string brand)
    {
        SelectedBrand = brand;
        LoadPickupPoints();
    }

    partial void OnSelectedBrandChanged(string value)
    {
        LoadPickupPoints();
    }
}