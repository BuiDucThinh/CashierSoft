using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DatabaseAdmin
{
    public class UpdateInfo
    {
        public String iD { get; set; }
        public String type { get; set; }
        public String newValue { get; set; }

        public UpdateInfo(String _ID, String _type, String _newValue)
        {
            iD = _ID;
            type = _type;
            newValue = _newValue;
        }
    }
}
