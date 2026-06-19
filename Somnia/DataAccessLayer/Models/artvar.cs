using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Anagrafica Articoli - varianti da esplodere
/// </summary>
[PrimaryKey("arv_codroot", "arv_livello", "arv_codvar", "codditt")]
[Table("artvar")]
public partial class artvar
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
    public string arv_codroot { get; set; } = null!;

    /// <summary>
    /// Num. livello var. (1-3)
    /// </summary>
    [Key]
    public short arv_livello { get; set; }

    /// <summary>
    /// Codice ident. Variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string arv_codvar { get; set; } = null!;

    /// <summary>
    /// Descrizione variante
    /// </summary>
    [StringLength(60)]
    [Unicode(false)]
    public string? arv_descr { get; set; }

    [ForeignKey("arv_codroot, codditt")]
    [InverseProperty("artvars")]
    public virtual artroot artroot { get; set; } = null!;
}
