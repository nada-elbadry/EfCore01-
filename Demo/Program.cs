using Demo.Contexts;
using Microsoft.EntityFrameworkCore;

namespace Demo
{
    internal class Program
    {
        static void Main(string[] args)
        {

            using CompanyDbContext context = new CompanyDbContext();


            #region Second Way
            //using CompanyDbContext dbConnection = new CompanyDbContext()
            //{
            //    //Open Connection With Db
            //    //Connection Database:UnManaged Resource 
            //    //CLR WILL NOt deal with it

            //    //Do Database Operations

            //}; 
            #endregion

            #region First Way

            //try
            //{
            //    //Do Some Code
            //}
            //finally
            //{
            //    dbConnection.Dispose(); // Close Connection with database [Deallocate object from Heap]
            //} 
            #endregion


          //  var emp01 = context.Employees.Where(E => E.EmpName == "Khaled").FirstOrDefault();
        


            //context.Database.Migrate();

        }
    }
}
