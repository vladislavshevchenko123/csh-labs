using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2307g1_DataTemplate.Tables
{
    public partial class User
    {
        public void Print()
        {
            Debug.WriteLine($"id - {Id}, username - {Username}, fullname - {FullName}");
        }
    }
}
