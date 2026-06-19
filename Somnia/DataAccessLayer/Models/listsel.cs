using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lista Selezionata Clienti/Fornitori (righe)
/// </summary>
[PrimaryKey("codditt", "lse_conto", "lse_codlsel", "lse_codlead", "lse_ogprogr", "lse_codobi")]
[Table("listsel")]
[Index("lse_ogprogr", Name = "listsel_keyqua")]
public partial class listsel
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    [Key]
    public int lse_conto { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lse_note { get; set; }

    /// <summary>
    /// cod. lista selezionata
    /// </summary>
    [Key]
    public short lse_codlsel { get; set; }

    /// <summary>
    /// cod.LEAD
    /// </summary>
    [Key]
    public int lse_codlead { get; set; }

    /// <summary>
    /// tipo L=lead C=conto
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lse_tipolc { get; set; } = null!;

    /// <summary>
    /// principale (S/N) ( per i valori multipli nello stesso raggrupp.)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lse_princip { get; set; } = null!;

    /// <summary>
    /// identificativo risorse-contatto nell&apos;ambito dell&apos;organizzazione (può essere zero)
    /// </summary>
    [Key]
    public int lse_ogprogr { get; set; }

    /// <summary>
    /// Codice obiettivo
    /// </summary>
    [Key]
    public int lse_codobi { get; set; }
}
