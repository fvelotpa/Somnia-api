using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Collegamento TABREPR e ANAGRA
/// </summary>
[Table("relinkpc")]
[Index("rel_progr", Name = "relinkpc_lc_progr", IsUnique = true)]
public partial class relinkpc
{
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Identificativo record
    /// </summary>
    [Key]
    public int rel_progr { get; set; }

    /// <summary>
    /// Codice conto
    /// </summary>
    public int rel_conto { get; set; }

    /// <summary>
    /// Codice promozione
    /// </summary>
    public int rel_codrepr { get; set; }

    /// <summary>
    /// Data inizio validità (coincide con data consegna premio)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rel_datini { get; set; }

    /// <summary>
    /// Data fine validità
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime rel_datfin { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? rel_ultagg { get; set; }
}
