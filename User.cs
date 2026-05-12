using System.ComponentModel.DataAnnotations;

namespace VendingFranchiser.Models
{
    public class User
    {
        [Key]
        public int UserID { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; } = true;

        public string Initials
        {
            get
            {
                if (string.IsNullOrEmpty(FullName)) return "";
                var parts = FullName.Split(' ');
                if (parts.Length >= 2)
                    return $"{parts[0]} {parts[1][0]}.";
                return FullName;
            }
        }
    }
}