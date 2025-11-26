using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class COLLECTION
{
    public int CID { get; set; }

    public string COLLECTION_NO { get; set; } = null!;

    public string NAME_CH { get; set; } = null!;

    public string? NAME_EN { get; set; }

    public string AUTHOR_CH { get; set; } = null!;

    public string? AUTHOR_EN { get; set; }

    public int IS_JUMING { get; set; }

    public string PERIOD { get; set; } = null!;

    public int CATEGORY_ID { get; set; }

    public decimal? SIZE_LENGTH { get; set; }

    public decimal? SIZE_WIDTH { get; set; }

    public decimal? SIZE_HEIGHT { get; set; }

    public string? SIZE_REMARK { get; set; }

    public string WEIGHT { get; set; } = null!;

    public string MATERIAL { get; set; } = null!;

    public DateTime? XRF_TEST_DATE { get; set; }

    public string? INTERPRETATION { get; set; }

    public string? STATUS { get; set; }

    public DateTime? STORE_DATE { get; set; }

    public int? STORE_MODE_ID { get; set; }

    public string? STORE_MODE_REMARK { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }

    public string? REMARK { get; set; }
}
