using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_progr", "codditt")]
[Table("TTCKDB")]
public partial class TTCKDB
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? tt_mess { get; set; }
}
