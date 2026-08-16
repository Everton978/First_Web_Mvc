using System.Globalization;
using Sales_web_Mvc.Models.Enums;
namespace Sales_web_Mvc.Models
{
    public class Seller
    {
        public int Id{ get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public DateTime BirthDay { get; set; }
        public double BaseSalary { get; set; }

        //==============Constructors=========================

        public Seller()
        {
            
        }

        public Seller(int id, string name, string email, DateTime birthDay, double baseSalary)
        {
            Id = id;
            Name = name;
            Email = email;
            BirthDay = birthDay;
            BaseSalary = baseSalary;
        }
        //===================================================================================

        public ICollection<SalesRecord> Sales { get; set; } = new List<SalesRecord>();

        //==============Methods=========================
        public void addSales(SalesRecord sr)
        {
            Sales.Add(sr);
        }

        public void removeSales(SalesRecord sr)
        {
            Sales.Remove(sr);

        }
        public double totalSales(DateTime initial, DateTime final)
        {
            return 0.0;
        }


    }
}
