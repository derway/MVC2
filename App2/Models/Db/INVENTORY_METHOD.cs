using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class INVENTORY_METHOD
{
    public int INVENTORY_METHOD_ID { get; set; }

    public string INVENTORY_METHOD_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
