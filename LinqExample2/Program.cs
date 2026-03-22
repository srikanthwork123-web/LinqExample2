using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LinqExample2
{
    internal class Program
    {
        //LinQ  FullForm is  Language Integrated Query.By using Linqqueries we can get the required data from datasources.
        //In c# code if you want to filter the data from datasource we can go for Linq queries.
        //In sql server if you want to filter the data from database we can go for sql queries.
        //In sql server we have select statement to filter the data from database.
        //In sqlQuery: select * from employees where EmpID=112
        //In LinqQuery:var result=from emp in employees where emp.EmpID==112 select emp;
        //where condition is used to filter the data in sql server(or) linq queries also
        static void Main(string[] args)
        {
            string a1 = "hello";
            int lenght=a1.Length;//length is a property of string class it gives length of string

            //LinqSyntax:var query=from LocalVariablename in datasource
            //where condition
            //Select LocalVariablename;
            //in one variable if you want to store multilple values we can go for array concept.
            string[] words = { "hello", "wonderful", "LINQ", "beautiful", "world" };//string array..stores string values
            //Get only short words
            var shortWords = from obj in words where obj.Length <= 5 select obj;
            Console.WriteLine("I am printing <=5 data");
            //Print each word of shortWords data
            foreach (var word in shortWords)
            {
                Console.WriteLine(word);
            }
           // string result = word;//you can't access word outside.
            Console.WriteLine("**********************************");
            //Get only short words
            var BigWords = from a in words where a.Length > 5 select a;
            Console.WriteLine("I am printing >5 data");
            //Print each word of BigWords data
            foreach (var a in BigWords)
            {
                Console.WriteLine(a);
            }
            Console.ReadLine();
        }
    }
}
/*output
 * =========
I am printing <=5 data
hello
LINQ
world
**********************************
I am printing >5 data
wonderful
beautiful
*/