using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class STORE_CURRENT_TYPE
{
    public int STORE_CURRENT_TYPE_ID { get; set; }

    public string STORE_CURRENT_TYPE_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
