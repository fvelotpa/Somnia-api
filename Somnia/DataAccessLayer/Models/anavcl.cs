using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Voci di listino preventivazione
/// </summary>
[PrimaryKey("vcl_conto", "vcl_codice", "codditt")]
[Table("anavcl")]
public partial class anavcl
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente (0= generico, interno)
    /// </summary>
    [Key]
    public int vcl_conto { get; set; }

    /// <summary>
    /// Codice attribuito da cliente/interno
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string vcl_codice { get; set; } = null!;

    /// <summary>
    /// descrizione
    /// </summary>
    [StringLength(80)]
    [Unicode(false)]
    public string vcl_descr { get; set; } = null!;

    /// <summary>
    /// Note, descrizione
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? vcl_note { get; set; }

    /// <summary>
    /// Data ultimo aggiorn.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? vcl_ultagg { get; set; }

    /// <summary>
    /// Nome ultimo utente che ha ins/mod il record
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string? vcl_opnome { get; set; }

    /// <summary>
    /// un. di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string vcl_unmis { get; set; } = null!;
}
