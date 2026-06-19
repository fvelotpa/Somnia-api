using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Visibilità soluzioni (SS)
/// </summary>
[PrimaryKey("sov_codsolu", "sov_riga", "codditt")]
public partial class sssolvi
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
    /// riga
    /// </summary>
    [Key]
    public int sov_riga { get; set; }

    /// <summary>
    /// Cod. prodotto (Business , Busnet )
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string sov_codsspr { get; set; } = null!;

    /// <summary>
    /// id release (es. 14.00 , N2009, ecc) da
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string sov_codssreda { get; set; } = null!;

    /// <summary>
    /// id sottorelease (es. SP1 ) da
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string sov_codsssrda { get; set; } = null!;

    /// <summary>
    /// id postfix (es. 1, 2 )  in cui è stato implementato o risolto
    /// </summary>
    public short sov_pfximda { get; set; }

    /// <summary>
    /// id release (es. 14.00 , N2009, ecc) a
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string sov_codssrea { get; set; } = null!;

    /// <summary>
    /// id sottorelease (es. SP1 ) a
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string sov_codsssra { get; set; } = null!;

    /// <summary>
    /// id postfix (es. 1, 2 ecc )  in cui è stato implementato o risolto
    /// </summary>
    public short sov_pfxima { get; set; }
}
