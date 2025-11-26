using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class MENU_INFO
{
    public int MENU_INFO_SEQ_ID { get; set; }

    public int MENU_INFO_ID { get; set; }

    public string MENU_INFO_NAME { get; set; } = null!;

    public int MENU_PARENT_ID { get; set; }

    public int MENU_LEVEL_ID { get; set; }

    public int ORDERNO { get; set; }

    public int STATUS { get; set; }

    public string MENU_URL { get; set; } = null!;

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
