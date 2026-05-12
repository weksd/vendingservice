using Microsoft.EntityFrameworkCore;
using VendingFranchiser.Models;
using System;
using System.IO;
using System.Linq;

namespace VendingFranchiser.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<User> Users { get; set; }
        public DbSet<VendingMachine> VendingMachines { get; set; }
        public DbSet<Franchise> Franchises { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Sale> Sales { get; set; }
        public DbSet<ServiceLog> ServiceLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string dbPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "VendingFranchiser", "VendingDB.db");

            Directory.CreateDirectory(Path.GetDirectoryName(dbPath));
            options.UseSqlite($"Data Source={dbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<VendingMachine>()
                .HasIndex(vm => vm.SerialNumber).IsUnique();
            modelBuilder.Entity<VendingMachine>()
                .HasIndex(vm => vm.InventoryNumber).IsUnique();
        }

        public static void Initialize()
        {
            using var context = new AppDbContext();
            context.Database.EnsureCreated();
            if (context.Users.Any()) return;

            context.Users.AddRange(
                new User { FullName = "Иванов Алексей Петрович", Email = "admin@vending.ru", Phone = "+79161234567", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "Администратор", IsActive = true },
                new User { FullName = "Петрова Мария Ивановна", Email = "operator@vending.ru", Phone = "+79032345678", PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123"), Role = "Оператор", IsActive = true }
            );

            context.Franchises.AddRange(
                new Franchise { Name = "ООО «ВендТех»", OwnerName = "Иванов А.П.", Phone = "+79161234567" },
                new Franchise { Name = "АО «КофеМаш»", OwnerName = "Морозов Р.Н.", Phone = "+79095678901" },
                new Franchise { Name = "ЗАО «СнекВенд»", OwnerName = "Фёдоров И.Б.", Phone = "+79279012345" }
            );

            context.VendingMachines.AddRange(
                new VendingMachine { SerialNumber = "SC123456789", InventoryNumber = "INV-2025-001", Model = "VendCore X-200", Manufacturer = "ООО «ВендТех»", CountryOfOrigin = "Россия", PaymentType = "с оплатой картой", Location = "г. Санкт-Петербург, Невский пр., д. 50, ТЦ «Галерея»", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 5, 1), DateOfCommissioning = new DateTime(2025, 5, 10), AddedToSystemDate = new DateTime(2025, 5, 10), LastVerificationDate = new DateTime(2025, 6, 15), VerificationInterval = 6, ResourceHours = 2500, DateOfNextFixing = new DateTime(2026, 8, 1), MaintenanceTimeHours = 4, MachineStatus = "Работает", InventoryDate = new DateTime(2025, 7, 20), LastCheckedByUser = "Иванов А.С.", FranchiseID = 1, ModemID = "Моб" },
                new VendingMachine { SerialNumber = "SN987654321", InventoryNumber = "INV-2025-002", Model = "CoffeeMaster Pro 500", Manufacturer = "АО «КофеМаш»", CountryOfOrigin = "Китай", PaymentType = "с оплатой наличными", Location = "г. Химки, ул. Московская, д. 15, офис 301", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 6, 15), DateOfCommissioning = new DateTime(2025, 6, 20), AddedToSystemDate = new DateTime(2025, 6, 20), LastVerificationDate = new DateTime(2025, 7, 25), VerificationInterval = 12, ResourceHours = 1800, DateOfNextFixing = new DateTime(2026, 9, 10), MaintenanceTimeHours = 8, MachineStatus = "Вышел из строя", InventoryDate = new DateTime(2025, 8, 15), LastCheckedByUser = "Петрова М.И.", FranchiseID = 2, ModemID = "EXE ST" },
                new VendingMachine { SerialNumber = "VCX200-001", InventoryNumber = "INV-2025-003", Model = "SnackVend S-300", Manufacturer = "ЗАО «СнекВенд»", CountryOfOrigin = "Германия", PaymentType = "два вида оплаты", Location = "г. Казань, ул. Баумана, д. 20, кафетерий", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 7, 20), DateOfCommissioning = new DateTime(2025, 7, 22), AddedToSystemDate = new DateTime(2025, 7, 22), LastVerificationDate = new DateTime(2025, 8, 5), VerificationInterval = 24, ResourceHours = 1801, DateOfNextFixing = new DateTime(2026, 10, 20), MaintenanceTimeHours = 12, MachineStatus = "В ремонте/на обслуживании", InventoryDate = new DateTime(2025, 9, 10), LastCheckedByUser = "Сидоров Д.В.", FranchiseID = 3, ModemID = "Моб" },
                new VendingMachine { SerialNumber = "CM500-PRO-002", InventoryNumber = "INV-2025-004", Model = "AquaVend Water 2025", Manufacturer = "ООО «АкваВенд»", CountryOfOrigin = "Южная Корея", PaymentType = "с оплатой картой", Location = "г. Екатеринбург, ул. Ленина, д. 50, холл бизнес-центра", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 8, 10), DateOfCommissioning = new DateTime(2025, 8, 15), AddedToSystemDate = new DateTime(2025, 8, 15), LastVerificationDate = new DateTime(2025, 9, 20), VerificationInterval = 18, ResourceHours = 1802, DateOfNextFixing = new DateTime(2026, 11, 5), MaintenanceTimeHours = 6, MachineStatus = "Работает", InventoryDate = new DateTime(2025, 9, 10), LastCheckedByUser = "Кузнецова Е.П.", FranchiseID = 1, ModemID = "EXE ST" },
                new VendingMachine { SerialNumber = "SV300-SN003", InventoryNumber = "INV-2025-005", Model = "VendoTech Elite 400", Manufacturer = "ООО «ТехноВенд»", CountryOfOrigin = "США", PaymentType = "два вида оплаты", Location = "г. Новосибирск, Красный пр., д. 100, университетский кампус", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 9, 25), DateOfCommissioning = new DateTime(2025, 9, 30), AddedToSystemDate = new DateTime(2025, 9, 30), LastVerificationDate = new DateTime(2025, 10, 1), VerificationInterval = 36, ResourceHours = 1803, DateOfNextFixing = new DateTime(2026, 12, 15), MaintenanceTimeHours = 16, MachineStatus = "В ремонте/на обслуживании", InventoryDate = new DateTime(2025, 11, 10), LastCheckedByUser = "Морозов Р.Н.", FranchiseID = 2, ModemID = "Моб" },
                new VendingMachine { SerialNumber = "QB100-MIN-006", InventoryNumber = "INV-2025-006", Model = "QuickBite Mini 100", Manufacturer = "ИП «МиниВенд»", CountryOfOrigin = "Италия", PaymentType = "с оплатой наличными", Location = "г. Сочи, Курортный пр., д. 70, отель «Морская звезда»", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 10, 5), DateOfCommissioning = new DateTime(2025, 10, 10), AddedToSystemDate = new DateTime(2025, 10, 10), LastVerificationDate = new DateTime(2025, 11, 15), VerificationInterval = 12, ResourceHours = 1804, DateOfNextFixing = new DateTime(2026, 3, 25), MaintenanceTimeHours = 10, MachineStatus = "Вышел из строя", InventoryDate = new DateTime(2025, 12, 10), LastCheckedByUser = "Волкова Т.Л.", FranchiseID = 3, ModemID = "EXE ST" },
                new VendingMachine { SerialNumber = "HDS600-007", InventoryNumber = "INV-2025-007", Model = "HotDrink Station 600", Manufacturer = "ООО «ГорячийНапиток»", CountryOfOrigin = "Турция", PaymentType = "с оплатой картой", Location = "г. Нижний Новгород, ул. Б. Покровская, д. 40", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 11, 12), DateOfCommissioning = new DateTime(2025, 11, 15), AddedToSystemDate = new DateTime(2025, 11, 15), LastVerificationDate = new DateTime(2025, 12, 22), VerificationInterval = 6, ResourceHours = 1805, DateOfNextFixing = new DateTime(2026, 3, 3), MaintenanceTimeHours = 3, MachineStatus = "Работает", InventoryDate = new DateTime(2025, 12, 10), LastCheckedByUser = "Алексеев С.М.", FranchiseID = 1, ModemID = "Моб" },
                new VendingMachine { SerialNumber = "FF700-VND-008", InventoryNumber = "INV-2025-008", Model = "FreshFood Vend 700", Manufacturer = "АО «ФрэшФудВенд»", CountryOfOrigin = "Япония", PaymentType = "два вида оплаты", Location = "г. Самара, ул. Молодогвардейская, д. 120, ТЦ «Мега»", TotalIncome = 1250000, ManufactureDate = new DateTime(2025, 12, 18), DateOfCommissioning = new DateTime(2025, 12, 20), AddedToSystemDate = new DateTime(2025, 12, 20), LastVerificationDate = new DateTime(2026, 1, 5), VerificationInterval = 24, ResourceHours = 1806, DateOfNextFixing = new DateTime(2026, 4, 12), MaintenanceTimeHours = 18, MachineStatus = "В ремонте/на обслуживании", InventoryDate = new DateTime(2026, 1, 10), LastCheckedByUser = "Никитина О.А.", FranchiseID = 2, ModemID = "EXE ST" },
                new VendingMachine { SerialNumber = "VC250-ICE-009", InventoryNumber = "INV-2025-009", Model = "IceCream Vend 250", Manufacturer = "ООО «АйсВенд»", CountryOfOrigin = "Польша", PaymentType = "с оплатой наличными", Location = "г. Ростов-на-Дону, ул. Садовая, д. 80", TotalIncome = 1250000, ManufactureDate = new DateTime(2026, 1, 3), DateOfCommissioning = new DateTime(2026, 1, 10), AddedToSystemDate = new DateTime(2026, 1, 10), LastVerificationDate = new DateTime(2026, 1, 12), VerificationInterval = 18, ResourceHours = 1807, DateOfNextFixing = new DateTime(2026, 5, 22), MaintenanceTimeHours = 7, MachineStatus = "Вышел из строя", InventoryDate = new DateTime(2026, 1, 13), LastCheckedByUser = "Фёдоров И.Б.", FranchiseID = 3, ModemID = "Моб" },
                new VendingMachine { SerialNumber = "PG150-KSK-010", InventoryNumber = "INV-2025-010", Model = "Print&Go Kiosk 150", Manufacturer = "ЗАО «ПринтВенд»", CountryOfOrigin = "Тайвань", PaymentType = "с оплатой картой", Location = "г. Владивосток, ул. Светланская, д. 60, морской вокзал", TotalIncome = 1250000, ManufactureDate = new DateTime(2026, 1, 14), DateOfCommissioning = new DateTime(2026, 1, 20), AddedToSystemDate = new DateTime(2026, 1, 20), LastVerificationDate = new DateTime(2026, 1, 25), VerificationInterval = 12, ResourceHours = 1808, DateOfNextFixing = new DateTime(2026, 7, 2), MaintenanceTimeHours = 14, MachineStatus = "Работает", InventoryDate = new DateTime(2026, 1, 22), LastCheckedByUser = "Григорьева Н.К.", FranchiseID = 1, ModemID = "EXE ST" }
            );

            context.SaveChanges();
        }
    }
}