using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_codcage", "codditt")]
[Table("TTCALFIRR")]
public partial class TTCALFIRR
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice agente
    /// </summary>
    [Key]
    public short tt_codcage { get; set; }

    /// <summary>
    /// Nome agente
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tt_descage { get; set; }

    /// <summary>
    /// Provvigioni Progressivi
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_propro { get; set; }

    /// <summary>
    /// Contributo FIRR
    /// </summary>
    [Column(TypeName = "money")]
    public decimal tt_firr { get; set; }

    /// <summary>
    /// Data elaborazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tt_dataelab { get; set; }
}
