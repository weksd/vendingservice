using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VendingFranchiser.Models
{
    public class VendingMachine
    {
        [Key]
        public int MachineID { get; set; }
        public string SerialNumber { get; set; }
        public string InventoryNumber { get; set; }
        public string Model { get; set; }
        public string Manufacturer { get; set; }
        public string CountryOfOrigin { get; set; }
        public string PaymentType { get; set; }
        public string Location { get; set; }
        public decimal TotalIncome { get; set; }
        public DateTime ManufactureDate { get; set; }
        public DateTime DateOfCommissioning { get; set; }
        public DateTime AddedToSystemDate { get; set; }
        public DateTime? LastVerificationDate { get; set; }
        public int? VerificationInterval { get; set; }
        public int ResourceHours { get; set; }
        public DateTime? DateOfNextFixing { get; set; }
        public int? MaintenanceTimeHours { get; set; }
        public string MachineStatus { get; set; } = "Работает";
        public DateTime? InventoryDate { get; set; }
        public string LastCheckedByUser { get; set; }
        public int? FranchiseID { get; set; }
        public string ModemID { get; set; } = "1";
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        [ForeignKey("FranchiseID")]
        public Franchise Franchise { get; set; }

        [NotMapped]
        public decimal CurrentMoney => new Random().Next(1000, 50000);

        [NotMapped]
        public int SignalStrength => new Random().Next(60, 100);
    }

    public class Franchise
    {
        [Key]
        public int FranchiseID { get; set; }
        public string Name { get; set; }
        public string OwnerName { get; set; }
        public string Phone { get; set; }
    }
}