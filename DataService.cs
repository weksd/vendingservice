using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using VendingFranchiser.Data;
using VendingFranchiser.Models;

namespace VendingFranchiser.Services
{
    public class DataService
    {
        public List<VendingMachine> GetAllMachines()
        {
            using var context = new AppDbContext();
            return context.VendingMachines.Include(m => m.Franchise).ToList();
        }

        public VendingMachine GetMachineById(int id)
        {
            using var context = new AppDbContext();
            return context.VendingMachines.Include(m => m.Franchise).FirstOrDefault(m => m.MachineID == id);
        }

        public List<Franchise> GetAllFranchises()
        {
            using var context = new AppDbContext();
            return context.Franchises.ToList();
        }

        public void DeleteMachine(int id)
        {
            using var context = new AppDbContext();
            var machine = context.VendingMachines.Find(id);
            if (machine != null)
            {
                context.VendingMachines.Remove(machine);
                context.SaveChanges();
            }
        }

        public void DetachModem(int machineId)
        {
            using var context = new AppDbContext();
            var machine = context.VendingMachines.Find(machineId);
            if (machine != null)
            {
                machine.ModemID = "-1";
                context.SaveChanges();
            }
        }
    }
}