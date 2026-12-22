using Ecommerce.Models;
namespace Ecommerce.ViewModels
{
    public class PersonVM
    {
        public IEnumerable<Person> Persons { get; set; }
        public int Count { get; set; }
    }
}
