using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Moduli certificati (SS)
/// </summary>
[PrimaryKey("codditt", "cmo_numcontr", "cmo_codsspr", "cmo_codssmo")]
[Table("sscontmo")]
public partial class sscontmo
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// numero contratto partner (da nncontra)
    /// </summary>
    [Key]
    public int cmo_numcontr { get; set; }

    /// <summary>
    /// Prodotto
    /// </summary>
    [Key]
    [StringLength(15)]
    [Unicode(false)]
    public string cmo_codsspr { get; set; } = null!;

    /// <summary>
    /// cod. modulo
    /// </summary>
    [Key]
    [StringLength(5)]
    [Unicode(false)]
    public string cmo_codssmo { get; set; } = null!;

    /// <summary>
    /// certificato SI - NO
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string cmo_certif { get; set; } = null!;

    /// <summary>
    /// data scadenza certificazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime cmo_datascad { get; set; }

    /// <summary>
    /// Codice Corso (rif a SSCORSORGA che certifica il partner)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? cmo_codssco { get; set; }

    /// <summary>
    /// data inizio corso (rif a SSCORSORGA che certifica il partner)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? cmo_datinico { get; set; }

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione (rif a SSCORSORGA che certifica il partner)
    /// </summary>
    public int? cmo_ogprogrco { get; set; }
}
