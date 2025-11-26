using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class FUNCTION_INFO
{
    public int FUNCTION_INFO_SEQ_ID { get; set; }

    public int FUNCTION_INFO_ID { get; set; }

    public int MENU_INFO_ID { get; set; }

    public string FUNCTION_NAME { get; set; } = null!;

    public string FUNCTION_ACTION { get; set; } = null!;

    public int FUNCTION_LEVEL_ID { get; set; }

    public int? FUNCTION_PARENT_ID { get; set; }

    public int IS_FULL_GROUP { get; set; }

    public int STATUS { get; set; }

    public int ORDERNO { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
