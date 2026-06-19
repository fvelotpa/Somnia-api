using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Soluzioni - votazioni su prop. e anomalie (SS)
/// </summary>
[PrimaryKey("codditt", "sov_codsolu", "sov_conto", "sov_codorgar")]
[Table("sssolvoti")]
public partial class sssolvoti
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Id soluzione (long)
    /// </summary>
    [Key]
    public int sov_codsolu { get; set; }

    /// <summary>
    /// cod. cliente (cod. del partner, oppure del uf)
    /// </summary>
    [Key]
    public int sov_conto { get; set; }

    /// <summary>
    /// codice organig del votante
    /// </summary>
    [Key]
    public int sov_codorgar { get; set; }

    /// <summary>
    /// nome operatore (operat) che ha inserito il voto
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sov_opnome { get; set; } = null!;

    /// <summary>
    /// cod. organig di chi ha inserito il voto
    /// </summary>
    public int sov_codorga { get; set; }

    /// <summary>
    /// data inserimento del voto
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime sov_datins { get; set; }

    /// <summary>
    /// commento del votante
    /// </summary>
    [Unicode(false)]
    public string? sov_commento { get; set; }

    /// <summary>
    /// liv di grasdimento della sol od ella rich. implementazione  ( 1, 2 scarso, 3 e 4 buoino)
    /// </summary>
    public short sov_voto { get; set; }
}
