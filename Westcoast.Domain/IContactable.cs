using System.Dynamic;

namespace Westcoast.Domain;

public interface IContactable
{
    string Email { get; set; }
    string Phone { get; set; }

    string ContactSummary();
}
