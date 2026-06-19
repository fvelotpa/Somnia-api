using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "mu_progr")]
[Table("TTMOVUSAT")]
public partial class TTMOVUSAT
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// progressivo numerico globale
    /// </summary>
    [Key]
    public int mu_progr { get; set; }

    /// <summary>
    /// Cod. bene usato
    /// </summary>
    public int mu_codusat { get; set; }

    /// <summary>
    /// data registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mu_datreg { get; set; }

    /// <summary>
    /// descrizione libera del movimento
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? mu_descr { get; set; }

    /// <summary>
    /// tipo movimento: A = acquisto V = vendita I = incremento D = decremento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mu_tipmov { get; set; } = null!;

    /// <summary>
    /// data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mu_datdoc { get; set; }

    /// <summary>
    /// quantità (solo per stampa)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mu_quant { get; set; }

    /// <summary>
    /// importo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mu_importo { get; set; }

    /// <summary>
    /// codice IVA associato al bene
    /// </summary>
    public int mu_codiva { get; set; }

    /// <summary>
    /// data reg. contab.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mu_datregr { get; set; }

    /// <summary>
    /// num. reg. contab.
    /// </summary>
    public int mu_numregr { get; set; }

    /// <summary>
    /// riga registrazione contabile (no pn_riga, ma pn_rigaiva)
    /// </summary>
    public int mu_rigaregr { get; set; }

    /// <summary>
    /// S/N: identifica se il bene è stato ceduto totalmente (usato solo in ANALITICO)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mu_ceduto { get; set; } = null!;

    /// <summary>
    /// normalmente 1, per note di accred emesse -1
    /// </summary>
    public short mu_segno { get; set; }
}
