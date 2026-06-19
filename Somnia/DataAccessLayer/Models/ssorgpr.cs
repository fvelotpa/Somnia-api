using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Relazione organizzazione del partner (cliente) / prodotti sw(SS)
/// </summary>
[PrimaryKey("ogp_progr", "ogp_codsspr", "codditt")]
[Table("ssorgpr")]
public partial class ssorgpr
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione
    /// </summary>
    [Key]
    public int ogp_progr { get; set; }

    /// <summary>
    /// Cod. prodotto
    /// </summary>
    [Key]
    [StringLength(20)]
    [Unicode(false)]
    public string ogp_codsspr { get; set; } = null!;
}
