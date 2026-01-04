using HighSchool.Labb3.Data;
using HighSchool.Labb3.Helpers;
using HighSchool.Labb3.Models;
using Microsoft.EntityFrameworkCore;

namespace HighSchool.Labb3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new HighschoolDB();

            MenuHelper.ShowMenu(context);
        }
    }
}

