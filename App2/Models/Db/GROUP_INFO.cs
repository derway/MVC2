using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class GROUP_INFO
{
    public int GROUP_INFO_ID { get; set; }

    public string GROUP_INFO_NAME { get; set; } = null!;

    public int STATUS { get; set; }

    public string? DESCRIPTION { get; set; }

    public int ORDERNO { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
