using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "ar_codvar1", "ar_codvar2", "ar_codvar3", "codditt")]
[Table("TTARTICO")]
public partial class TTARTICO
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice ident. Variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string ar_codvar1 { get; set; } = null!;

    /// <summary>
    /// Codice ident. Variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string ar_codvar2 { get; set; } = null!;

    /// <summary>
    /// Codice ident. Variante
    /// </summary>
    [Key]
    [StringLength(8)]
    [Unicode(false)]
    public string ar_codvar3 { get; set; } = null!;

    [StringLength(255)]
    [Unicode(false)]
    public string ar_descr { get; set; } = null!;

    [StringLength(40)]
    [Unicode(false)]
    public string? ar_desint { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomin { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scomax { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_minord { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string ar_inesaur { get; set; } = null!;

    [Unicode(false)]
    public string? ar_note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string ar_codart { get; set; } = null!;

    [Unicode(false)]
    public string? ar_formula { get; set; }

    /// <summary>
    /// Sottolotto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_sublotto { get; set; }

    /// <summary>
    /// Lotto massimo per far scattare una nuova riga di riordino
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_maxlotto { get; set; }

    /// <summary>
    /// giorno di raggruppamento in mrp (da 1 a 7 per la settimana, ecc)
    /// </summary>
    public short ar_ggragg { get; set; }

    /// <summary>
    /// ripartisci ordini d&apos;acquisto a fornitori diversi in CODARFO
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_ripriord { get; set; } = null!;

    /// <summary>
    /// Periodo per ragg. : giorno, settimana, decade, quandic, mese, bimestre, trimestre, quadrim(R) , semestre (U), anno
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ar_perragg { get; set; } = null!;

    /// <summary>
    /// Scorta di sicurezza (per ricalcolo scotamin/ROP) (ANCORA NON USATO )
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ar_scosic { get; set; }

    /// <summary>
    /// Ubicazione articolo
    /// </summary>
    [StringLength(18)]
    [Unicode(false)]
    public string ar_ubicaz { get; set; } = null!;

    /// <summary>
    /// Cod. Commessa
    /// </summary>
    public int ar_comme { get; set; }
}
