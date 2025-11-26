using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class ACTION_LOG
{
    public int ACTION_LOG_ID { get; set; }

    public DateTime ACTION_DATE { get; set; }

    public string ACTION_USER_ID { get; set; } = null!;

    public string ACTION_USER { get; set; } = null!;

    public string ACTION_TYPE { get; set; } = null!;

    public string? ACTION_KEY { get; set; }

    public string? ACTION_REMARK { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;
}
