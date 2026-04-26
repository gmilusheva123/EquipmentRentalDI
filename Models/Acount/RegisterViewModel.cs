namespace EquipmentRental.Models.Account
{
    public class RegisterViewModel
    {
        public string UserName { get; set; }
        public string Password { get; set; }

        public string FirstName { get; set; }
        public string LastName { get; set; }

        public int RoleId { get; set; }
    }
}
