namespace Application.Core.Entities
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;

        // Constructor para EF
        public User() { }

        public User(string name, string email)
        {
            Name = name;
            Email = email;
        }

        public void UpdateName(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name inválido");

            Name = name;
        }
    }
}
