using Microsoft.Data.SqlClient;
using BlueLineTransit_FinalProject.Models;
using System.Security.Cryptography;
using System.Text;

namespace BlueLineTransit_FinalProject.Services
{
    public class DatabaseService
    {
        private readonly string _connectionString =
            "Data Source=DESKTOP-103J5BQ\\SQLEXPRESS;Initial Catalog=DB_IT13;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        #region Test Connection
        public async Task<bool> TestConnectionAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            try
            {
                await conn.OpenAsync();
                return true;
            }
            catch
            {
                return false;
            }
        }
        #endregion

        #region Users

        public static class SecurityHelper
        {
            // Hash a password
            public static string HashPassword(string password)
            {
                using var sha256 = SHA256.Create();
                var bytes = Encoding.UTF8.GetBytes(password);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }

            // Verify a password against a hash
            public static bool VerifyPassword(string password, string hashedPassword)
            {
                var hashOfInput = HashPassword(password);
                return hashOfInput == hashedPassword;
            }
        }

        public async Task<User?> ValidateUserAsync(string email, string password)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT user_id, full_name, password, role, email, status, created_at, created_by " +
                        "FROM users WHERE email = @Email";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Email", email);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                var hashedPassword = reader.GetString(2);
                if (!SecurityHelper.VerifyPassword(password, hashedPassword))
                    return null;

