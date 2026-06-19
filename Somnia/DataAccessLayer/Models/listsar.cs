using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Lista Selezionata Articoli (righe)
/// </summary>
[PrimaryKey("lsa_codlsar", "lsa_riga", "codditt")]
[Table("listsar")]
public partial class listsar
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string lsa_codart { get; set; } = null!;

    /// <summary>
    /// Note
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? lsa_note { get; set; }

    /// <summary>
    /// cod. lista selezionata
    /// </summary>
    [Key]
    public short lsa_codlsar { get; set; }

    /// <summary>
    /// Progr. riga
    /// </summary>
    [Key]
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lsa_riga { get; set; }

    /// <summary>
    /// Flag per salto pagina
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lsa_flag { get; set; } = null!;

    /// <summary>
    /// fase (art. gest. a fase)
    /// </summary>
    public short lsa_fase { get; set; }

    /// <summary>
    /// commessa
    /// </summary>
    public int lsa_commeca { get; set; }

    /// <summary>
    /// lotto
    /// </summary>
    public int lsa_lotto { get; set; }

    /// <summary>
    /// ubic. dinamica
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string lsa_ubicaz { get; set; } = null!;

    /// <summary>
    /// Matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? lsa_matric { get; set; }

    /// <summary>
    /// qta  ( per liste  inv. su palmare)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal lsa_esist { get; set; }

    /// <summary>
    /// Flag per salto pagina
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string lsa_trattato { get; set; } = null!;

    /// <summary>
    /// non gestito (per usi futuri ...)
    /// </summary>
    public short lsa_int1 { get; set; }

    /// <summary>
    /// Descr.  taglia &apos; new 15
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string lsa_tctaglia { get; set; } = null!;

    /// <summary>
    /// Indice taglia &apos; new 15
    /// </summary>
    public short lsa_tcindtagl { get; set; }

    /// <summary>
    /// codice a barre &apos; new 15
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? lsa_barcode { get; set; }
}
