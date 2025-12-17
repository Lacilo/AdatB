using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    class User
    {
        DateTime szuletesiIdo;

        public User(int id, string name, string loginName, bool aktiv, string salt, string hash, DateTime szuletesiEv)
        {
            Id = id;
            Name = name;
            LoginName = loginName;
            Aktiv = aktiv;
            Salt = salt;
            Hash = hash;
            SzuletesiEv = szuletesiEv;
        }

        public User() { }

        public int Id { get; private set; }
        public string Name { get; set; }
        public string LoginName { get; set; }
        public bool Aktiv { get; set; }
        public string Salt { get; set; }
        public string Hash { get; set; }
        public DateTime SzuletesiEv { get { return szuletesiIdo; } set { if (value <= DateTime.Now) szuletesiIdo = value; } }
    }
}
