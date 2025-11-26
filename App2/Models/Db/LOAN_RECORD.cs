using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class LOAN_RECORD
{
    public int LOAN_RECORD_ID { get; set; }

    public string LOAN_RECORD_NO { get; set; } = null!;

    public int CID { get; set; }

    public DateTime BEGIN_DATE { get; set; }

    public DateTime END_DATE { get; set; }

    public string LOAN_REASON { get; set; } = null!;

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }

    public string? LOAN_USER { get; set; }
}
