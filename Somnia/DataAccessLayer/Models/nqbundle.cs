using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "qbu_codsspr", "qbu_codssmobund", "qbu_codssmo", "qbu_tipochiave")]
[Table("nqbundle")]
public partial class nqbundle
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string qbu_codsspr { get; set; } = null!;

    /// <summary>
    /// tipo di chiave (es BX/BE/WX/WE)
    /// </summary>
    [Key]
    [StringLength(4)]
    [Unicode(false)]
    public string qbu_tipochiave { get; set; } = null!;

    /// <summary>
    /// cod. modulo bundle (es.&quot;93&quot;) (per i bundle, in tabssmo usiamo 93, 94 ,ecc, come nel listino )
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qbu_codssmobund { get; set; } = null!;

    /// <summary>
    /// cod. modulo incluso nel bundle (es. cog)
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string qbu_codssmo { get; set; } = null!;
}
