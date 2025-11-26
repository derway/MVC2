using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class ATTACHMENT
{
    public int ATT_ID { get; set; }

    public int CID { get; set; }

    public int IS_DEFAULT { get; set; }

    public int ATT_TYPE_ID { get; set; }

    public string ATT_PATH { get; set; } = null!;

    public string ATT_FILENAME { get; set; } = null!;

    public string ATT_EXTNAME { get; set; } = null!;

    public int ATT_SIZE { get; set; }

    public string ATT_CONTENT_TYPE { get; set; } = null!;

    public int? ATT_IMG_WIDTH { get; set; }

    public int? ATT_IMG_HEIGHT { get; set; }

    public string? ATT_DESCRIPTION { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
