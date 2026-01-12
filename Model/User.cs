

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Gymnasiearbete_bank.Model
{
    internal class User
    {
        public string username;
        public string password;

        public User(string username, string password)
        {
            Username = username;
            Password = password;
        }
        public string Username
        {
            get { return username; }
            set { username = value; }
        }
        public string Password
        {
            get { return password; }
            set { password = value; }
        }
    }
}
