
namespace Initials
{
    public class Names
    {
        public required string Surname { get; set; }
        public required string Firstname { get; set; }
        public required string Othername { get; set; }

        public string initials()
        {
            return $"{Firstname[0]}.{Othername[0]}.{Surname[0]}";
        }
    }
}