using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class REPAIR_RECORD
{
    public int REPAIR_RECORD_ID { get; set; }

    public string REPAIR_RECORD_NO { get; set; } = null!;

    public int CID { get; set; }

    public DateTime REPAIR_DATE { get; set; }

    public string REPAIR_REMARK { get; set; } = null!;

    public string REPAIR_USER { get; set; } = null!;

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
