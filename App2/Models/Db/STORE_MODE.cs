using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class STORE_MODE
{
    public int STORE_MODE_ID { get; set; }

    public string STORE_MODE_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
