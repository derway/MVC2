using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class EXHIBITION_RECORD
{
    public int EXHIBITION_RECORD_ID { get; set; }

    public string EXHIBITION_RECORD_NO { get; set; } = null!;

    public int CID { get; set; }

    public DateTime EXHIBITION_DATE_START { get; set; }

    public DateTime EXHIBITION_DATE_END { get; set; }

    public string EXHIBITION_REASON { get; set; } = null!;

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }

    public string EXHIBITION_NAME { get; set; } = null!;

    public string? EXHIBITION_PLACE { get; set; }
}
