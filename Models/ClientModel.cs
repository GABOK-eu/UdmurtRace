namespace lr3.Models
{
    public class ClientModel
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? Surname { get; set; }
        public string? Patronymic { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }

        public override string ToString()
        {
            return $"{Surname} {Name} {Patronymic} ({Phone})";
        }
    }
}
