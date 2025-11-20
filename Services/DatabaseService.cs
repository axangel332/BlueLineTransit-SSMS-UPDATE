using SQLite;
using BlueLineTransit_FinalProject.Models;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace BlueLineTransit_FinalProject.Services
{
    public class DatabaseService
    {
        private SQLiteAsyncConnection? _database;

        public async Task<SQLiteAsyncConnection> GetDatabaseAsync()
        {
            if (_database != null)
                return _database;

            var databasePath = Path.Combine(FileSystem.AppDataDirectory, "bluelinetransit.db");
            _database = new SQLiteAsyncConnection(databasePath);
            
            // Create tables
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Driver>();
            await _database.CreateTableAsync<Vehicle>();
            await _database.CreateTableAsync<Client>();
            await _database.CreateTableAsync<Order>();
            
            // Seed initial user if database is empty
            var userCount = await _database.Table<User>().CountAsync();
            if (userCount == 0)
            {
                await SeedInitialUserAsync();
            }

            // Remove dummy users if they exist
            await RemoveDummyUsersAsync(_database);

            // Remove dummy orders if they exist
            await RemoveDummyOrdersAsync(_database);
            
            // Seed sample orders and related data if needed
            var orderCount = await _database.Table<Order>().CountAsync();
            if (orderCount == 0)
            {
                await SeedSampleOrdersAsync(_database);
            }

            return _database;
        }

        private async Task SeedSampleOrdersAsync(SQLiteAsyncConnection db)
        {
            // Sample orders removed - no dummy data
            var sampleOrders = new List<Order>();

            foreach (var order in sampleOrders)
            {
                await db.InsertAsync(order);
            }
        }

        private async Task RemoveDummyOrdersAsync(SQLiteAsyncConnection db)
        {
            // Remove dummy orders ORD-001, ORD-002, ORD-003 if they exist
            var dummyOrderIds = new[] { "ORD-001", "ORD-002", "ORD-003" };
            foreach (var orderId in dummyOrderIds)
            {
                var order = await db.Table<Order>()
                    .Where(o => o.OrderId == orderId)
                    .FirstOrDefaultAsync();
                if (order != null)
                {
                    await db.DeleteAsync(order);
                }
            }
        }

        private async Task RemoveDummyUsersAsync(SQLiteAsyncConnection db)
        {
            // Remove dummy users USR-003, USR-004, USR-005 if they exist
            var dummyUserIds = new[] { "USR-003", "USR-004", "USR-005" };
            foreach (var userId in dummyUserIds)
            {
                var user = await db.Table<User>()
                    .Where(u => u.UserId == userId)
                    .FirstOrDefaultAsync();
                if (user != null)
                {
                    await db.DeleteAsync(user);
                }
            }
        }

        private async Task SeedInitialUserAsync()
        {
            // Create a default admin user (password: Admin123!)
            var defaultUser = new User
            {
                UserId = "USR-001",
                Email = "admin@bluelinetransit.com",
                Password = HashPassword("Admin123!"), // In production, use proper password hashing
                FullName = "System Administrator",
                Role = "Admin",
                Status = "Active",
                CreatedAt = DateTime.UtcNow
            };

            await _database!.InsertAsync(defaultUser);
        }

        public async Task<User?> ValidateUserAsync(string email, string password)
        {
            var db = await GetDatabaseAsync();
            var user = await db.Table<User>()
                .Where(u => u.Email == email)
                .FirstOrDefaultAsync();

            if (user != null && VerifyPassword(password, user.Password))
            {
                return user;
            }

            return null;
        }

        private string HashPassword(string password)
        {
            // Simple hash for demo purposes - in production, use proper hashing like BCrypt or Argon2
            return Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
        }

        private bool VerifyPassword(string password, string hashedPassword)
        {
            var hashed = Convert.ToBase64String(System.Text.Encoding.UTF8.GetBytes(password));
            return hashed == hashedPassword;
        }

        public async Task<bool> CreateUserAsync(string email, string password, string fullName, string role)
        {
            try
            {
                var db = await GetDatabaseAsync();
                
                // Check if user already exists
                var existingUser = await db.Table<User>()
                    .Where(u => u.Email == email)
                    .FirstOrDefaultAsync();
                
                if (existingUser != null)
                {
                    return false; // User already exists
                }

                // Generate User ID
                var allUsers = await db.Table<User>().ToListAsync();
                var nextId = allUsers.Count + 1;
                var userId = $"USR-{nextId:D3}";

                var newUser = new User
                {
                    UserId = userId,
                    Email = email,
                    Password = HashPassword(password),
                    FullName = fullName,
                    Role = role,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                await db.InsertAsync(newUser);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var db = await GetDatabaseAsync();
            return await db.Table<User>().ToListAsync();
        }

        public async Task<bool> DeleteUserAsync(int userId)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.DeleteAsync<User>(userId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, string status)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var user = await db.Table<User>()
                    .Where(u => u.Id == userId)
                    .FirstOrDefaultAsync();
                
                if (user != null)
                {
                    user.Status = status;
                    await db.UpdateAsync(user);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.UpdateAsync(user);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Driver Methods
        public async Task<bool> CreateDriverAsync(string name, string licenseNumber, string phone, DateTime hiredDate)
        {
            try
            {
                var db = await GetDatabaseAsync();
                
                // Check if driver with license number already exists
                var existingDriver = await db.Table<Driver>()
                    .Where(d => d.LicenseNumber == licenseNumber)
                    .FirstOrDefaultAsync();
                
                if (existingDriver != null)
                {
                    return false; // Driver already exists
                }

                // Generate Driver ID
                var allDrivers = await db.Table<Driver>().ToListAsync();
                var nextId = allDrivers.Count + 1;
                var driverId = $"DRV-{nextId:D3}";

                var newDriver = new Driver
                {
                    DriverId = driverId,
                    Name = name,
                    LicenseNumber = licenseNumber,
                    Phone = phone,
                    Status = "Active",
                    HiredDate = hiredDate
                };

                await db.InsertAsync(newDriver);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Driver>> GetAllDriversAsync()
        {
            var db = await GetDatabaseAsync();
            return await db.Table<Driver>().ToListAsync();
        }

        public async Task<bool> UpdateDriverAsync(Driver driver)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.UpdateAsync(driver);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateDriverStatusAsync(int driverId, string status)
        {
            try
            {
                var db = await GetDatabaseAsync();
                var driver = await db.Table<Driver>()
                    .Where(d => d.Id == driverId)
                    .FirstOrDefaultAsync();
                
                if (driver != null)
                {
                    driver.Status = status;
                    await db.UpdateAsync(driver);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        // Vehicle Methods
        public async Task<bool> CreateVehicleAsync(string plateNumber, string model, string type, int capacity, DateTime lastMaintenance)
        {
            try
            {
                var db = await GetDatabaseAsync();
                
                // Check if vehicle with plate number already exists
                var existingVehicle = await db.Table<Vehicle>()
                    .Where(v => v.PlateNumber == plateNumber)
                    .FirstOrDefaultAsync();
                
                if (existingVehicle != null)
                {
                    return false; // Vehicle already exists
                }

                // Generate Vehicle ID
                var allVehicles = await db.Table<Vehicle>().ToListAsync();
                var nextId = allVehicles.Count + 1;
                var vehicleId = $"VH-{nextId:D3}";

                var newVehicle = new Vehicle
                {
                    VehicleId = vehicleId,
                    PlateNumber = plateNumber,
                    Model = model,
                    Type = type,
                    Capacity = capacity,
                    LastMaintenance = lastMaintenance,
                    Status = "Active",
                    CreatedAt = DateTime.UtcNow
                };

                await db.InsertAsync(newVehicle);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            var db = await GetDatabaseAsync();
            return await db.Table<Vehicle>().ToListAsync();
        }

        public async Task<bool> UpdateVehicleAsync(Vehicle vehicle)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.UpdateAsync(vehicle);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteVehicleAsync(int vehicleId)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.DeleteAsync<Vehicle>(vehicleId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Client Methods
        public async Task<bool> CreateClientAsync(string fullName, string email, string contactNumber, string address)
        {
            try
            {
                var db = await GetDatabaseAsync();
                
                // Check if client with email already exists
                var existingClient = await db.Table<Client>()
                    .Where(c => c.Email == email)
                    .FirstOrDefaultAsync();
                
                if (existingClient != null)
                {
                    return false; // Client already exists
                }

                var newClient = new Client
                {
                    FullName = fullName,
                    Email = email,
                    ContactNumber = contactNumber,
                    Address = address,
                    CreatedAt = DateTime.UtcNow
                };

                await db.InsertAsync(newClient);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            var db = await GetDatabaseAsync();
            return await db.Table<Client>().ToListAsync();
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.UpdateAsync(client);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.DeleteAsync<Client>(clientId);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Order Methods
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            var db = await GetDatabaseAsync();
            return await db.Table<Order>()
                .OrderByDescending(o => o.RequestDate)
                .ToListAsync();
        }

        public async Task<bool> CreateOrderAsync(Order order)
        {
            try
            {
                var db = await GetDatabaseAsync();

                if (string.IsNullOrWhiteSpace(order.OrderId))
                {
                    var count = await db.Table<Order>().CountAsync();
                    order.OrderId = $"ORD-{count + 1:D3}";
                }

                if (order.RequestDate == default)
                {
                    order.RequestDate = DateTime.UtcNow;
                }

                await db.InsertAsync(order);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> UpdateOrderAsync(Order order)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.UpdateAsync(order);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            try
            {
                var db = await GetDatabaseAsync();
                await db.DeleteAsync<Order>(orderId);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}

