using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Table("TTSTBUDICV")]
[Index("tt_coddicap", Name = "TTSTBUDICV_tt_coddicap")]
[Index("tt_coddica", Name = "TTSTBUDICV_tt_coddicap1")]
[Index("tt_progr", Name = "TTSTBUDICV_tt_progr", IsUnique = true)]
public partial class TTSTBUDICV
{
    public int instid { get; set; }

    [Key]
    public int tt_progr { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string tt_codditt { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddica { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddicv { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddittp { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddicap { get; set; } = null!;

    [StringLength(12)]
    [Unicode(false)]
    public string tt_coddicvp { get; set; } = null!;
}
