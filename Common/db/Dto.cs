using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Db.Dto
{
    public class UserDto
    {
        public int USER_SEQ_ID { get; set; }
        public string USER_ID { get; set; } = string.Empty;
        public string NAME { get; set; } = string.Empty;
        public string DEPARTMENT_NAME { get; set; } = string.Empty;
    }

    public class DepartmentDto
    {
        public int DEPARTMENT_ID { get; set; }
        public string DEPARTMENT_NAME { get; set; } = string.Empty;
    }

    public class GroupDto
    {
        public int GROUP_INFO_ID { get; set; }
        public string GROUP_INFO_NAME { get; set; } = string.Empty;
    }
}