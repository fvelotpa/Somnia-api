using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "id")]
[Table("ZRD_M_TABTIPOMATR")]
public partial class ZRD_M_TABTIPOMATR
{
    [Key]
    [StringLength(12)]
    public string codditt { get; set; } = null!;

    [Key]
    public int id { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? nome { get; set; }

    public int? pcontatore { get; set; }

    public int? lcontatore { get; set; }

    [Unicode(false)]
    public string? note { get; set; }
}
