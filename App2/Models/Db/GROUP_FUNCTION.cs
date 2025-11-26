using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class GROUP_FUNCTION
{
    public int GROUP_FUNCTION_ID { get; set; }

    public int GROUP_INFO_ID { get; set; }

    public int FUNCTION_INFO_ID { get; set; }

    public int STATUS { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
