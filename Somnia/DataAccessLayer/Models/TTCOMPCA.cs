using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tca_riga", "codditt")]
[Table("TTCOMPCAS")]
public partial class TTCOMPCA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tca_riga { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string tca_codinsi { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tca_selez { get; set; } = null!;

    [StringLength(1)]
    [Unicode(false)]
    public string tca_codragg { get; set; } = null!;

    [StringLength(3)]
    [Unicode(false)]
    public string tca_codcase { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string tca_descompcas { get; set; } = null!;

    [Column(TypeName = "decimal(24, 6)")]
    public decimal tca_prezzo { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string tca_obblsel { get; set; } = null!;
}
