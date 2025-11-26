using System;
using System.Collections.Generic;

namespace App2.Models.Db;

public partial class DEPARTMENT
{
    public int DEPARTMENT_ID { get; set; }

    public string DEPARTMENT_NAME { get; set; } = null!;

    public int ORDERNO { get; set; }
}
