using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace pr15_1_Storchevaya
{
    public class AddressManager
    {
        private ArrayList list = new ArrayList();

        public void Add(PostalAddress a)
        {
            list.Add(a);
        }

        public void Remove(int i)
        {
            list.RemoveAt(i);
        }

        public PostalAddress Get(int i)
        {
            return (PostalAddress)list[i];
        }

        public int Count
        {
            get { return list.Count; }
        }

        public ArrayList All
        {
            get { return list; }
        }
    }
}
