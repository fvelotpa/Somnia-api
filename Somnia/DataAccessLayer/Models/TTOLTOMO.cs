using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_olprogr", "codditt")]
[Table("TTOLTOMO")]
public partial class TTOLTOMO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public int tt_olprogr { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tt_motipork { get; set; } = null!;

    public short tt_moanno { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string tt_moserie { get; set; } = null!;

    public int tt_monumord { get; set; }

    public int tt_moriga { get; set; }
}
