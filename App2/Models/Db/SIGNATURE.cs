using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class SIGNATURE
{
    public int SIGNATURE_ID { get; set; }

    public int CID { get; set; }

    public string DESCRIPTION { get; set; } = null!;

    public int ATT_ID { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
