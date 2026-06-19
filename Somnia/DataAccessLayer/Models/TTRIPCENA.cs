using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "rc_codcena", "rc_codcena2", "rc_codcfam", "rc_codart", "codditt")]
[Table("TTRIPCENA")]
public partial class TTRIPCENA
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice centro c.a.
    /// </summary>
    [Key]
    public short rc_codcena { get; set; }

    /// <summary>
    /// Cod. centro ripartiz.
    /// </summary>
    [Key]
    public short rc_codcena2 { get; set; }

    /// <summary>
    /// Cd. linea ripartizione
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string rc_codcfam { get; set; } = null!;

    /// <summary>
    /// Cod. articolo ripartiz.
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string rc_codart { get; set; } = null!;

    /// <summary>
    /// Coefficente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal rc_coeff { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? rc_descena { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? rc_descfam { get; set; }

    [StringLength(255)]
    [Unicode(false)]
    public string? rc_descr { get; set; }
}
