using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class STORE
{
    public int STORE_ID { get; set; }

    public int CID { get; set; }

    public int STORE_LOCATION_TYPE_ID { get; set; }

    public string? STORE_LOCATION_AREA { get; set; }

    public string? STORE_LOCATION_SHELF { get; set; }

    public string? STORE_LOCATION_ROW { get; set; }

    public string? STORE_LOCATION_LAYER { get; set; }

    public string? STORE_LOCATION_REMARK { get; set; }

    public int? STORE_CURRENT_TYPE_ID { get; set; }

    public string? STORE_CURRENT_REMARK { get; set; }

    public string? INSURANCE { get; set; }

    public int? IS_ENABLED { get; set; }

    public DateTime? DISABLED_DATE { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
