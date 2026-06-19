using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("Z_A_CERM")]
public partial class Z_A_CERM
{
    [StringLength(255)]
    public string? CODDITT { get; set; }

    [StringLength(255)]
    public string? AR_CODART { get; set; }

    [StringLength(255)]
    public string? AR_DESCR { get; set; }

    [StringLength(255)]
    public string? ALV_VALVARI { get; set; }
}
