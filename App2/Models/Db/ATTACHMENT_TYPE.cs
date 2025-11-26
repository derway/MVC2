using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class ATTACHMENT_TYPE
{
    public int ATT_TYPE_ID { get; set; }

    public string ATT_TYPE_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
