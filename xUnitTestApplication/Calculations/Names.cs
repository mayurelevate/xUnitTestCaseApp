using System;
using System.Collections.Generic;
using System.Text;

namespace Calculations
{
    public class Names
    {
        public string MakeFullName(string firstName,string lastName)
        {
            return $"{firstName} {lastName}";
        }
    }


    public class NName
    {
        public string NickName { get; set; }
        public string NickNameFullName(string firstName, string lastName)
        {
            NickName =  $"{firstName[0]}+{lastName[0]}";
            return $"{firstName} {lastName}";
        }
    }
}
