using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class USER_GROUP
{
    public int USER_GROUP_ID { get; set; }

    public int USER_SEQ_ID { get; set; }

    public int GROUP_INFO_ID { get; set; }

    public int STATUS { get; set; }
}
