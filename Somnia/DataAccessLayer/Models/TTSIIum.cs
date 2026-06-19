using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "tt_tipork", "tt_anno", "tt_serie", "tt_numord", "tt_riga", "tt_codart", "codditt")]
[Table("TTSIIA")]
public partial class TTSIIum
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Tipo documento (impegno aperto)
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string tt_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short tt_anno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tt_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int tt_numord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int tt_riga { get; set; }

    /// <summary>
    /// inutile, per ora
    /// </summary>
    public short tt_codmaga { get; set; }

    /// <summary>
    /// cod articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string tt_codart { get; set; } = null!;

    /// <summary>
    /// descr articolo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tt_descr { get; set; }

    /// <summary>
    /// progr a data
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_pradata { get; set; }

    /// <summary>
    /// progr a data compresa sett. corrente
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_pradata2 { get; set; }

    /// <summary>
    /// qta prev consegna per 1.a settimana
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_1 { get; set; }

    /// <summary>
    /// qta prev consegna per 2.a settimana
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_2 { get; set; }

    /// <summary>
    /// qta prev consegna per 3.a settimana
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_3 { get; set; }

    /// <summary>
    /// qta prev consegna per 4.a settimana
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_4 { get; set; }

    /// <summary>
    /// qta prev consegna per 5.a settimana
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_5 { get; set; }

    /// <summary>
    /// inultili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_budg_12 { get; set; }

    /// <summary>
    /// inutili
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_2 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_3 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_4 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_5 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_6 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_7 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_8 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_9 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_10 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_11 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_ordp_12 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_dummy1 { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_dummy2 { get; set; }

    /// <summary>
    /// Tipo documento ultima evasione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tt_utipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short tt_uanno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tt_userie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int tt_unumdoc { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int tt_uriga { get; set; }

    /// <summary>
    /// data ultima evasione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tt_udatdoc { get; set; }

    /// <summary>
    /// tot qta impegno aperto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tt_totimpegn { get; set; }
}
