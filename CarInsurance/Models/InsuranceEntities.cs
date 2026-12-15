using System;
using System.Data.Entity;

namespace CarInsurance.Models
{
    // The bridge between the Insuree class and the actual database.
    // Inheriting DbContext is what gives me saving and querying.
    public class InsuranceEntities : DbContext
    {
        // Points at the connection string of the same name in Web.config
        public InsuranceEntities() : base("name=InsuranceEntities")
        {
        }

        // This DbSet becomes the Insurees table, and it is what the
        // controller adds rows to and reads rows back out of.
        public DbSet<Insuree> Insurees { get; set; }
    }
}
