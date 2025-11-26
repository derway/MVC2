using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class INVENTORY_RECORD
{
    public int INVENTORY_RECORD_ID { get; set; }

    public int CID { get; set; }

    public DateOnly INVENTORY_DATE { get; set; }

    public string INVENTORY_STAFF { get; set; } = null!;

    public int INVENTORY_METHOD_ID { get; set; }

    public string? INVENTORY_RESULT { get; set; }

    public DateTime? CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
