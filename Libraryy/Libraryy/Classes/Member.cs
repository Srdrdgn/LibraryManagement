using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library.Classes
{
    public class Member
    {
        string Name;
        int Id;
        int PhoneNumber;
        string Email;

        public Member(string name, int id, int phoneNumber, string email)
        {
            Name1 = name;
            Id1 = id;
            PhoneNumber1 = phoneNumber;
            Email1 = email;
        }

        public string Name1 { get => Name; set => Name = value; }
        public int Id1 { get => Id; set => Id = value; }
        public int PhoneNumber1 { get => PhoneNumber; set => PhoneNumber = value; }
        public string Email1 { get => Email; set => Email = value; }
    }
}
