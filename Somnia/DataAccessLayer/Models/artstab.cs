using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Inform su articolo/stabilimenti
/// </summary>
[PrimaryKey("as_codart", "as_fase", "as_codstab", "codditt")]
[Table("artstab")]
public partial class artstab
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string as_codart { get; set; } = null!;

    /// <summary>
    /// Fase articolo
    /// </summary>
    [Key]
    public short as_fase { get; set; }

    /// <summary>
    /// Cod. stabilimento
    /// </summary>
    [Key]
    public short as_codstab { get; set; }

    /// <summary>
    /// Mag. di stoccaggio
    /// </summary>
    public short as_magstock { get; set; }

    /// <summary>
    /// Mag. di produzione
    /// </summary>
    public short as_magprod { get; set; }

    /// <summary>
    /// Make or Buy (M=make, B=buy, blank=come da distinta) non gestito ancora
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string as_makebuy { get; set; } = null!;

    /// <summary>
    /// produzione/mrp: provenienza materie prime: -2 = usa magazzino di as_magstock, 0 = usa magazzino del fabbisogno primario, -1 = ordina sempre a fornitore
    /// </summary>
    public short as_provenmp { get; set; }

    /// <summary>
    /// Codice Ciclo Predefinito
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? as_codcicl { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? as_opnome { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? as_ultagg { get; set; }

    /// <summary>
    /// Liv. Min. Stabilimento
    /// </summary>
    public short as_livmindb { get; set; }
}
