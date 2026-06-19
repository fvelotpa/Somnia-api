using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_nregcor", "tt_codiva", "codditt")]
[Table("TTPROVENT")]
public partial class TTPROVENT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    [Key]
    public short tt_nregcor { get; set; }

    [Key]
    public short tt_codiva { get; set; }

    /// <summary>
    /// Totalizz. Monte Acquisti
    /// </summary>
    public short tt_totmacq { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? tt_desiva { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_aliq { get; set; }

    /// <summary>
    /// Incrementato da MOVIVA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imponper { get; set; }

    /// <summary>
    /// Incrementato da MOVIVA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imposper { get; set; }

    /// <summary>
    /// Prelevati da TABPRIV all&apos;inizio
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_imponpro { get; set; }

    /// <summary>
    /// Prelevati da TABPRIV all&apos;inizio
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_impospro { get; set; }

    [Column(TypeName = "money")]
    public decimal tt_monteacq { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_coeff { get; set; }
}