                return new User
                {
                    UserId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Password = hashedPassword,
                    Role = reader.GetString(3),
                    Email = reader.GetString(4),
                    Status = reader.GetString(5),
                    CreatedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    CreatedBy = reader.IsDBNull(7) ? null : reader.GetInt32(7)
                };
            }

            return null;
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT user_id, full_name, password, role, email, status, created_at, created_by FROM users";
            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                users.Add(new User
                {
                    UserId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Password = reader.GetString(2),
                    Role = reader.GetString(3),
                    Email = reader.GetString(4),
                    Status = reader.GetString(5),
                    CreatedAt = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    CreatedBy = reader.IsDBNull(7) ? null : reader.GetInt32(7)
                });
            }

            return users;
        }

        public async Task<bool> CreateUserAsync(string email, string password, string fullName, string role)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var hashedPassword = SecurityHelper.HashPassword(password);

            var query = @"INSERT INTO users (full_name, email, password, role, status, created_at, created_by)
                          VALUES (@FullName, @Email, @Password, @Role, 'Active', @CreatedAt, @CreatedBy)";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", hashedPassword);
            cmd.Parameters.AddWithValue("@Role", role);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
            cmd.Parameters.AddWithValue("@CreatedBy", 1);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"UPDATE users SET
                            full_name=@FullName,
                            email=@Email,
                            password=@Password,
                            role=@Role,
                            status=@Status
                          WHERE user_id=@UserId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", user.FullName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@Role", user.Role);
            cmd.Parameters.AddWithValue("@Status", user.Status);
            cmd.Parameters.AddWithValue("@UserId", user.UserId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateUserStatusAsync(int userId, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "UPDATE users SET status=@Status WHERE user_id=@UserId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@UserId", userId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        #endregion

        #region Clients
        public async Task<List<Client>> GetClientsAsync()
        {
            var list = new List<Client>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();
            var query = "SELECT client_id, full_name, email, contact_number, address, created_at, created_by FROM clients";
            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                list.Add(new Client
                {
                    ClientId = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    ContactNumber = reader.GetString(3),
                    Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                    CreatedAt = reader.IsDBNull(5) ? null : reader.GetDateTime(5),
                    CreatedBy = reader.GetInt32(6)
                });
            }
            return list;
        }

        public async Task<bool> CreateClientAsync(string fullName, string email, string contactNumber, string address)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"INSERT INTO clients (full_name, email, contact_number, address, created_at, created_by)
                          VALUES (@FullName, @Email, @ContactNumber, @Address, @CreatedAt, @CreatedBy)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", fullName);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@ContactNumber", contactNumber);
            cmd.Parameters.AddWithValue("@Address", address);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
            cmd.Parameters.AddWithValue("@CreatedBy", 1);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"UPDATE clients SET
                            full_name = @FullName,
                            email = @Email,
                            contact_number = @ContactNumber,
                            address = @Address
                          WHERE client_id = @ClientId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", client.FullName);
            cmd.Parameters.AddWithValue("@Email", client.Email);
            cmd.Parameters.AddWithValue("@ContactNumber", client.ContactNumber);
            cmd.Parameters.AddWithValue("@Address", client.Address);
            cmd.Parameters.AddWithValue("@ClientId", client.ClientId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteClientAsync(int clientId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "DELETE FROM clients WHERE client_id = @ClientId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ClientId", clientId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
        #endregion

        #region Drivers
        public async Task<List<Driver>> GetAllDriversAsync()
        {
            try
            {
                Console.WriteLine("GetAllDriversAsync started");
                var drivers = new List<Driver>();
                using var conn = new SqlConnection(_connectionString);
                await conn.OpenAsync();
                Console.WriteLine("Database connection opened");

                var query = "SELECT driver_id, full_name, license_number, contact_number, address, status, hired_date, created_by FROM drivers";
                Console.WriteLine($"Executing query: {query}");

                using var cmd = new SqlCommand(query, conn);
                using var reader = await cmd.ExecuteReaderAsync();

                int count = 0;
                while (await reader.ReadAsync())
                {
                    count++;
                    drivers.Add(new Driver
                    {
                        DriverId = reader.GetInt32(0),
                        FullName = reader.GetString(1),
                        LicenseNumber = reader.GetString(2),
                        ContactNumber = reader.GetString(3),
                        Address = reader.IsDBNull(4) ? string.Empty : reader.GetString(4),
                        Status = reader.GetString(5),
                        HiredDate = reader.GetDateTime(6),
                        CreatedBy = reader.GetInt32(7)
                    });
                }

                Console.WriteLine($"Successfully read {count} drivers from database");
                return drivers;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in GetAllDriversAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<Driver>();
            }
        }

        public async Task<bool> CreateDriverAsync(string name, string licenseNumber, string phone, DateTime hiredDate)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"INSERT INTO drivers (full_name, license_number, contact_number, hired_date, status, created_by)
              VALUES (@FullName, @LicenseNumber, @ContactNumber, @HiredDate, 'available', 1)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", name);
            cmd.Parameters.AddWithValue("@LicenseNumber", licenseNumber);
            cmd.Parameters.AddWithValue("@ContactNumber", phone);
            cmd.Parameters.AddWithValue("@HiredDate", hiredDate);


            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateDriverAsync(Driver driver)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"UPDATE drivers SET full_name=@FullName, license_number=@LicenseNumber, contact_number=@ContactNumber,
                  address=@Address, status=@Status, hired_date=@HiredDate WHERE driver_id=@DriverId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FullName", driver.FullName);
            cmd.Parameters.AddWithValue("@LicenseNumber", driver.LicenseNumber);
            cmd.Parameters.AddWithValue("@ContactNumber", driver.ContactNumber);
            cmd.Parameters.AddWithValue("@Address", driver.Address);
            cmd.Parameters.AddWithValue("@Status", driver.Status);
            cmd.Parameters.AddWithValue("@HiredDate", driver.HiredDate);
            cmd.Parameters.AddWithValue("@DriverId", driver.DriverId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateDriverStatusAsync(int driverId, string status)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "UPDATE drivers SET status=@Status WHERE driver_id=@DriverId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@Status", status);
            cmd.Parameters.AddWithValue("@DriverId", driverId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<List<DriverPerformance>> GetDriverPerformanceAsync()
        {
            var drivers = new List<DriverPerformance>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT 
                    d.driver_id,
                    d.full_name,
                    COUNT(o.OrderId) as completed_orders,
                    AVG(CASE WHEN o.Status = 'Complete' THEN 1.0 ELSE 0 END) * 100 as completion_rate
                  FROM drivers d
                  LEFT JOIN Orders o ON d.full_name = o.DriverName
                  WHERE o.Status = 'Complete'
                  GROUP BY d.driver_id, d.full_name
                  ORDER BY completed_orders DESC";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                drivers.Add(new DriverPerformance
                {
                    DriverId = "DRV-" + reader.GetInt32(0).ToString("D3"), // Format as DRV-001
                    Name = reader.GetString(1),
                    CompletedOrders = reader.GetInt32(2),
                    CompletionRate = reader.GetDouble(3)
                });
            }

            return drivers;
        }

        public async Task<int> GetMonthlyTransactionCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT COUNT(*) 
                  FROM Orders 
                  WHERE MONTH(RequestDate) = MONTH(GETDATE()) 
                  AND YEAR(RequestDate) = YEAR(GETDATE())";

            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // Optional: Add method to get daily transaction count
        public async Task<int> GetDailyTransactionCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT COUNT(*) 
                  FROM Orders 
                  WHERE CAST(RequestDate AS DATE) = CAST(GETDATE() AS DATE)";

            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        // Optional: Add method to get weekly transaction count  
        public async Task<int> GetWeeklyTransactionCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT COUNT(*) 
                  FROM Orders 
                  WHERE RequestDate >= DATEADD(DAY, -7, GETDATE())";

            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<(int currentMonth, int lastMonth)> GetMonthlyTransactionComparisonAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT 
                    SUM(CASE WHEN MONTH(RequestDate) = MONTH(GETDATE()) AND YEAR(RequestDate) = YEAR(GETDATE()) THEN 1 ELSE 0 END) as current_month,
                    SUM(CASE WHEN MONTH(RequestDate) = MONTH(DATEADD(MONTH, -1, GETDATE())) AND YEAR(RequestDate) = YEAR(DATEADD(MONTH, -1, GETDATE())) THEN 1 ELSE 0 END) as last_month
                  FROM Orders";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                int current = reader.IsDBNull(0) ? 0 : reader.GetInt32(0);
                int last = reader.IsDBNull(1) ? 0 : reader.GetInt32(1);
                return (current, last);
            }

            return (0, 0);
        }
        #endregion

        #region Vehicles
        public async Task<List<Vehicle>> GetAllVehiclesAsync()
        {
            var list = new List<Vehicle>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT vehicle_id, plate_number, model, type, capacity, status, last_maintenance, created_at, created_by
                  FROM vehicles";
            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                list.Add(new Vehicle
                {
                    VehicleId = reader.GetInt32(0),
                    PlateNumber = reader.GetString(1),
                    Model = reader.GetString(2),
                    Type = reader.GetString(3),
                    Capacity = reader.GetDecimal(4),
                    Status = reader.GetString(5),
                    LastMaintenance = reader.IsDBNull(6) ? null : reader.GetDateTime(6),
                    CreatedAt = reader.IsDBNull(7) ? null : reader.GetDateTime(7),
                    CreatedBy = reader.GetInt32(8)
                });
            }
            return list;
        }

        public async Task<bool> CreateVehicleAsync(string plateNumber, string model, string type, int capacity, DateTime lastMaintenance)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"INSERT INTO vehicles (plate_number, model, type, capacity, status, last_maintenance, created_at, created_by)
              VALUES (@PlateNumber, @Model, @Type, @Capacity, 'available', @LastMaintenance, @CreatedAt, @CreatedBy)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PlateNumber", plateNumber);
            cmd.Parameters.AddWithValue("@Model", model);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@Capacity", capacity);
            cmd.Parameters.AddWithValue("@LastMaintenance", lastMaintenance);
            cmd.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
            cmd.Parameters.AddWithValue("@CreatedBy", 1);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> UpdateVehicleAsync(Vehicle vehicle)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"UPDATE vehicles SET
                    plate_number=@PlateNumber,
                    model=@Model,
                    type=@Type,
                    capacity=@Capacity,
                    status=@Status,
                    last_maintenance=@LastMaintenance
                  WHERE vehicle_id=@VehicleId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@PlateNumber", vehicle.PlateNumber);
            cmd.Parameters.AddWithValue("@Model", vehicle.Model);
            cmd.Parameters.AddWithValue("@Type", vehicle.Type);
            cmd.Parameters.AddWithValue("@Capacity", vehicle.Capacity);
            cmd.Parameters.AddWithValue("@Status", vehicle.Status);
            cmd.Parameters.AddWithValue("@LastMaintenance", vehicle.LastMaintenance ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@VehicleId", vehicle.VehicleId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }

        public async Task<bool> DeleteVehicleAsync(int vehicleId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "DELETE FROM vehicles WHERE vehicle_id=@VehicleId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@VehicleId", vehicleId);

            var rows = await cmd.ExecuteNonQueryAsync();
            return rows > 0;
        }
        #endregion

        #region Orders
        public async Task<List<Order>> GetAllOrdersAsync()
        {
            var orders = new List<Order>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
        SELECT 
            OrderId, ClientName, ClientPhone, ServiceType, PickupAddress, DropoffBranch,
            Origin, Destination, CargoDescription, CargoWeight, ScheduledDate, RequestDate,
            Amount, Status, AdditionalNotes, DriverName, VehicleName
        FROM Orders";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                orders.Add(new Order
                {
                    OrderId = reader.GetInt32(0),
                    ClientName = reader.GetString(1),
                    ClientPhone = reader.GetString(2),
                    ServiceType = reader.GetString(3),
                    PickupAddress = reader.GetString(4),
                    DropoffBranch = reader.GetString(5),
                    Origin = reader.GetString(6),
                    Destination = reader.GetString(7),
                    CargoDescription = reader.GetString(8),
                    CargoWeight = reader.GetDouble(9),
                    ScheduledDate = reader.GetDateTime(10),
                    RequestDate = reader.GetDateTime(11),
                    Amount = reader.GetDecimal(12),
                    Status = reader.GetString(13),
                    AdditionalNotes = reader.IsDBNull(14) ? "" : reader.GetString(14),
                    DriverName = reader.IsDBNull(15) ? "" : reader.GetString(15),
                    VehicleName = reader.IsDBNull(16) ? "" : reader.GetString(16)
                });
            }

            return orders;
        }


        public async Task<Order?> GetOrderByIdAsync(int orderId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
        SELECT 
            OrderId, ClientName, ClientPhone, ServiceType, PickupAddress, DropoffBranch,
            Origin, Destination, CargoDescription, CargoWeight, ScheduledDate, RequestDate,
            Amount, Status, AdditionalNotes, DriverName, VehicleName
        FROM Orders
        WHERE OrderId = @OrderId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Order
                {
                    OrderId = reader.GetInt32(0),
                    ClientName = reader.GetString(1),
                    ClientPhone = reader.GetString(2),
                    ServiceType = reader.GetString(3),
                    PickupAddress = reader.GetString(4),
                    DropoffBranch = reader.GetString(5),
                    Origin = reader.GetString(6),
                    Destination = reader.GetString(7),
                    CargoDescription = reader.GetString(8),
                    CargoWeight = reader.GetDouble(9),
                    ScheduledDate = reader.GetDateTime(10),
                    RequestDate = reader.GetDateTime(11),
                    Amount = reader.GetDecimal(12),
                    Status = reader.GetString(13),
                    AdditionalNotes = reader.IsDBNull(14) ? "" : reader.GetString(14),
                    DriverName = reader.IsDBNull(15) ? "" : reader.GetString(15),
                    VehicleName = reader.IsDBNull(16) ? "" : reader.GetString(16)
                };
            }

            return null;
        }



        public async Task<Order?> GetAllOrderByIdAsync(int orderId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
        SELECT OrderId, ClientName, ClientPhone, ServiceType, PickupAddress, DropoffBranch,
               Origin, Destination, CargoDescription, CargoWeight, ScheduledDate, RequestDate,
               Amount, Status, AdditionalNotes, DriverName, VehicleName
        FROM orders
        WHERE OrderId = @OrderId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            using var reader = await cmd.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                return new Order
                {
                    OrderId = reader.GetInt32(0),
                    ClientName = reader.GetString(1),
                    ClientPhone = reader.GetString(2),
                    ServiceType = reader.GetString(3),
                    PickupAddress = reader.GetString(4),
                    DropoffBranch = reader.GetString(5),
                    Origin = reader.GetString(6),
                    Destination = reader.GetString(7),
                    CargoDescription = reader.GetString(8),
                    CargoWeight = reader.GetDouble(9),
                    ScheduledDate = reader.GetDateTime(10),
                    RequestDate = reader.GetDateTime(11),
                    Amount = reader.GetDecimal(12),
                    Status = reader.GetString(13),
                    AdditionalNotes = reader.IsDBNull(14) ? "" : reader.GetString(14),
                    DriverName = reader.IsDBNull(15) ? "" : reader.GetString(15),
                    VehicleName = reader.IsDBNull(16) ? "" : reader.GetString(16)
                };
            }

            return null;
        }


        public async Task<bool> CreateOrderAsync(Order order)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            string query = @"
        INSERT INTO Orders
        (
            ClientName, ClientPhone, ServiceType, PickupAddress, DropoffBranch,
            Origin, Destination, CargoDescription, CargoWeight, ScheduledDate,
            RequestDate, Amount, Status, AdditionalNotes, DriverName, VehicleName
        )
        VALUES
        (
            @ClientName, @ClientPhone, @ServiceType, @PickupAddress, @DropoffBranch,
            @Origin, @Destination, @CargoDescription, @CargoWeight, @ScheduledDate,
            @RequestDate, @Amount, @Status, @AdditionalNotes, @DriverName, @VehicleName
        )";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ClientName", order.ClientName);
            cmd.Parameters.AddWithValue("@ClientPhone", order.ClientPhone);
            cmd.Parameters.AddWithValue("@ServiceType", order.ServiceType);
            cmd.Parameters.AddWithValue("@PickupAddress", order.PickupAddress);
            cmd.Parameters.AddWithValue("@DropoffBranch", order.DropoffBranch);
            cmd.Parameters.AddWithValue("@Origin", order.Origin);
            cmd.Parameters.AddWithValue("@Destination", order.Destination);
            cmd.Parameters.AddWithValue("@CargoDescription", order.CargoDescription);
            cmd.Parameters.AddWithValue("@CargoWeight", order.CargoWeight);
            cmd.Parameters.AddWithValue("@ScheduledDate", order.ScheduledDate);
            cmd.Parameters.AddWithValue("@RequestDate", order.RequestDate);
            cmd.Parameters.AddWithValue("@Amount", order.Amount);
            cmd.Parameters.AddWithValue("@Status", order.Status);
            cmd.Parameters.AddWithValue("@AdditionalNotes", order.AdditionalNotes ?? "");
            cmd.Parameters.AddWithValue("@DriverName", order.DriverName ?? "");
            cmd.Parameters.AddWithValue("@VehicleName", order.VehicleName ?? "");

            return await cmd.ExecuteNonQueryAsync() > 0;
        }



        public async Task<bool> UpdateOrderAsync(Order order)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"
        UPDATE Orders SET
            ClientName=@ClientName,
            ClientPhone=@ClientPhone,
            ServiceType=@ServiceType,
            PickupAddress=@PickupAddress,
            DropoffBranch=@DropoffBranch,
            Origin=@Origin,
            Destination=@Destination,
            CargoDescription=@CargoDescription,
            CargoWeight=@CargoWeight,
            ScheduledDate=@ScheduledDate,
            RequestDate=@RequestDate,
            Amount=@Amount,
            Status=@Status,
            AdditionalNotes=@AdditionalNotes,
            DriverName=@DriverName,
            VehicleName=@VehicleName
        WHERE OrderId=@OrderId";

            using var cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ClientName", order.ClientName);
            cmd.Parameters.AddWithValue("@ClientPhone", order.ClientPhone);
            cmd.Parameters.AddWithValue("@ServiceType", order.ServiceType);
            cmd.Parameters.AddWithValue("@PickupAddress", order.PickupAddress);
            cmd.Parameters.AddWithValue("@DropoffBranch", order.DropoffBranch);
            cmd.Parameters.AddWithValue("@Origin", order.Origin);
            cmd.Parameters.AddWithValue("@Destination", order.Destination);
            cmd.Parameters.AddWithValue("@CargoDescription", order.CargoDescription);
            cmd.Parameters.AddWithValue("@CargoWeight", order.CargoWeight);
            cmd.Parameters.AddWithValue("@ScheduledDate", order.ScheduledDate);
            cmd.Parameters.AddWithValue("@RequestDate", order.RequestDate);
            cmd.Parameters.AddWithValue("@Amount", order.Amount);
            cmd.Parameters.AddWithValue("@Status", order.Status);
            cmd.Parameters.AddWithValue("@AdditionalNotes", order.AdditionalNotes ?? "");
            cmd.Parameters.AddWithValue("@DriverName", order.DriverName ?? "");
            cmd.Parameters.AddWithValue("@VehicleName", order.VehicleName ?? "");
            cmd.Parameters.AddWithValue("@OrderId", order.OrderId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }


        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "DELETE FROM Orders WHERE OrderId=@OrderId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        #endregion

        #region Transactions
        public async Task<List<Transaction>> GetAllTransactionsAsync()
        {
            var transactions = new List<Transaction>();
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT transaction_id, client_id, vehicle_id, driver_id, transaction_code, 
                         origin, destination, total_amount, status, created_at, completed_at, created_by 
                  FROM transactions";

            using var cmd = new SqlCommand(query, conn);
            using var reader = await cmd.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                transactions.Add(new Transaction
                {
                    TransactionId = reader.GetInt32(0),
                    ClientId = reader.GetInt32(1),
                    VehicleId = reader.GetInt32(2),
                    DriverId = reader.GetInt32(3),
                    TransactionCode = reader.GetString(4),
                    Origin = reader.GetString(5),
                    Destination = reader.GetString(6),
                    TotalAmount = reader.GetDecimal(7),
                    Status = reader.GetString(8),
                    CreatedAt = reader.GetDateTime(9),
                    CompletedAt = reader.IsDBNull(10) ? null : reader.GetDateTime(10),
                    CreatedBy = reader.GetInt32(11)
                });
            }

            return transactions;
        }

        public async Task<bool> CreateTransactionAsync(Transaction transaction)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"INSERT INTO transactions 
                  (client_id, vehicle_id, driver_id, transaction_code, origin, destination, 
                   total_amount, status, created_at, completed_at, created_by)
                  VALUES (@ClientId, @VehicleId, @DriverId, @TransactionCode, @Origin, @Destination,
                          @TotalAmount, @Status, @CreatedAt, @CompletedAt, @CreatedBy)";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ClientId", transaction.ClientId);
            cmd.Parameters.AddWithValue("@VehicleId", transaction.VehicleId);
            cmd.Parameters.AddWithValue("@DriverId", transaction.DriverId);
            cmd.Parameters.AddWithValue("@TransactionCode", transaction.TransactionCode);
            cmd.Parameters.AddWithValue("@Origin", transaction.Origin);
            cmd.Parameters.AddWithValue("@Destination", transaction.Destination);
            cmd.Parameters.AddWithValue("@TotalAmount", transaction.TotalAmount);
            cmd.Parameters.AddWithValue("@Status", transaction.Status);
            cmd.Parameters.AddWithValue("@CreatedAt", transaction.CreatedAt);
            cmd.Parameters.AddWithValue("@CompletedAt", transaction.CompletedAt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedBy", transaction.CreatedBy);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> UpdateTransactionAsync(Transaction transaction)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"UPDATE transactions SET 
                  client_id=@ClientId, vehicle_id=@VehicleId, driver_id=@DriverId,
                  transaction_code=@TransactionCode, origin=@Origin, destination=@Destination,
                  total_amount=@TotalAmount, status=@Status, completed_at=@CompletedAt
                  WHERE transaction_id=@TransactionId";

            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ClientId", transaction.ClientId);
            cmd.Parameters.AddWithValue("@VehicleId", transaction.VehicleId);
            cmd.Parameters.AddWithValue("@DriverId", transaction.DriverId);
            cmd.Parameters.AddWithValue("@TransactionCode", transaction.TransactionCode);
            cmd.Parameters.AddWithValue("@Origin", transaction.Origin);
            cmd.Parameters.AddWithValue("@Destination", transaction.Destination);
            cmd.Parameters.AddWithValue("@TotalAmount", transaction.TotalAmount);
            cmd.Parameters.AddWithValue("@Status", transaction.Status);
            cmd.Parameters.AddWithValue("@CompletedAt", transaction.CompletedAt ?? (object)DBNull.Value);
            cmd.Parameters.AddWithValue("@TransactionId", transaction.TransactionId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }

        public async Task<bool> DeleteTransactionAsync(int transactionId)
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "DELETE FROM transactions WHERE transaction_id=@TransactionId";
            using var cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TransactionId", transactionId);

            return await cmd.ExecuteNonQueryAsync() > 0;
        }
        #endregion

        #region Dashboard Statistics
        public async Task<int> GetTotalClientsCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM clients";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetTotalVehiclesCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM vehicles";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetActiveDriversCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM drivers WHERE status IN ('available', 'active')";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetTotalTransactionsCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM transactions";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetPendingOrdersCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM Orders WHERE Status = 'Pending'";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetInTransitOrdersCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM Orders WHERE Status = 'In Transit'";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<int> GetCompletedOrdersCountAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT COUNT(*) FROM Orders WHERE Status = 'Completed'";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return Convert.ToInt32(result);
        }

        public async Task<decimal> GetTotalRevenueAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT SUM(Amount) FROM Orders WHERE Status = 'Completed'";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public async Task<decimal> GetTodayRevenueAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT SUM(Amount) FROM Orders WHERE Status = 'Completed' AND CAST(RequestDate AS DATE) = CAST(GETDATE() AS DATE)";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public async Task<decimal> GetWeeklyRevenueAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = "SELECT SUM(Amount) FROM Orders WHERE Status = 'Completed' AND RequestDate >= DATEADD(DAY, -7, GETDATE())";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }

        public async Task<decimal> GetMonthlyRevenueAsync()
        {
            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync();

            var query = @"SELECT SUM(Amount) FROM Orders 
                  WHERE Status = 'Completed' 
                  AND MONTH(RequestDate) = MONTH(GETDATE()) 
                  AND YEAR(RequestDate) = YEAR(GETDATE())";
            using var cmd = new SqlCommand(query, conn);
            var result = await cmd.ExecuteScalarAsync();
            return result == DBNull.Value ? 0 : Convert.ToDecimal(result);
        }
        #endregion
    }
}