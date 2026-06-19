using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "dc_numprogr")]
[Table("TTANADITDC")]
public partial class TTANADITDC
{
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Numero progressivo
    /// </summary>
    [Key]
    public short dc_numprogr { get; set; }

    /// <summary>
    /// Numero progressivo anagrafica generale
    /// </summary>
    public int? dc_proanagr { get; set; }

    /// <summary>
    /// Codice qualifica                                             [tabammi]
    /// </summary>
    public short? dc_codtbcar { get; set; }

    /// <summary>
    /// Data inizio validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dc_dtinival { get; set; }

    /// <summary>
    /// Data fine   validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? dc_dtfinval { get; set; }

    /// <summary>
    /// Professione abituale
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string dc_professio { get; set; } = null!;
}
