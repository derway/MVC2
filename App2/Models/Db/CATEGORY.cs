using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class CATEGORY
{
    public int CATEGORY_ID { get; set; }

    public string CATEGORY_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
