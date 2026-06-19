using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "rc_tipork", "rc_anno", "rc_serie", "rc_numdoc", "rc_progr")]
[Table("TTFERICEVUTE")]
public partial class TTFERICEVUTE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string rc_tipork { get; set; } = null!;

    [Key]
    public short rc_anno { get; set; }

    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string rc_serie { get; set; } = null!;

    [Key]
    public int rc_numdoc { get; set; }

    [Key]
    public int rc_progr { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? rc_dtorains { get; set; }

    [Unicode(false)]
    public string? rc_nomefile { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string rc_archiv { get; set; } = null!;

    [Unicode(false)]
    public string? rc_note { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? rc_ndhzipinvio { get; set; }
}
