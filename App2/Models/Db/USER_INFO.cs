using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class USER_INFO
{
    public int USER_SEQ_ID { get; set; }

    public string USER_ID { get; set; } = null!;

    public string NAME { get; set; } = null!;

    public int DEPARTMENT_ID { get; set; }

    public int STATUS { get; set; }

    public string EMAIL { get; set; } = null!;

    public string? JOB_TITLE { get; set; }

    public string? NATIONAL_ID { get; set; }

    public string? PHONE { get; set; }

    public string? CELLPHONE { get; set; }

    public DateTime? BIRTH { get; set; }

    public string? PASSWORD { get; set; }

    public DateTime? LAST_LOGIN { get; set; }

    public DateTime CREATEDDATE { get; set; }

    public string CREATEDUSER { get; set; } = null!;

    public string CREATEDIP { get; set; } = null!;

    public DateTime? UPDATEDDATE { get; set; }

    public string? UPDATEDUSER { get; set; }

    public string? UPDATEDIP { get; set; }
}
